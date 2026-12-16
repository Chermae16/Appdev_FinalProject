using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplicationDevelopment_HiramSinta.Models
{
    public class Item
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; } = 0;
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        public bool? IsAvailable { get; set; } = true;
        public DateTime PostedAt { get; set; } = DateTime.Now;
        public string? ImageUrl { get; set; } = string.Empty;


        public string UserId { get; set; } = string.Empty;
        public UserModel? User { get; set; }
        
    }
}
