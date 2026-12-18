using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<UserModel> signInManager;
        private readonly UserManager<UserModel> userManager;

        public AccountController(SignInManager<UserModel> signInManager, UserManager<UserModel> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(model.StudentId!);

                if (user == null && (user = await userManager.FindByEmailAsync(model.Email!)) == null)
                {
                    ModelState.AddModelError(string.Empty, "Account does not exist. Please register first.");
                    return View(model);
                }

                if (user.NormalizedEmail != model.Email.ToUpper())
                {
                    ModelState.AddModelError(string.Empty, "Email, Student ID, or Password is incorrect.");
                    return View(model);
                }

                if (user.AccountStatus == "Pending")
                {
                    ModelState.AddModelError(string.Empty, "Your account verification is still pending. Please wait for approval.");
                    return View(model);
                }

                if (user.AccountStatus == "Rejected")
                {
                    ModelState.AddModelError(string.Empty, "Your account registration has been rejected. Please try again with a valid ID.");
                    return View(model);
                }

                var result = await signInManager.PasswordSignInAsync(model.StudentId, model.Password, false, false);
                //Checks if the StudentID and Password is correct, the two false are for "Remember Me" and "Lockout on Failure"

                if (result.Succeeded)
                {
                    if (await userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("Dashboard", "Admin"); //If admin, to dashboard
                    }
                    return RedirectToAction("Index", "Home"); //main feed
                }

                ModelState.AddModelError(string.Empty, "Email, Student ID, or Password is incorrect.");
                return View(model);
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                //Allows rejected users to be notified when trying to log in and register again
                var existingUser = await userManager.FindByNameAsync(model.StudentId)
                   ?? await userManager.FindByEmailAsync(model.Email);

                if (existingUser != null && existingUser.AccountStatus == "Rejected")
                {
                    await userManager.DeleteAsync(existingUser);
                }

                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "tempIDs"); //path to wwwroot/images/tempIDs
                Directory.CreateDirectory(uploadFolder); //Creates the folder if it doesn't exist 

                string UniqueFileName = Guid.NewGuid().ToString() + "_" + model.StudentId + Path.GetExtension(model.IDPicture!.FileName); //creates a unique filename for the uploaded file
                string filePath = Path.Combine(uploadFolder, UniqueFileName); //combines upload folder path & unique filename for the file path

                using (var fileStream = new FileStream(filePath, FileMode.Create)) //Honestly don't know what this is-
                {
                    await model.IDPicture.CopyToAsync(fileStream); //Uploads the pic in wwwroot through path
                }

                string savedFilePath = "/images/tempIDs/" + UniqueFileName; //path to the uploaded file

                UserModel user = new UserModel
                {
                    FirstName = model.FirstName,
                    MiddleName = model.MiddleName,
                    LastName = model.LastName,
                    Suffix = model.Suffix,
                    StudentId = model.StudentId,
                    UserName = model.StudentId, //required, just think of it like primary key
                    Email = model.Email,
                    IDPicturePath = savedFilePath,
                };

                var result = await userManager.CreateAsync(user, model.Password); //basically says wait while I talk with database

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Registration submitted! Please wait for approval as we review your registration";
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath); //Deletes the pic if there was an error?
                    }
                    
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    } //tells the password restriction violations

                    return View(model);
                }
            }
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string studentId, string email, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(studentId) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                ModelState.AddModelError("", "All fields are required.");
                return View();
            }

            var user = await userManager.Users
                .FirstOrDefaultAsync(u => u.StudentId == studentId && u.Email == email);

            if (user == null)
            {
                ModelState.AddModelError("", "No account matched that Student ID and Email.");
                return View();
            }

            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, resetToken, newPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password reset successful! Try logging in again.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View();
        }
    }
}
