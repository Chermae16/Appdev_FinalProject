using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models
{
    public class BorrowModel
    {
        [Key]
        public int BorrowId { get; set; }
        public int? ItemId { get; set; }
        public Item? Item { get; set; } // Bridge papunta sa Item na table

        public int? ServiceId { get; set; } //Basically just a bridge papunta sa Service
        public Service? Service { get; set; }
        public string Type { get; set; } = string.Empty;
        public int? Quantity { get; set; } = 1;
        public DateTime NeedBy { get; set; } 
        public DateTime? ReturnBy { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public string UserId { get; set; } = string.Empty;
        public UserModel? User { get; set; } //Bride papunta sa UserModel so we can access ung UserId
        
        [Range(1, 5)]
        public int? OwnerRating { get; set; } // Rating ng borrower para sa item/service owner

        [Range(1, 5)]
        public int? BorrowerRating { get; set; } // Rating namn ng owner para sa borrower
    }
}
