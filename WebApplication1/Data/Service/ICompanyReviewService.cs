using PropAi.Models;

namespace PropAi.Data.Service
{
    public interface ICompanyReviewService
    {
        Task<List<CompanyReview>> GetByCompanyIdAsync(int companyId);
        Task AddAsync(CompanyReview review);
        Task DeleteAsync(int id);
    }
}