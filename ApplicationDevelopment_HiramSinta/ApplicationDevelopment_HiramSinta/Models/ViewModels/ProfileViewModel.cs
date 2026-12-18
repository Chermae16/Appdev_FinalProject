using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models.ViewModels
{
    public class ProfileViewModel
    {
        public string? UserId { get; set; }
        public bool isUser { get; set; } //Controls private and public view
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Suffix { get; set; }
        public string? Email { get; set; } //Private view
        public float? Rating { get; set; } = 0.0f;

        //Editable fields
        public string? Department { get; set; } = string.Empty;
        public string? CourseYearSec { get; set; } = string.Empty;

        [RegularExpression(@"^(09|\+639)\d{9}$", ErrorMessage = "Please enter a valid contact number in 09XXXXXXXXX or +639XXXXXXXXX format.")]
        public string? Contact { get; set; } = string.Empty;
        public string? SocialMedia { get; set; } = string.Empty;
    }
}
