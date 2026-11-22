using Microsoft.AspNetCore.Identity;

namespace ApplicationDevelopment_HiramSinta.Models
{
    public class UserModel : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } // Optional 
        public string LastName { get; set; } = string.Empty;
        public string? Suffix { get; set; } // Optional 
        public string StudentId { get; set; } = string.Empty;


        //email and passwordHash are already at IdentityUser
        //ID picture for verification to be added later
    }
}
