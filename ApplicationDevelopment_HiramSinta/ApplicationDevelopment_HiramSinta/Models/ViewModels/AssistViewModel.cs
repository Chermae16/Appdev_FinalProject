using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models.ViewModels
{
    public class AssistViewModel
    {
        public int? AssistId { get; set; }

        [Required]
        public int RequestId { get; set; }
        public string RequestorName { get; set; } = string.Empty; // wala ites sa model pero maaccess na siya since may kinuha nmn na natin ung mga ids
        public string HelperName { get; set; } = string.Empty; // same sa taas
        public string Status { get; set; } = "Pending";

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
        public DateTime OfferedAt { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int? HelperRating { get; set; } // Rating ng requestor para sa nag-assist

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int? RequestorRating { get; set; } // Rating ng nag-assist para sa requestor
    }
}
