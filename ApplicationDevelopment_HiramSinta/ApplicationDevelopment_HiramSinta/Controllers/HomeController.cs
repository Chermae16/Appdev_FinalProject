using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize] //Comment to test w/o login
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<UserModel> _userManager;

        public HomeController(AppDbContext context, UserManager<UserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index(string filter = "all" , string searchTerm="" , string sortOrder = "newest")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            var feed = new List<Object>();
            var ItemQuery = _context.Item.Include(i => i.User).AsQueryable();
            var ServiceQuery = _context.Services.Include(s => s.User).AsQueryable();
            var ReqQuery = _context.Requests.Include(r => r.User).AsQueryable();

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

            //Include joins the users table; AsQueryable means don't run the query yet, imma still add more where conditions 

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

            ViewBag.Borrows = await _context.Borrows
                .Where(b => b.UserId == currentUserId)
                .OrderByDescending(b => b.RequestedAt)
                .ToListAsync();

            ViewBag.Assists = await _context.Assist
                .Where(a => a.HelperUserId == currentUserId)
                .OrderByDescending(a => a.OfferedAt)
                .ToListAsync();

            //default sort newest to oldest by createdAt

            // Collect all post author IDs shown in the feed
            var userIdsInFeed = new HashSet<string>();
            foreach (var post in sortedFeed)
            {
                if (post is RequestsModel r && !string.IsNullOrEmpty(r.UserId))
                {
                    userIdsInFeed.Add(r.UserId);
                }
                else if (post is Item i && !string.IsNullOrEmpty(i.UserId))
                {
                    userIdsInFeed.Add(i.UserId);
                }
                else if (post is Service s && !string.IsNullOrEmpty(s.UserId))
                {
                    userIdsInFeed.Add(s.UserId);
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}