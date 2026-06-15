using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.Property;

namespace PropAi.Controllers
{
    public class PropertyController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IPropertyService _propertyService;
        private readonly IPricePredictionService _priceService;
        private readonly UserManager<User> _userManager;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public PropertyController(
            IPropertyService propertyService,
            IPricePredictionService priceService,
            UserManager<User> userManager)
        {
            _propertyService = propertyService;
            _priceService = priceService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /Property/Index
        // Everyone can access — no [Authorize]
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index(
            string? location,
            PropAi.Data.Enum.PropertyType? type,
            decimal? minPrice,
            decimal? maxPrice)
        {
            var properties = await _propertyService.SearchAsync(
                location, type, minPrice, maxPrice);

            return View(properties);
        }

        // ─────────────────────────────────────────
        // GET /Property/Details/5
        // Everyone can access — no [Authorize]
        // ─────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyService.GetByIdAsync(id);

            if (property == null) return NotFound();

            return View(property);
        }

        // ─────────────────────────────────────────
        // GET /Property/MyListings
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> MyListings()
        {
            var sellerId = _userManager.GetUserId(User);

            var properties = await _propertyService.GetBySellerIdAsync(sellerId);

            return View(properties);
        }

        // ─────────────────────────────────────────
        // GET /Property/Create
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ─────────────────────────────────────────
        // POST /Property/Create
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        [HttpPost]
        public async Task<IActionResult> Create(PropertyCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var sellerId = _userManager.GetUserId(User);

            await _propertyService.AddAsync(vm, sellerId);

            return RedirectToAction("Index");
        }

        // ─────────────────────────────────────────
        // GET /Property/Edit/5
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var property = await _propertyService.GetByIdAsync(id);

            if (property == null) return NotFound();

            var vm = new PropertyEditViewModel
            {
                Id = property.Id,
                Title = property.Title,
                Description = property.Description,
                Price = property.Price,
                Location = property.Location,
                Lat = property.Lat,
                Lng = property.Lng,
                Area = property.Area,
                Type = property.Type,
                CompanyProjectId = property.CompanyProjectId,
                ExistingImages = property.Images
                                    .Select(i => i.ImagePath)
                                    .ToList()
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Property/Edit
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        [HttpPost]
        public async Task<IActionResult> Edit(PropertyEditViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            await _propertyService.UpdateAsync(vm);

            return RedirectToAction("Index");
        }

        // ─────────────────────────────────────────
        // GET /Property/Delete/5
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var property = await _propertyService.GetByIdAsync(id);

            if (property == null) return NotFound();

            return View(property);
        }

        // ─────────────────────────────────────────
        // POST /Property/Delete
        // Only Sellers can access
        // ─────────────────────────────────────────
        [Authorize(Roles = "Seller")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _propertyService.DeleteAsync(id);

            return RedirectToAction("Index");
        }
    }
}