using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface ICompanyService
    {
        Task<List<DeveloperCompany>> GetAllAsync();
        Task<DeveloperCompany?> GetByIdAsync(int id);
        Task<List<DeveloperCompany>> SearchAsync(string? name, string? hq);
        Task AddAsync(DeveloperCompany company);
        Task UpdateAsync(DeveloperCompany company);
        Task DeleteAsync(int id);
        Task<double> GetAverageRatingAsync(int companyId);
    }
}