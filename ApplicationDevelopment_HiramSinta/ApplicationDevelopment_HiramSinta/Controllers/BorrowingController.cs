using System.Security.Claims;
using ApplicationDevelopment_HiramSinta.Data; 
using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Controllers
{
    [Authorize]
    public class BorrowingController : Controller
    {
        private readonly AppDbContext _context;

        public BorrowingController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> BorrowingCreateForm(int? itemId, int? serviceId)
        {
            if (itemId == null && serviceId == null)
            {
                return BadRequest("Please select an Item or Service to borrow.");
            }

            var vm = new BorrowCreateViewModel
            {
                ItemId = itemId,
                ServiceId = serviceId
            };

            if (itemId.HasValue)
            {
                var item = await _context.Item.FindAsync(itemId.Value);
                if (item == null) return NotFound();

                vm.Item = item.Title;
                vm.Type = "Item";
                vm.AvailableQuantity = item.Quantity;
            }
            else if (serviceId.HasValue)
            {
                var service = await _context.Services.FindAsync(serviceId.Value);
                if (service == null) return NotFound();

                vm.Service = service.Title;
                vm.Type = "Service";
                vm.Quantity = 1;
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowingCreateForm(BorrowCreateViewModel vm)
        {
            if (vm.ItemId == null && vm.ServiceId == null)
            {
                ModelState.AddModelError("", "No Item or Service selected.");
            }

            if (vm.ReturnBy < vm.NeedBy)
            {
                ModelState.AddModelError(nameof(vm.ReturnBy), "Return date and time must be later than the needed date and time.");
            }

            if (vm.ItemId.HasValue)
            {
                var item = await _context.Item.FindAsync(vm.ItemId.Value);
                if (item == null) return NotFound();

                vm.Item = item.Title;
                vm.Type = "Item";
                vm.AvailableQuantity = item.Quantity;

                if (item.Quantity <= 0 || item.IsAvailable == false)
                {
                    ModelState.AddModelError("", "This item is currently unavailable.");
                }
                else if (vm.Quantity > item.Quantity)
                {
                    ModelState.AddModelError(nameof(vm.Quantity), $"Only {item.Quantity} available in stock.");
                }
            }
            else if (vm.ServiceId.HasValue)
            {
                var service = await _context.Services.FindAsync(vm.ServiceId.Value);
                if (service == null) return NotFound();

                vm.Service = service.Title;
                vm.Type = "Service";
                vm.Quantity = 1;
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            var borrow = new BorrowModel
            {
                ItemId = vm.ItemId,
                ServiceId = vm.ServiceId,
                Type = vm.ItemId.HasValue ? "Item" : "Service",
                Quantity = vm.Type == "Service" ? 1 : vm.Quantity,
                NeedBy = vm.NeedBy,
                ReturnBy = vm.ReturnBy,
                RequestedAt = DateTime.Now,
                Status = "Pending",
                Notes = vm.Notes,
                UserId = currentUserId
            };

            _context.Borrows.Add(borrow);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssistRequest(int requestId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Challenge();
            }

            var requestPost = await _context.Requests.FindAsync(requestId);
            if (requestPost == null)
            {
                return NotFound();
            }

            var assist = new AssistModel
            {
                RequestId = requestId,
                HelperUserId = currentUserId,
                Status = "Pending",
                OfferedAt = DateTime.Now
            };

            _context.Assist.Add(assist);
            await _context.SaveChangesAsync();

            TempData["AssistMessage"] = "Your request to assist has been submitted. Waiting for the requestor to accept or decline.";
            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> Index() //Possible tanggalin kasi dapat gagawan ko toh ng view para sa my post tab
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var myBorrows = await _context.Borrows
                .Include(b => b.Item)
                    .ThenInclude(i => i!.User)
                .Include(b => b.Service)
                    .ThenInclude(s => s!.User)
                .Include(b => b.User)
                .Where(b => b.UserId == currentUserId)
                .OrderByDescending(b => b.RequestedAt)
                .ToListAsync();

            return View(myBorrows);
        }
    }
}