using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplicationDevelopment_HiramSinta.Models
{
    public class AssistModel
    {
        [Key]
        public int AssistId { get; set; }
        public int RequestId { get; set; }
        public RequestsModel? Request { get; set; }
        public string HelperUserId { get; set; } = string.Empty;
        public UserModel? HelperUser { get; set; }
        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public DateTime OfferedAt { get; set; } = DateTime.Now;
        public DateTime? RespondedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        [Range(1, 5)]
        public int? HelperRating { get; set; } // Rating ng requestor para sa nag-assist
        [Range(1, 5)]
        public int? RequestorRating { get; set; } // Rating ng nag-assist para sa requestor
    }
}
