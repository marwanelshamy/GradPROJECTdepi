using Microsoft.EntityFrameworkCore;
using PropAi.Data.Enum;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class BrokerService : IBrokerService
    {
        private readonly AppDbContext _context;

        public BrokerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetAllListingsAsync()
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .ToListAsync();
        }

        public async Task<List<Deal>> GetAllDealsAsync()
        {
            return await _context.Deals
                .Include(d => d.Property)
                .Include(d => d.Buyer)
                .Include(d => d.Seller)
                .ToListAsync();
        }

        public async Task<List<Deal>> GetDealsByStatusAsync(DealStatus status)
        {
            return await _context.Deals
                .Include(d => d.Property)
                .Include(d => d.Buyer)
                .Include(d => d.Seller)
                .Where(d => d.Status == status)
                .ToListAsync();
        }

        public async Task UpdateDealStatusAsync(int dealId, DealStatus status)
        {
            var deal = await _context.Deals.FindAsync(dealId);
            if (deal == null) return;

            deal.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetTotalBuyersAsync()
        {
            return await _context.Users
                .Where(u => u.Role == UserRole.Buyer)
                .CountAsync();
        }

        public async Task<int> GetTotalSellersAsync()
        {
            return await _context.Users
                .Where(u => u.Role == UserRole.Seller)
                .CountAsync();
        }

        public async Task<List<Deal>> GetRecentDealsAsync(int count)
        {
            return await _context.Deals
                .Include(d => d.Property)
                .Include(d => d.Buyer)
                .Include(d => d.Seller)
                .OrderByDescending(d => d.Date)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetDealsPerMonthAsync()
        {
            var deals = await _context.Deals.ToListAsync();

            return deals
                .GroupBy(d => d.Date.ToString("MMM yyyy"))
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}