using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.Profile;
using WebApplication1.Data;
using PropAi.Data;

namespace PropAi.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly UserManager<User> _userManager;
        private readonly IPropertyService _propertyService;
        private readonly IWishlistService _wishlistService;
        private readonly INotificationService _notificationService;
        private readonly AppDbContext _context;
        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public ProfileController(
         UserManager<User> userManager,
         IPropertyService propertyService,
         IWishlistService wishlistService,
         INotificationService notificationService,
         AppDbContext context) // ← add this
        {
            _userManager = userManager;
            _propertyService = propertyService;
            _wishlistService = wishlistService;
            _notificationService = notificationService;
            _context = context; // ← add this
        }

        // ─────────────────────────────────────────
        // GET /Profile/Index
        // Shows user profile page
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            // Get user's properties if seller
            var properties = new List<PropAi.Models.Property>();
            if (user.Role == PropAi.Data.Enum.UserRole.Seller)
            {
                properties = await _propertyService
                    .GetBySellerIdAsync(userId);
            }

            // Get wishlist
            var wishlists = await _wishlistService
                .GetByUserIdAsync(userId);

            // Get unread notifications count
            var unreadCount = await _notificationService
                .GetUnreadCountAsync(userId);


            var recentlyViewed = await _context.RecentlyViewed
          .Include(r => r.Property)
              .ThenInclude(p => p.Images)
          .Include(r => r.Property)
              .ThenInclude(p => p.CompanyProject)
                  .ThenInclude(cp => cp.DeveloperCompany)
          .Where(r => r.UserId == userId)
          .OrderByDescending(r => r.ViewedAt)
          .Take(6)
          .ToListAsync();

            // Get saved searches
            var savedSearches = await _context.SavedSearches
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.SavedAt)
                .ToListAsync();

            var vm = new ProfilePageViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                UnreadCount = unreadCount,
                TotalProperties = properties.Count,
                TotalWishlisted = wishlists.Count,

                Properties = properties.Select(p =>
                    new PropAi.ViewModels.Property.PropertyCardViewModel
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Price = p.Price,
                        Location = p.Location,
                        Area = p.Area,
                        Type = p.Type,
                        ImagePath = p.Images?.FirstOrDefault()?.ImagePath,
                        CompanyName = p.CompanyProject?
                                       .DeveloperCompany?.Name
                    }).ToList(),

                WishlistedProperties = wishlists.Select(w =>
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

                // ── New ──
                RecentlyViewed = recentlyViewed.Select(r =>
                    new PropAi.ViewModels.Property.PropertyCardViewModel
                    {
                        Id = r.Property.Id,
                        Title = r.Property.Title,
                        Price = r.Property.Price,
                        Location = r.Property.Location,
                        Area = r.Property.Area,
                        Type = r.Property.Type,
                        ImagePath = r.Property.Images?.FirstOrDefault()?.ImagePath,
                        CompanyName = r.Property.CompanyProject?.DeveloperCompany?.Name
                    }).ToList(),

                SavedSearches = savedSearches.Select(s =>
        new SavedSearchViewModel
        {
            Id = s.Id,
            Location = s.Location,
            PropertyType = s.PropertyType,
            MinPrice = s.MinPrice,
            MaxPrice = s.MaxPrice,
            SavedAt = s.SavedAt
        }).ToList()

            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /Profile/Edit
        // Edit profile form
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            var vm = new EditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Profile/Edit
        // Save profile changes
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Edit(EditProfileViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            user.FullName = vm.FullName;
            user.Email = vm.Email;
            user.UserName = vm.Email;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Profile/ChangePassword
        // Change user password
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> ChangePassword(
            string currentPassword,
            string newPassword)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(
                user, currentPassword, newPassword);

            if (result.Succeeded)
            {
                TempData["Success"] = "Password changed successfully!";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            TempData["Error"] = "Failed to change password.";
            return RedirectToAction("Index");
        }
    }
}