using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class WishlistService : IWishlistService
    {
        private readonly AppDbContext _context;

        public WishlistService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Wishlist>> GetByUserIdAsync(string userId)
        {
            return await _context.Wishlists
                .Include(w => w.Property)
                    .ThenInclude(p => p.Images)
                .Include(w => w.Property)
                    .ThenInclude(p => p.Seller)
                .Include(w => w.Property)
                    .ThenInclude(p => p.CompanyProject)
                        .ThenInclude(cp => cp.DeveloperCompany)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.SavedAt)
                .ToListAsync();
        }

        public async Task<bool> IsInWishlistAsync(string userId, int propertyId)
        {
            return await _context.Wishlists
                .AnyAsync(w => w.UserId == userId &&
                               w.PropertyId == propertyId);
            // AnyAsync = returns true if at least one record matches
            // Used to check if property is already saved
        }

        public async Task AddAsync(string userId, int propertyId)
        {
            // Check if already in wishlist
            var exists = await IsInWishlistAsync(userId, propertyId);
            if (exists) return;
            // If already saved → do nothing

            var wishlist = new Wishlist
            {
                UserId = userId,
                PropertyId = propertyId,
                SavedAt = DateTime.Now
            };

            await _context.Wishlists.AddAsync(wishlist);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(string userId, int propertyId)
        {
            var wishlist = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId &&
                                          w.PropertyId == propertyId);

            if (wishlist == null) return;
            // Safety check — if not found do nothing

            _context.Wishlists.Remove(wishlist);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetWishlistCountAsync(string userId)
        {
            return await _context.Wishlists
                .Where(w => w.UserId == userId)
                .CountAsync();
        }
    }
}