using ApplicationDevelopment_HiramSinta.Data;
using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.ViewModels;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize] //Comment to test w/o login
    public class ServiceController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<UserModel> _userManager;

        public ServiceController(AppDbContext context, IWebHostEnvironment environment, UserManager<UserModel> userManager)
        {
            _context = context;
            _environment = environment;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.Services
                .Select(s => new ServicesFormModel
                {
                    Id = s.ServiceId,
                    Title = s.Title,
                    Description = s.Description,
                    Price = s.Price,
                    ImageUrl = s.ImageUrl
                })
                .ToListAsync();

            return View("IndexView", services);
        }

        public IActionResult Create()
        {
            return View("CreateTabView", new ServicesFormModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServicesFormModel vm)
        {
            if (!ModelState.IsValid)
                return View("CreateTabView", vm);

            string? savedImageUrl = null;

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(); //Must be logged in to create a post
            }

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "services");
                Directory.CreateDirectory(uploadsFolder);

                string extension = Path.GetExtension(vm.ImageFile.FileName);
                string uniqueFileName = $"{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(fileStream);
                }

                savedImageUrl = $"/images/services/{uniqueFileName}";
            }

            var service = new Service
            {
                Title = vm.Title,
                Description = vm.Description,
                Price = vm.Price,
                ImageUrl = savedImageUrl,
                UserId = user.Id
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) return NotFound();

            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            if (service.UserId != _userManager.GetUserId(User)) return Forbid();

            var vm = new ServicesFormModel
            {
                Id = service.ServiceId,
                Title = service.Title,
                Description = service.Description,
                Price = service.Price,
                ImageUrl = service.ImageUrl
            };

            return View("EditTabView", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServicesFormModel vm)
        {
            if (id != vm.Id) return NotFound();

            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            if (service.UserId != _userManager.GetUserId(User)) return Forbid();

            if (!ModelState.IsValid)
            {
                vm.ImageUrl = service.ImageUrl;
                return View("EditTabView", vm);
            }

            string? oldImageUrl = service.ImageUrl;

            service.Title = vm.Title;
            service.Description = vm.Description;
            service.Price = vm.Price;

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "services");
                Directory.CreateDirectory(uploadsFolder);

                string extension = Path.GetExtension(vm.ImageFile.FileName);
                string uniqueFileName = $"{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(fileStream);
                }

                service.ImageUrl = $"/images/services/{uniqueFileName}";
            }

            await _context.SaveChangesAsync();

            if (service.ImageUrl != oldImageUrl)
            {
                DeleteImageFile(oldImageUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                string? imageUrlToDelete = service.ImageUrl;

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();

                DeleteImageFile(imageUrlToDelete);
            }

            if (service.UserId != _userManager.GetUserId(User)) return Forbid();

            return RedirectToAction(nameof(Index));
        }

        private void DeleteImageFile(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            string relativePath = imageUrl.TrimStart('~', '/').Replace('/', Path.DirectorySeparatorChar);
            string fullPath = Path.Combine(_environment.WebRootPath, relativePath);

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}