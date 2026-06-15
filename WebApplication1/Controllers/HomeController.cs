using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.ViewModels.Home;
using PropAi.ViewModels.Property;

namespace PropAi.Controllers
{
    public class HomeController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IPropertyService _propertyService;
        private readonly IMarketInsightsService _marketInsightsService;
        private readonly ICommunityService _communityService;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public HomeController(
            IPropertyService propertyService,
            IMarketInsightsService marketInsightsService,
            ICommunityService communityService)
        {
            _propertyService = propertyService;
            _marketInsightsService = marketInsightsService;
            _communityService = communityService;
        }

        // ─────────────────────────────────────────
        // GET /Home/Index
        // Main landing page — everyone can access
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            // Featured properties for hero section
            var featured = await _marketInsightsService
                .GetFeaturedPropertiesAsync();

            // Most viewed properties
            var mostViewed = await _marketInsightsService
                .GetMostViewedPropertiesAsync(6);

            // All communities
            var communities = await _communityService.GetAllAsync();

            // Hot areas
            var hotAreas = await _marketInsightsService.GetHotAreasAsync();

            // Average price by location for market insights
            var avgPriceByLocation = await _marketInsightsService
                .GetAveragePriceByLocationAsync();

            var vm = new HomeViewModel
            {
                FeaturedProperties = featured.Select(p =>
                    new PropertyCardViewModel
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

                MostViewedProperties = mostViewed.Select(p =>
                    new PropertyCardViewModel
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

                Communities = communities,
                HotAreas = hotAreas,
                AvgPriceByLocation = avgPriceByLocation
            };

            return View(vm);
        }
    }
}