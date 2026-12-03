using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<UserModel> userManager;
        private readonly IWebHostEnvironment env;
        public AdminController (UserManager<UserModel> userManager, IWebHostEnvironment env)
        {
            this.userManager = userManager;
            this.env = env;
        }
        public async Task<IActionResult> Dashboard()
        {
            var pendingUsers = await userManager.Users
                .Where(u => u.AccountStatus == "Pending")
                .ToListAsync();

            return View(pendingUsers);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            DeleteIdPhoto(user.IDPicturePath);
            user.IDPicturePath = null;
            user.AccountStatus = "Approved";
            await userManager.UpdateAsync(user);

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            DeleteIdPhoto(user.IDPicturePath);
            user.IDPicturePath = null;
            user.AccountStatus = "Rejected";
            await userManager.UpdateAsync(user);
            
            return RedirectToAction("Dashboard");
        }

        private void DeleteIdPhoto(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            
            var fullPath = Path.Combine(env.WebRootPath, relativePath.TrimStart('/'));
            
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
