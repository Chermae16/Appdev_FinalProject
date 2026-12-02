using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(model.StudentId, model.Password, false, false);
                //Checks if the StudentID and Password is correct, the two false are for "Remember Me" and "Lockout on Failure"

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home"); //main feed
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Email, Student ID, or Password is incorrect.");
                    return View(model);
                }
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
             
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
    }
}
