using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.ViewModels.Community;

namespace PropAi.Controllers
{
    public class CommunityController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly ICommunityService _communityService;
        private readonly IPropertyService _propertyService;
        private readonly IMarketInsightsService _marketInsightsService;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public CommunityController(
            ICommunityService communityService,
            IPropertyService propertyService,
            IMarketInsightsService marketInsightsService)
        {
            _communityService = communityService;
            _propertyService = propertyService;
            _marketInsightsService = marketInsightsService;
        }

        // ─────────────────────────────────────────
        // GET /Community/Index
        // All communities — everyone can access
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index(
            string? name,
            string? lifestyle)
        {
            // Use GetAllAsync when no filters — more reliable
            var communities = (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(lifestyle))
                ? await _communityService.GetAllAsync()
                : await _communityService.SearchAsync(name, lifestyle);

            var vm = communities.Select(c => new CommunityCardViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ImagePath = c.ImagePath,
                Location = c.Location,
                Lifestyle = c.Lifestyle,
                TotalProperties = c.TotalProperties,
                AveragePricePerM2 = c.AveragePricePerM2
            }).ToList();

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /Community/Details/5
        // Single community — everyone can access
        // ─────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var community = await _communityService.GetByIdAsync(id);

            if (community == null) return NotFound();

            var properties = await _communityService
                .GetPropertiesByCommunityAsync(id);

            var avgPriceByType = properties
                .GroupBy(p => p.Type.ToString())
                .ToDictionary(
                    g => g.Key,
                    g => g.Average(p => p.Price));

            var vm = new CommunityDetailsViewModel
            {
                Id = community.Id,
                Name = community.Name,
                Description = community.Description,
                ImagePath = community.ImagePath,
                Location = community.Location,
                Lat = community.Lat,
                Lng = community.Lng,
                Lifestyle = community.Lifestyle,
                AveragePricePerM2 = community.AveragePricePerM2,
                TotalProperties = properties.Count,
                AvgPriceByType = avgPriceByType,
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
                    }).ToList()
            };

            return View(vm);
        }
    }
}