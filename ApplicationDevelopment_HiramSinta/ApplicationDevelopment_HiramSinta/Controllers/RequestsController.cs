using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Models.ViewModels;
using ApplicationDevelopment_HiramSinta.Data;
using Microsoft.EntityFrameworkCore;


namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize] //Comment to test w/o login
    public class RequestsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<UserModel> _userManager;

        public RequestsController(AppDbContext context, UserManager<UserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Create", new RequestsViewModel { isUrgent = false });
        }

        [HttpGet]
        public IActionResult Create_Urgent()
        {
            return View("Create", new RequestsViewModel { isUrgent = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestsViewModel model)
        {
            if (ModelState.IsValid)
            {
                string? savedFilePath = null;

                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized(); //Must be logged in to create a post
                }

                if (model.Photo != null)
                {
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "requests");
                    Directory.CreateDirectory(uploadFolder);

                    string UniqueFileName = Guid.NewGuid().ToString() + "_" + model.RequestID + Path.GetExtension(model.Photo.FileName);
                    string filePath = Path.Combine(uploadFolder, UniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Photo.CopyToAsync(fileStream);
                    }

                    savedFilePath = "/images/requests/" + UniqueFileName;
                }

                var request = new RequestsModel
                {
                    Title = model.Title,
                    RequestType = model.RequestType,
                    Description = model.Description,
                    Quantity = model.Quantity,
                    NeedBy = model.NeedBy,
                    isUrgent = model.isUrgent,
                    PhotoPath = savedFilePath,
                    UserId = user.Id
                };
                _context.Requests.Add(request);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(model.isUrgent ? "CreateUrgent" : "Create", model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) return NotFound();

            var request = await _context.Requests.FindAsync(id);
            if (request == null) return NotFound();


            if (request.UserId != _userManager.GetUserId(User)) return Forbid();
            //Along with [Authorize] so only the user can edit it (viewing form part)

            var viewModel = new RequestsViewModel
            {
                RequestID = request.RequestID,
                Title = request.Title,
                RequestType = request.RequestType,
                Description = request.Description,
                Quantity = request.Quantity,
                NeedBy = request.NeedBy,
                isUrgent = request.isUrgent,
                PhotoPath = request.PhotoPath
            };

            return View("Edit", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RequestsViewModel model)
        {
            if (model.RequestType == "Item" && model.Quantity < 1)
            {
                ModelState.AddModelError("Quantity", "Quantity must be at least 1 for an item.");
            } //Check if this is really needed?

            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            var request = await _context.Requests.FindAsync(model.RequestID);
            if (request == null)
            {
                return NotFound();
            }

            if (request.UserId != _userManager.GetUserId(User)) return Forbid();
            //Along with [Authorize] so only the user can edit it (saving part)

            if (model.Photo != null) //only occurs when user changes photo
            {
                if (!string.IsNullOrEmpty(request.PhotoPath)) //Deletes old photo
                {
                    string oldFullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", request.PhotoPath.TrimStart('/'));

                    if (System.IO.File.Exists(oldFullPath))
                    {
                        System.IO.File.Delete(oldFullPath);
                    }
                }

                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "requests");
                Directory.CreateDirectory(uploadFolder);

                string UniqueFileName = Guid.NewGuid().ToString() + "_" + model.RequestID + Path.GetExtension(model.Photo.FileName);
                string filePath = Path.Combine(uploadFolder, UniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Photo.CopyToAsync(fileStream);
                }

                request.PhotoPath = "/images/requests/" + UniqueFileName;
            }

            request.Title = model.Title;
            request.RequestType = model.RequestType;
            request.Description = model.Description;
            request.Quantity = model.Quantity;
            request.NeedBy = model.NeedBy;
            request.isUrgent = model.isUrgent;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.Requests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            if (request.UserId != _userManager.GetUserId(User)) return Forbid();
            //Along with [Authorize] so only the user can delete it

            // Delete the image file from wwwroot
            if (!string.IsNullOrEmpty(request.PhotoPath))
            {
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", request.PhotoPath.TrimStart('/'));

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            // Delete related Assist records first to avoid FK constraint error
            var relatedAssists = await _context.Assist
                .Where(a => a.RequestId == request.RequestID)
                .ToListAsync();

            if (relatedAssists.Any())
            {
                _context.Assist.RemoveRange(relatedAssists);
            }

            _context.Requests.Remove(request); //sets the query DELETE request(row of the current object) in Requests(table)
            await _context.SaveChangesAsync(); //runs the query

            return RedirectToAction("Index", "Home");
        }
    }
}