using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class MarketInsightsService : IMarketInsightsService
    {
        private readonly AppDbContext _context;

        public MarketInsightsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string, decimal>> GetAveragePriceByLocationAsync()
        {
            var properties = await _context.Properties.ToListAsync();

            return properties
                .GroupBy(p => p.Location)
                // Group all properties by Location
                // Example: all "New Cairo" properties together

                .ToDictionary(
                    g => g.Key,
                    // Key = location name
                    g => g.Average(p => p.Price)
                    // Value = average price of properties in that location
                );
        }

        public async Task<Dictionary<string, int>> GetPropertiesCountByLocationAsync()
        {
            var properties = await _context.Properties.ToListAsync();

            return properties
                .GroupBy(p => p.Location)
                .ToDictionary(
                    g => g.Key,
                    g => g.Count()
                    // Value = how many properties in that location
                );
        }

        public async Task<Dictionary<string, decimal>> GetAveragePriceByTypeAsync()
        {
            var properties = await _context.Properties.ToListAsync();

            return properties
                .GroupBy(p => p.Type.ToString())
                // Group by property type
                // Example: all "Villa" properties together

                .ToDictionary(
                    g => g.Key,
                    g => g.Average(p => p.Price)
                    // Average price per type
                );
        }

        public async Task<List<Property>> GetFeaturedPropertiesAsync()
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Include(p => p.CompanyProject)
                    .ThenInclude(cp => cp.DeveloperCompany)
                .Where(p => p.IsFeatured && p.IsAvailable)
                // Only featured AND available properties
                .Take(6)
                // Show max 6 featured properties
                .ToListAsync();
        }

        public async Task<List<Property>> GetMostViewedPropertiesAsync(int count)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Where(p => p.IsAvailable)
                .OrderByDescending(p => p.ViewsCount)
                // Sort by most viewed first
                .Take(count)
                // Take only the requested count
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetPropertiesAddedPerMonthAsync()
        {
            var properties = await _context.Properties.ToListAsync();

            return properties
                .GroupBy(p => p.CreatedAt.ToString("MMM yyyy"))
                // Group by month
                // Example: "Jan 2025", "Feb 2025"...

                .OrderBy(g => g.Min(p => p.CreatedAt))
                // Sort by date ascending

                .ToDictionary(
                    g => g.Key,
                    g => g.Count()
                    // How many properties added that month
                );
        }

        public async Task<List<string>> GetHotAreasAsync()
        {
            var properties = await _context.Properties.ToListAsync();

            return properties
                .GroupBy(p => p.Location)
                // Group by location

                .OrderByDescending(g => g.Count())
                // Sort by most properties first
                // Most properties = hottest area

                .Take(5)
                // Top 5 hot areas

                .Select(g => g.Key)
                // Take only the location name

                .ToList();
        }
    }
}