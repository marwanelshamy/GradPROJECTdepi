using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.Wishlist;

namespace PropAi.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IWishlistService _wishlistService;
        private readonly UserManager<User> _userManager;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public WishlistController(
            IWishlistService wishlistService,
            UserManager<User> userManager)
        {
            _wishlistService = wishlistService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /Wishlist/Index
        // Shows all saved properties for logged in user
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var wishlists = await _wishlistService.GetByUserIdAsync(userId);

            var vm = new WishlistViewModel
            {
                Properties = wishlists.Select(w =>
                    new PropAi.ViewModels.Property.PropertyCardViewModel
                    {
                        Id = w.Property.Id,
                        Title = w.Property.Title,
                        Price = w.Property.Price,
                        Location = w.Property.Location,
                        Area = w.Property.Area,
                        Type = w.Property.Type,
                        ImagePath = w.Property.Images?
                                       .FirstOrDefault()?.ImagePath,
                        CompanyName = w.Property.CompanyProject?
                                       .DeveloperCompany?.Name
                    }).ToList(),
                TotalCount = wishlists.Count
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Wishlist/Add
        // Add property to wishlist
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Add(int propertyId)
        {
            var userId = _userManager.GetUserId(User);

            await _wishlistService.AddAsync(userId, propertyId);

            TempData["Success"] = "Property saved to wishlist!";

            return RedirectToAction("Details", "Property",
                new { id = propertyId });
            // After adding → go back to property details page
        }

        // ─────────────────────────────────────────
        // POST /Wishlist/Remove
        // Remove property from wishlist
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Remove(int propertyId)
        {
            var userId = _userManager.GetUserId(User);

            await _wishlistService.RemoveAsync(userId, propertyId);

            TempData["Success"] = "Property removed from wishlist.";

            return RedirectToAction("Index");
            // After removing → go back to wishlist page
        }

        // ─────────────────────────────────────────
        // POST /Wishlist/Toggle
        // Add if not saved, Remove if already saved
        // Used by the heart button on property cards
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Toggle(
            int propertyId, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);

            var isInWishlist = await _wishlistService
                .IsInWishlistAsync(userId, propertyId);

            if (isInWishlist)
            {
                await _wishlistService.RemoveAsync(userId, propertyId);
                TempData["Success"] = "Removed from wishlist.";
            }
            else
            {
                await _wishlistService.AddAsync(userId, propertyId);
                TempData["Success"] = "Saved to wishlist!";
            }

            // Go back to where user was
            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }
    }
}