using PropAi.Data.Enum;
using PropAi.Models;
using PropAi.ViewModels.Property;

namespace PropAi.Data.Service
{
    public interface IPropertyService
    {
        Task<List<Property>> GetAllAsync();
        Task<Property?> GetByIdAsync(int id);
        Task<List<Property>> GetBySellerIdAsync(string sellerId);
        Task<List<Property>> SearchAsync(string? location, PropertyType? type, decimal? minPrice, decimal? maxPrice);
        Task AddAsync(PropertyCreateViewModel vm, string sellerId);
        Task UpdateAsync(PropertyEditViewModel vm);
        Task DeleteAsync(int id);
    }
}