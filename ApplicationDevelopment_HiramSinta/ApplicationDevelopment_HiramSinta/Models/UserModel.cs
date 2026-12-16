using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ApplicationDevelopment_HiramSinta.Models
{
    public class UserModel : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } // Optional 
        public string LastName { get; set; } = string.Empty;
        public string? Suffix { get; set; } // Optional 
        public string StudentId { get; set; } = string.Empty;
        public string? IDPicturePath { get; set; } = string.Empty;
        public string AccountStatus { get; set; } = "Pending";
        public float? Rating { get; set; } = 0.0f;

        public string? Department { get; set; } = string.Empty;
        public string? CourseYearSec { get; set; } = string.Empty;
        public string? Contact { get; set; } = string.Empty;
        public string? SocialMedia { get; set; } = string.Empty;

    }
}
