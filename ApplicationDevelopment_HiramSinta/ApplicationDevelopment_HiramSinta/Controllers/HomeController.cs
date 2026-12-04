using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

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
            
            //default sort newest to oldest by createdAt
            //If u add more models youll have to make r switch {RequestModel request => request.CreatedAt, OtherModel other => other.CreatedAt, _ => DateTime.MinValue} to sort by createdAt???

            return View(sortedFeed);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
