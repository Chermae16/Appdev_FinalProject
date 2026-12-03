using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ApplicationDevelopment_HiramSinta.ViewModels
{
    public class ItemFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; } 

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}