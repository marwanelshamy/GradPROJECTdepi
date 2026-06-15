using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface IAIRecommendationService
    {
        Task<List<AIRecommendation>> GetRecommendationsAsync(
            string userId,
            decimal minBudget,
            decimal maxBudget,
            string lifestyle,
            string purpose,
            List<string> preferredAreas);

        Task<List<AIRecommendation>> GetByUserIdAsync(string userId);
        Task SaveRecommendationsAsync(List<AIRecommendation> recommendations);
        Task ClearUserRecommendationsAsync(string userId);
    }
}