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
    public class ItemController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private readonly UserManager<UserModel> _userManager;

        public ItemController(AppDbContext context, IWebHostEnvironment environment, UserManager<UserModel> userManager)
        {
            _context = context;
            _environment = environment;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Item
                .Select(i => new ItemFormViewModel
                {
                    Id = i.Id,
                    Title = i.Title,
                    Quantity = i.Quantity,
                    Description = i.Description,
                    Price = i.Price,
                    ImageUrl = i.ImageUrl
                })
                .ToListAsync();

            return View(items);
        }

        public IActionResult Create()
        {
            return View("CreateTab", new ItemFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("CreateTab", vm);

            string? savedImageUrl = null;

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(); //Must be logged in to create a post
            }

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "items");
                Directory.CreateDirectory(uploadsFolder);

                string extension = Path.GetExtension(vm.ImageFile.FileName);
                string uniqueFileName = $"{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(fileStream);
                }

                savedImageUrl = $"/images/items/{uniqueFileName}";
            }

            var item = new Item
            {
                Title = vm.Title,
                Quantity = vm.Quantity,
                Description = vm.Description,
                Price = vm.Price,
                ImageUrl = savedImageUrl,
                UserId = user.Id
            };

            _context.Item.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) return NotFound();

            var item = await _context.Item.FindAsync(id);
            if (item == null) return NotFound();

            if (item.UserId != _userManager.GetUserId(User)) return Forbid();

            var vm = new ItemFormViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Quantity = item.Quantity,
                Description = item.Description,
                Price = item.Price,
                ImageUrl = item.ImageUrl
            };

            return View("EditTab", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ItemFormViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            var item = await _context.Item.FindAsync(id);
            if (item == null) return NotFound();

            if (item.UserId != _userManager.GetUserId(User)) return Forbid();

            if (!ModelState.IsValid)
            {
                vm.ImageUrl = item.ImageUrl;
                return View("EditTab", vm);
            }

            item.Title = vm.Title;
            item.Quantity = vm.Quantity;
            item.Description = vm.Description;
            item.Price = vm.Price;


            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "items");
                Directory.CreateDirectory(uploadsFolder);

                string extension = Path.GetExtension(vm.ImageFile.FileName);
                string uniqueFileName = $"{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(fileStream);
                }

                item.ImageUrl = $"/images/items/{uniqueFileName}";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Item.FindAsync(id);
            if (item != null)
            {
                string? imageUrlToDelete = item.ImageUrl;

                _context.Item.Remove(item);
                await _context.SaveChangesAsync();

                DeleteImageFile(imageUrlToDelete);
            }

            if (item.UserId != _userManager.GetUserId(User)) return Forbid();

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