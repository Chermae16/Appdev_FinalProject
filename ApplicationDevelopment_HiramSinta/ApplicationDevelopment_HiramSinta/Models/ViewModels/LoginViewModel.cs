using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")] //More on the email format?
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student ID is required."), StringLength(15, ErrorMessage = "Student ID must be YYYY-XXXXX-XX-0")]
        public string StudentId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]   //It's the * * * * thing
        public string Password { get; set; } = string.Empty;
    }
}
