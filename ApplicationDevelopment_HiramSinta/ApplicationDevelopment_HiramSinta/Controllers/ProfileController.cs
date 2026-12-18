using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//Check if nagamit lahat later lol

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<UserModel> _userManager;
        private readonly AppDbContext _context;

        public ProfileController(UserManager<UserModel> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Details(string? Id)
        {
            var currentUser = await _userManager.GetUserAsync(User); //Gets the current user logged in
            if (currentUser == null) return Unauthorized();

            bool isUser = string.IsNullOrEmpty(Id) || (Id == currentUser.Id); //Checks if it's the user's own profile (true)

            var userProfile = isUser ? currentUser : await _userManager.FindByIdAsync(Id); //finds the user by Id if not the current user

            if (userProfile == null) return NotFound();

            var viewModel = new ProfileViewModel
            {
                UserId = userProfile.Id,
                isUser = isUser,
                FirstName = userProfile.FirstName,
                MiddleName = userProfile.MiddleName,
                LastName = userProfile.LastName,
                Suffix = userProfile.Suffix,
                Email = isUser ? userProfile.Email : null, //hides the field in public view
                Rating = userProfile.Rating,
                Department = userProfile.Department,
                CourseYearSec = userProfile.CourseYearSec,
                Contact = userProfile.Contact,
                SocialMedia = userProfile.SocialMedia
            };

            // Compute live average rating (1 rating per BorrowId / AssistId)
            var borrowScores = await _context.Borrows
                .Where(b => (b.OwnerRating.HasValue && (b.Item != null ? b.Item.UserId : (b.Service != null ? b.Service.UserId : null)) == userProfile.Id)
                         || (b.BorrowerRating.HasValue && b.UserId == userProfile.Id))
                .Select(b => b.UserId == userProfile.Id ? b.BorrowerRating!.Value : b.OwnerRating!.Value)
                .ToListAsync();

            var assistScores = await _context.Assist
                .Where(a => (a.HelperRating.HasValue && a.HelperUserId == userProfile.Id)
                         || (a.RequestorRating.HasValue && a.Request != null && a.Request.UserId == userProfile.Id))
                .Select(a => a.HelperUserId == userProfile.Id ? a.HelperRating!.Value : a.RequestorRating!.Value)
                .ToListAsync();

            var allScores = borrowScores.Concat(assistScores).ToList();
            ViewBag.AvgRating = allScores.Count > 0 ? Math.Round(allScores.Average(), 1) : (double?)null;

            return View("Details", viewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var viewModel = new ProfileViewModel
            {
                Department = user.Department,
                CourseYearSec = user.CourseYearSec,
                Contact = user.Contact,
                SocialMedia = user.SocialMedia
            };

            return View("Edit", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.Department = model.Department;
            user.CourseYearSec = model.CourseYearSec;
            user.Contact = model.Contact;
            user.SocialMedia = model.SocialMedia;

            await _userManager.UpdateAsync(user);

            return RedirectToAction("Details", "Profile");
        }
    }
}