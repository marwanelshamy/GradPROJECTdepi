using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface IMarketInsightsService
    {
        Task<Dictionary<string, decimal>> GetAveragePriceByLocationAsync();
        Task<Dictionary<string, int>> GetPropertiesCountByLocationAsync();
        Task<Dictionary<string, decimal>> GetAveragePriceByTypeAsync();
        Task<List<Property>> GetFeaturedPropertiesAsync();
        Task<List<Property>> GetMostViewedPropertiesAsync(int count);
        Task<Dictionary<string, int>> GetPropertiesAddedPerMonthAsync();
        Task<List<string>> GetHotAreasAsync();
    }
}