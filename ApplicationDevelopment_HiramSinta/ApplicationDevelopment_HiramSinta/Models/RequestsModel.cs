using System.ComponentModel.DataAnnotations;
namespace ApplicationDevelopment_HiramSinta.Models
{
    public class RequestsModel
    {
        [Key]
        public int RequestID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public DateTime NeedBy { get; set; }


        public bool isUrgent { get; set; }
        public bool isAccepted { get; set; } = false;
        public bool isCompleted { get; set; } = false;

        public string? PhotoPath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string UserId { get; set; } = string.Empty; //Looks for the UserId to know the user 
        public UserModel? User { get; set; } //Navigation property to the user who created the request
    }
}
