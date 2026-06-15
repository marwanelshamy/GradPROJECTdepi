using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface IPricePredictionService
    {
        Task<PricePrediction?> GetByPropertyIdAsync(int propertyId);
        Task GenerateAsync(int propertyId);
    }
}