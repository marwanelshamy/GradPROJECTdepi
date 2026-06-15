using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface ICommunityService
    {
        Task<List<Community>> GetAllAsync();
        Task<Community?> GetByIdAsync(int id);
        Task<List<Community>> SearchAsync(string? name, string? lifestyle);
        Task<List<Property>> GetPropertiesByCommunityAsync(int communityId);
        Task AddAsync(Community community);
        Task UpdateAsync(Community community);
        Task DeleteAsync(int id);
    }
}