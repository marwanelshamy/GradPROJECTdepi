using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface ICompareService
    {
        Task<List<Property>> GetPropertiesForCompareAsync(List<int> propertyIds);
        Task<Property?> GetPropertyDetailsAsync(int propertyId);
    }
}