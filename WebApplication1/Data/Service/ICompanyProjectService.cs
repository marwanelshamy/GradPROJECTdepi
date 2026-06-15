using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface ICompanyProjectService
    {
        Task<List<CompanyProject>> GetAllByCompanyIdAsync(int companyId);
        Task<CompanyProject?> GetByIdAsync(int id);
        Task AddAsync(CompanyProject project);
        Task UpdateAsync(CompanyProject project);
        Task DeleteAsync(int id);
    }
}