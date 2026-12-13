using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize]  //Comment to test w/o login
    public class MyPostsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<UserModel> _userManager;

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

            ViewBag.Borrows = await _context.Borrows
                .Include(b => b.User)
                .Where(b => (b.Item != null && b.Item.UserId == currentUserId) || (b.Service != null && b.Service.UserId == currentUserId))
                .OrderByDescending(b => b.RequestedAt)
                .ToListAsync();

            ViewBag.Assists = await _context.Assist
                .Include(a => a.HelperUser)
                .Where(a => a.Request != null && a.Request.UserId == currentUserId)
                .OrderByDescending(a => a.OfferedAt)
                .ToListAsync();

            return View(sortedFeed);
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id, string type)
        {
            if(type == "Borrow")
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

    }
}
