using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models.ViewModels
{
    public class BorrowCreateViewModel
    {
        public int? ItemId { get; set; }
        public int? ServiceId { get; set; }

        public string? Item { get; set; } = string.Empty;
        public string? Service { get; set; } = string.Empty;
        public string Type { get; set; } = "Item";
        public int? AvailableQuantity { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;

        [Required(ErrorMessage = "Needed date and time is required.")]
        [DataType(DataType.Date)]
        public DateTime NeedBy { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Return date and time is required.")]
        [DataType(DataType.Date)]
        public DateTime ReturnBy { get; set; } = DateTime.Now.AddHours(1);

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

        [Range(1, 5)]
        public int? OwnerRating { get; set; } // Rating ng borrower para sa item/service owner

        [Range(1, 5)]
        public int? BorrowerRating { get; set; } // Rating namn ng owner para sa borrower
    }
}