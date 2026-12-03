using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    public class BrowseController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor: ini-inject ang database context para makapag-query sa tables
        public BrowseController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            //Prepparation ng base queries nang hindi pa ine-execute sa database
            var itemQuery = _context.Item.AsQueryable();
            var serviceQuery = _context.Services.AsQueryable();

            //Kapag may tinype si user sa search bar, i-filter parehong Item at Services kung ung sinearch is nasa title or description
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                itemQuery = itemQuery.Where(i =>
                    i.Title.Contains(searchTerm) ||
                    (i.Description != null && i.Description.Contains(searchTerm)));

                serviceQuery = serviceQuery.Where(s =>
                    s.Title.Contains(searchTerm) ||
                    (s.Description != null && s.Description.Contains(searchTerm)));
            }

            //Basta kinukuha ang matching Items at kino-convert sa BrowseFeedItemViewModel (IsService = false)
            var mappedItems = await itemQuery
                .Select(i => new BrowseFeedItemViewModel
                {
                    IsService = false,
                    Id = i.Id,
                    Title = i.Title,
                    Quantity = i.Quantity,
                    Description = i.Description,
                    Price = i.Price,
                    ImageUrl = i.ImageUrl
                })
                .ToListAsync();

            // Same sa items lng din (IsService = true)
            var mappedServices = await serviceQuery
                .Select(s => new BrowseFeedItemViewModel
                {
                    IsService = true,
                    Id = s.ServiceId,
                    Title = s.Title,
                    Quantity = null,
                    Description = s.Description,
                    Price = s.Price,
                    ImageUrl = s.ImageUrl
                })
                .ToListAsync();

            //Pinagsasama yung list of items and services sa iisang collection
            var combinedFeed = mappedItems.Concat(mappedServices).ToList();

            //I-shuffle sila rito, para magkakahalo-halo nang random ang Items at Services
            for (int i = combinedFeed.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (combinedFeed[i], combinedFeed[j]) = (combinedFeed[j], combinedFeed[i]);
            }

            // Ilagay sa BrowseViewModel tas tsaka ipasa sa BrowsingFeed.cshtml
            var viewModel = new BrowseViewModel
            {
                SearchTerm = searchTerm,
                FeedItems = combinedFeed
            };

            return View("BrowsingFeed", viewModel);
        }
    }
}