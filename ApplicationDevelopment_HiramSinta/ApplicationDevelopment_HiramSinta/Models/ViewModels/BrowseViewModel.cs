using System.ComponentModel.DataAnnotations;
using ApplicationDevelopment_HiramSinta.ViewModels;

namespace ApplicationDevelopment_HiramSinta.ViewModels
{
    public class BrowseFeedItemViewModel
    {
        // Palatandaan kung Service o Item ung record  
        public bool IsService { get; set; }

        // Common fields na parehong meron ang Item at Service
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        // Field na para sa Item lang , null sia for service)
        public int? Quantity { get; set; }
    }

    // Main ViewModel na ipinapasa sa BrowsingFeed.cshtml
    public class BrowseViewModel
    {
        // Basta dian na iistore ung isesearch ng user
        public string? SearchTerm { get; set; }

        // Pinagsama tas naka-random na listahan ng Items at Services
        public List<BrowseFeedItemViewModel> FeedItems { get; set; } = new();
    }
}
