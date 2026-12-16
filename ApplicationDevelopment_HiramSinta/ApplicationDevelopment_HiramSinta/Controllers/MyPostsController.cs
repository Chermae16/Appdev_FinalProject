using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize]  
    public class MyPostsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<UserModel> _userManager;

        private static readonly string[] RateableStatuses =
        {
            "Accepted", "Borrowed", "Returned", "Not returned",
            "Ongoing", "Completed", "Incomplete"
        };

        public MyPostsController(AppDbContext context, UserManager<UserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index(string filter = "all", string searchTerm = "", string sortOrder = "newest")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            var feed = new List<Object>();


            var ItemQuery = _context.Item.Include(i => i.User).Where(i => i.UserId == currentUserId).AsQueryable();
            var ServiceQuery = _context.Services.Include(s => s.User).Where(s => s.UserId == currentUserId).AsQueryable();
            var ReqQuery = _context.Requests.Include(r => r.User).Where(r => r.UserId == currentUserId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                ItemQuery = ItemQuery.Where(i => // Filter items by title or non-null description
                    i.Title.Contains(searchTerm) ||
                    (i.Description != null && i.Description.Contains(searchTerm)));

                ServiceQuery = ServiceQuery.Where(s => //same with items pero services
                    s.Title.Contains(searchTerm) ||
                    (s.Description != null && s.Description.Contains(searchTerm)));

                ReqQuery = ReqQuery.Where(r => //same lng pero for request and urgent request
                    r.Title.Contains(searchTerm) ||
                    (r.Description != null && r.Description.Contains(searchTerm)));
            }

            switch (filter)
            {
                case "items":
                    feed.AddRange(await ItemQuery.ToListAsync());
                    break;

                case "services":
                    feed.AddRange(await ServiceQuery.ToListAsync());
                    break;

                case "requests":
                    ReqQuery = ReqQuery.Where(r => !r.isUrgent);
                    feed.AddRange(await ReqQuery.ToListAsync());
                    break;

                case "urgent":
                    ReqQuery = ReqQuery.Where(r => r.isUrgent);
                    feed.AddRange(await ReqQuery.ToListAsync());
                    break;

                default:
                    feed.AddRange(await ItemQuery.ToListAsync());
                    feed.AddRange(await ServiceQuery.ToListAsync());
                    feed.AddRange(await ReqQuery.ToListAsync());
                    break;
            }

            DateTime GetPostDate(object post) => post switch //pulls the timestamp
            {
                RequestsModel r => r.CreatedAt,
                Item i => i.PostedAt,
                Service s => s.PostedAt,

                _ => DateTime.MinValue
            };

            var sortedFeed = sortOrder == "oldest"
            ? feed.OrderBy(GetPostDate).ToList() //sort oldest first if sortOrder equals oldest
            : feed.OrderByDescending(GetPostDate).ToList(); //sort newest first otherwise

            var borrows = await _context.Borrows
                .Include(b => b.User)
                .Where(b => (b.Item != null && b.Item.UserId == currentUserId) || (b.Service != null && b.Service.UserId == currentUserId))
                .OrderByDescending(b => b.RequestedAt)
                .ToListAsync();

            var assists = await _context.Assist
                .Include(a => a.HelperUser)
                .Where(a => a.Request != null && a.Request.UserId == currentUserId)
                .OrderByDescending(a => a.OfferedAt)
                .ToListAsync();

            ViewBag.Borrows = borrows;
            ViewBag.Assists = assists;

            // Collect all user IDs shown on this page (current user + borrowers + helpers)
            var userIdsOnPage = new HashSet<string> { currentUserId };
            foreach (var b in borrows)
            {
                if (!string.IsNullOrEmpty(b.UserId)) userIdsOnPage.Add(b.UserId);
            }
            foreach (var a in assists)
            {
                if (!string.IsNullOrEmpty(a.HelperUserId)) userIdsOnPage.Add(a.HelperUserId);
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
            foreach (var uid in userIdsOnPage)
            {
                var perTransactionScores = new List<int>();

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
                foreach (var a in assistEntries.Where(x => x.RequestorId == uid && x.RequestorRating.HasValue))
                {
                    perTransactionScores.Add(a.RequestorRating!.Value);
                }

                avgRatingsByUser[uid] = perTransactionScores.Count > 0
                    ? Math.Round(perTransactionScores.Average(), 1)
                    : null;
            }

            ViewBag.AvgRatingsByUser = avgRatingsByUser;

            return View(sortedFeed);
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id, string type)
        {
            if (type == "Borrow")
            {
                var borrow = await _context.Borrows.FindAsync(id);
                if (borrow == null) return NotFound();
                borrow.Status = "Accepted";
            }
            else
            {
                var assist = await _context.Assist.FindAsync(id);
                if (assist == null) return NotFound();
                assist.Status = "Accepted";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "MyPosts");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string type)
        {
            if (type == "Borrow")
            {
                var borrow = await _context.Borrows.FindAsync(id);
                if (borrow == null) return NotFound();
                borrow.Status = "Rejected";
            }
            else
            {
                var assist = await _context.Assist.FindAsync(id);
                if (assist == null) return NotFound();
                assist.Status = "Rejected";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "MyPosts");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBorrowStatus(int BorrowId, string status)
        {
            var borrow = await _context.Borrows.FindAsync(BorrowId);
            if (borrow == null) return NotFound();

            borrow.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "MyPosts");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateBorrow(
            int borrowId,
            int score,
            string role = "BorrowerRating",
            string filter = "all",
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
                return RedirectToAction("Index", "MyPosts", new { filter, searchTerm, sortOrder });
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
                return RedirectToAction("Index", "MyPosts", new { filter, searchTerm, sortOrder });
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

            return RedirectToAction("Index", "MyPosts", new { filter, searchTerm, sortOrder });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RateAssist(
            int assistId,
            int score,
            string role = "HelperRating",
            string filter = "all",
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
                return RedirectToAction("Index", "MyPosts", new { filter, searchTerm, sortOrder });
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
                return RedirectToAction("Index", "MyPosts", new { filter, searchTerm, sortOrder });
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

            return RedirectToAction("Index", "MyPosts", new { filter, searchTerm, sortOrder });
        }

    }
}