using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface IWishlistService
    {
        Task<List<Wishlist>> GetByUserIdAsync(string userId);
        Task<bool> IsInWishlistAsync(string userId, int propertyId);
        Task AddAsync(string userId, int propertyId);
        Task RemoveAsync(string userId, int propertyId);
        Task<int> GetWishlistCountAsync(string userId);
    }
}