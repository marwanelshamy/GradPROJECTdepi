using PropAi.Data.Enum;
using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface IBrokerService
    {
        Task<List<Property>> GetAllListingsAsync();
        Task<List<Deal>> GetAllDealsAsync();
        Task<List<Deal>> GetDealsByStatusAsync(DealStatus status);
        Task UpdateDealStatusAsync(int dealId, DealStatus status);
        Task<int> GetTotalBuyersAsync();
        Task<int> GetTotalSellersAsync();
        Task<List<Deal>> GetRecentDealsAsync(int count);
        Task<Dictionary<string, int>> GetDealsPerMonthAsync();
    }
}