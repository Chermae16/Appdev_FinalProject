using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.ViewModels
{
    public class ServicesFormModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
        public int? UserId { get; set; }
        public string? UserOwner { get; set; }
    }
}
