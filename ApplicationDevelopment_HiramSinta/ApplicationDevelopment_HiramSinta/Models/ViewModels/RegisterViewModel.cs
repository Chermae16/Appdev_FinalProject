using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Last Name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First Name is required.")]
        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }
        public string? Suffix { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student ID is required."), StringLength(15, ErrorMessage = "Student ID must be YYYY-XXXXX-XX-0")]
        public string StudentId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "ID Picture is required.")]
        public IFormFile? IDPicture { get; set; }

        //Remember to add validation for the ID picture next time
    }
}
