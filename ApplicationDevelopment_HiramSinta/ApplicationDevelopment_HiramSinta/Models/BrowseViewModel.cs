using System.ComponentModel.DataAnnotations;
using ApplicationDevelopment_HiramSinta.ViewModels;

namespace ApplicationDevelopment_HiramSinta.ViewModels
{
    // Pinag-isang model na kumakatawan sa isang card sa Browse feed (puwedeng Item o Service)
    public class BrowseFeedItemViewModel
    {
        // Palatandaan kung Service (true) o Item (false) ang record na ito
        public bool IsService { get; set; }

        // Common fields na parehong meron ang Item at Service
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        // Field na para sa Item lang (null kapag Service)
        public int? Quantity { get; set; }
    }

    // Main ViewModel na ipinapasa sa BrowsingFeed.cshtml
    public class BrowseViewModel
    {
        // Hinahawakan ang sinearch ng user para maibalik sa search bar
        public string? SearchTerm { get; set; }

        // Pinagsama at naka-random na listahan ng Items at Services
        public List<BrowseFeedItemViewModel> FeedItems { get; set; } = new();
    }
}
