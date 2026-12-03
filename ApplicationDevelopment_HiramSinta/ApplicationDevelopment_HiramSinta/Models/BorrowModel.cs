using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models
{
    public class BorrowModel
    {
        [Key]
        public int BorrowId { get; set; }
        public string Type { get; set; } = string.Empty;
        public int? Quantity { get; set; }
        public DateTime NeedBy { get; set; } 
        public DateTime ReturnBy { get; set; }
        public string Status { get; set; } = string.Empty;


        public string UserId { get; set; } = string.Empty;
        public UserModel? User { get; set; }
    }
}
