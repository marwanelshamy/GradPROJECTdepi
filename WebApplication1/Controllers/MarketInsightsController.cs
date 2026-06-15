using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.ViewModels.MarketInsights;

namespace PropAi.Controllers
{
    public class MarketInsightsController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IMarketInsightsService _marketInsightsService;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public MarketInsightsController(
            IMarketInsightsService marketInsightsService)
        {
            _marketInsightsService = marketInsightsService;
        }

        // ─────────────────────────────────────────
        // GET /MarketInsights/Index
        // Everyone can access
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            // Average price by location
            var avgPriceByLocation = await _marketInsightsService
                .GetAveragePriceByLocationAsync();

            // Properties count by location
            var countByLocation = await _marketInsightsService
                .GetPropertiesCountByLocationAsync();

            // Average price by type
            var avgPriceByType = await _marketInsightsService
                .GetAveragePriceByTypeAsync();

            // Properties added per month
            var propertiesPerMonth = await _marketInsightsService
                .GetPropertiesAddedPerMonthAsync();

            // Hot areas
            var hotAreas = await _marketInsightsService
                .GetHotAreasAsync();

            // Most viewed properties
            var mostViewed = await _marketInsightsService
                .GetMostViewedPropertiesAsync(6);

            var vm = new MarketInsightsViewModel
            {
                AvgPriceByLocation = avgPriceByLocation,
                CountByLocation = countByLocation,
                AvgPriceByType = avgPriceByType,
                PropertiesPerMonth = propertiesPerMonth,
                HotAreas = hotAreas,

                MostViewedProperties = mostViewed.Select(p =>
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

                // Summary stats
                TotalProperties = countByLocation.Values.Sum(),
                MostExpensiveArea = avgPriceByLocation.Any()
                    ? avgPriceByLocation
                        .OrderByDescending(x => x.Value)
                        .First().Key
                    : "N/A",
                MostAffordableArea = avgPriceByLocation.Any()
                    ? avgPriceByLocation
                        .OrderBy(x => x.Value)
                        .First().Key
                    : "N/A",
                HighestAvgPrice = avgPriceByLocation.Any()
                    ? avgPriceByLocation.Values.Max()
                    : 0,
                LowestAvgPrice = avgPriceByLocation.Any()
                    ? avgPriceByLocation.Values.Min()
                    : 0
            };

            return View(vm);
        }
    }
}