using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<UserModel> _userManager;

        private static readonly string[] RateableStatuses =
        {
            "Accepted", "Borrowed", "Returned", "Not returned",
            "Ongoing", "Completed", "Incomplete"
        };

        public TransactionsController(AppDbContext context, UserManager<UserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(
            string filter = "all",
            string statusFilter = "all",
            string searchTerm = "",
            string sortOrder = "newest")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            var feed = new List<object>();

            var BorrowQuery = _context.Borrows
                .Include(b => b.Item).ThenInclude(i => i!.User)
                .Include(b => b.Service).ThenInclude(s => s!.User)
                .Where(b => b.UserId == currentUserId)
                .AsQueryable();

            var AssistQuery = _context.Assist
                .Include(a => a.Request).ThenInclude(r => r!.User)
                .Include(a => a.HelperUser)
                .Where(a => a.HelperUserId == currentUserId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                BorrowQuery = BorrowQuery.Where(b =>
                    (b.Item != null && (b.Item.Title.Contains(searchTerm) ||
                        (b.Item.Description != null && b.Item.Description.Contains(searchTerm)))) ||
                    (b.Service != null && (b.Service.Title.Contains(searchTerm) ||
                        (b.Service.Description != null && b.Service.Description.Contains(searchTerm)))));

                AssistQuery = AssistQuery.Where(a => a.Request != null &&
                    (a.Request.Title.Contains(searchTerm) ||
                        (a.Request.Description != null && a.Request.Description.Contains(searchTerm))));
            }

            // status Filter (Pending, Accepted, Rejected + Combined Ongoing/Borrowed, Returned/Completed, Not Returned/Incomplete)
            string[]? targetStatuses = statusFilter.ToLower() switch
            {
                "pending" => new[] { "pending" },
                "accepted" => new[] { "accepted" },
                "rejected" => new[] { "rejected" },
                "active" => new[] { "ongoing", "borrowed" },
                "done" => new[] { "returned", "completed" },
                "unfinished" => new[] { "not returned", "incomplete" },
                _ => null
            };

            if (targetStatuses != null)
            {
                BorrowQuery = BorrowQuery.Where(b => b.Status != null && targetStatuses.Contains(b.Status.ToLower()));
                AssistQuery = AssistQuery.Where(a => a.Status != null && targetStatuses.Contains(a.Status.ToLower()));
            }

            switch (filter?.ToLower() ?? "all")
            {
                case "items":
                    feed.AddRange(await BorrowQuery.Where(b => b.Type == "Item").ToListAsync());
                    break;

                case "services":
                    feed.AddRange(await BorrowQuery.Where(b => b.Type == "Service").ToListAsync());
                    break;

                case "requests":
                    feed.AddRange(await AssistQuery.Where(a => a.Request != null && !a.Request.isUrgent).ToListAsync());
                    break;

                case "urgent":
                    feed.AddRange(await AssistQuery.Where(a => a.Request != null && a.Request.isUrgent).ToListAsync());
                    break;

                default:
                    feed.AddRange(await BorrowQuery.ToListAsync());
                    feed.AddRange(await AssistQuery.ToListAsync());
                    break;
            }

            DateTime GetPostDate(object post) => post switch
            {
                BorrowModel b => b.RequestedAt,
                AssistModel a => a.OfferedAt,
                _ => DateTime.MinValue
            };

            var sortedFeed = sortOrder == "oldest"
                ? feed.OrderBy(GetPostDate).ToList()
                : feed.OrderByDescending(GetPostDate).ToList();

            var userIdsInFeed = new HashSet<string>();
            foreach (var post in sortedFeed)
            {
                if (post is BorrowModel b)
                {
                    if (!string.IsNullOrEmpty(b.UserId)) userIdsInFeed.Add(b.UserId);
                    if (!string.IsNullOrEmpty(b.Item?.UserId)) userIdsInFeed.Add(b.Item.UserId);
                    if (!string.IsNullOrEmpty(b.Service?.UserId)) userIdsInFeed.Add(b.Service.UserId);
                }
                else if (post is AssistModel a)
                {
                    if (!string.IsNullOrEmpty(a.HelperUserId)) userIdsInFeed.Add(a.HelperUserId);
                    if (!string.IsNullOrEmpty(a.Request?.UserId)) userIdsInFeed.Add(a.Request.UserId);
                }
            }

            // 1 rating per Borrow entry (BorrowId) and 1 rating per Assist entry (AssistId)
            var borrowEntries = await _context.Borrows
                .Select(b => new
                {
                    b.BorrowId,
                    BorrowerId = b.UserId,
                    OwnerId = b.Item != null ? b.Item.UserId : (b.Service != null ? b.Service.UserId : null),
                    b.OwnerRating,
                    b.BorrowerRating
                })
                .ToListAsync();

            var assistEntries = await _context.Assist
                .Select(a => new
                {
                    a.AssistId,
                    a.HelperUserId,
                    RequestorId = a.Request != null ? a.Request.UserId : null,
                    a.HelperRating,
                    a.RequestorRating
                })
                .ToListAsync();

            var avgRatingsByUser = new Dictionary<string, double?>();
            foreach (var uid in userIdsInFeed)
            {
                var perTransactionScores = new List<int>();

                // Per BorrowId ano if owner was rated on that transaction, take that 1 rating
                foreach (var b in borrowEntries.Where(x => x.OwnerId == uid && x.OwnerRating.HasValue))
                {
                    perTransactionScores.Add(b.OwnerRating!.Value);
                }
                foreach (var b in borrowEntries.Where(x => x.BorrowerId == uid && x.BorrowerRating.HasValue))
                {
                    perTransactionScores.Add(b.BorrowerRating!.Value);
                }
                foreach (var a in assistEntries.Where(x => x.HelperUserId == uid && x.HelperRating.HasValue))
                {
                    perTransactionScores.Add(a.HelperRating!.Value);
                }

                // Per AssistId: if requestor was rated on that transaction, take that 1 rating
                foreach (var a in assistEntries.Where(x => x.RequestorId == uid && x.RequestorRating.HasValue))
                {
                    perTransactionScores.Add(a.RequestorRating!.Value);
                }

                avgRatingsByUser[uid] = perTransactionScores.Count > 0
                    ? Math.Round(perTransactionScores.Average(), 1)
                    : null;
            }

            ViewBag.AvgRatingsByUser = avgRatingsByUser;
            ViewBag.CurrentFilter = filter;
            ViewBag.CurrentStatusFilter = statusFilter;

            return View(sortedFeed);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateBorrow(
            int borrowId,
            int score,
            string role = "OwnerRating",
            string filter = "all",
            string statusFilter = "all",
            string searchTerm = "",
            string sortOrder = "newest")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            if (score < 1 || score > 5)
            {
                return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
            }

            var borrow = await _context.Borrows
                .Include(b => b.Item)
                .Include(b => b.Service)
                .FirstOrDefaultAsync(b => b.BorrowId == borrowId);

            if (borrow == null)
            {
                return NotFound();
            }

            if (!RateableStatuses.Contains(borrow.Status, StringComparer.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
            }

            var ownerId = borrow.Item?.UserId ?? borrow.Service?.UserId;
            bool isBorrower = string.Equals(currentUserId, borrow.UserId, StringComparison.Ordinal);
            bool isOwner = !string.IsNullOrEmpty(ownerId) && string.Equals(currentUserId, ownerId, StringComparison.Ordinal);

            if (!isBorrower && !isOwner)
            {
                return Forbid();
            }

            // Overwrites existing rating on this specific BorrowId
            if (string.Equals(role, "BorrowerRating", StringComparison.OrdinalIgnoreCase) && isOwner)
            {
                borrow.BorrowerRating = score;
            }
            else if (string.Equals(role, "OwnerRating", StringComparison.OrdinalIgnoreCase) && isBorrower)
            {
                borrow.OwnerRating = score;
            }
            else
            {
                return Forbid();
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateAssist(
            int assistId,
            int score,
            string role = "RequestorRating",
            string filter = "all",
            string statusFilter = "all",
            string searchTerm = "",
            string sortOrder = "newest")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            if (score < 1 || score > 5)
            {
                TempData["RatingMessage"] = "Please select a rating from 1 to 5 stars.";
                return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
            }

            var assist = await _context.Assist
                .Include(a => a.Request)
                .FirstOrDefaultAsync(a => a.AssistId == assistId);

            if (assist == null)
            {
                return NotFound();
            }

            if (!RateableStatuses.Contains(assist.Status, StringComparer.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
            }

            var requestorId = assist.Request?.UserId;
            bool isHelper = string.Equals(currentUserId, assist.HelperUserId, StringComparison.Ordinal);
            bool isRequestor = !string.IsNullOrEmpty(requestorId) && string.Equals(currentUserId, requestorId, StringComparison.Ordinal);

            if (!isHelper && !isRequestor)
            {
                return Forbid();
            }

            // Overwrites existing rating on this specific AssistId
            if (string.Equals(role, "HelperRating", StringComparison.OrdinalIgnoreCase) && isRequestor)
            {
                assist.HelperRating = score;
            }
            else if (string.Equals(role, "RequestorRating", StringComparison.OrdinalIgnoreCase) && isHelper)
            {
                assist.RequestorRating = score;
            }
            else
            {
                return Forbid();
            }

            await _context.SaveChangesAsync();
           
            return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAssistStatus(
            int assistId,
            string status,
            string filter = "all",
            string statusFilter = "all",
            string searchTerm = "",
            string sortOrder = "newest")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            var assist = await _context.Assist
                .FirstOrDefaultAsync(a => a.AssistId == assistId && a.HelperUserId == currentUserId);
            if (assist == null) return NotFound();

            // Puwede lang baguhin kung Accepted na (o nasa post-acceptance statuses na)
            var unlockedStatuses = new[]
            {
                "Accepted", "Borrowed", "Returned", "Not returned",
                "Ongoing", "Completed", "Incomplete"
            };

            if (!unlockedStatuses.Contains(assist.Status, StringComparer.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
            }

            // I-validate rin na valid status ang ipinasa at akma sa request type
            var isItemRequest = await _context.Assist
                .Where(a => a.AssistId == assistId)
                .Select(a => a.Request != null && a.Request.RequestType == "Item")
                .FirstOrDefaultAsync();

            var validTargetStatuses = isItemRequest
                ? new[] { "Accepted", "Borrowed", "Returned", "Not returned" }
                : new[] { "Accepted", "Ongoing", "Completed", "Incomplete" };

            var matchedStatus = validTargetStatuses
                .FirstOrDefault(s => string.Equals(s, status, StringComparison.OrdinalIgnoreCase));

            if (matchedStatus != null)
            {
                assist.Status = matchedStatus;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", new { filter, statusFilter, searchTerm, sortOrder });
        }
    }
}