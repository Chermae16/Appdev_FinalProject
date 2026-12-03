using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models.ViewModels
{
    public class RequestsViewModel
    {
        public int RequestID { get; set; } //for Edit 

        [Required(ErrorMessage = "Title is required."), StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Request Type is required.")]
        public string RequestType { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Quantity is required for Items."), Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; } //Only for item request type

        [Required(ErrorMessage = "Need By Date is required.")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime NeedBy { get; set; } = DateTime.Now;

        public bool isUrgent { get; set; }

        public IFormFile? Photo { get; set; }

        public string? PhotoPath { get; set; } //To show the image in Edit

    }
}
