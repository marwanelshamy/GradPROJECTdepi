using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class CompareService : ICompareService
    {
        private readonly AppDbContext _context;

        public CompareService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetPropertiesForCompareAsync(
            List<int> propertyIds)
        {
            return await _context.Properties
                .Include(p => p.Images)
                // Load images for each property
                // Needed to show property photo in compare table

                .Include(p => p.Seller)
                // Load seller info

                .Include(p => p.PricePrediction)
                // Load AI predicted price

                .Include(p => p.CompanyProject)
                    .ThenInclude(cp => cp.DeveloperCompany)
                // Load company info

                .Where(p => propertyIds.Contains(p.Id))
                // FILTER: only properties in the compare list
                // Contains = SQL WHERE Id IN (1, 2, 3)

                .ToListAsync();
        }

        public async Task<Property?> GetPropertyDetailsAsync(int propertyId)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Include(p => p.PricePrediction)
                .Include(p => p.CompanyProject)
                    .ThenInclude(cp => cp.DeveloperCompany)
                .FirstOrDefaultAsync(p => p.Id == propertyId);
        }
    }
}