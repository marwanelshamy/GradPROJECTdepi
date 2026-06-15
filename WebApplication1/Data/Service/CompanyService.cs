using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _context;

        public CompanyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DeveloperCompany>> GetAllAsync()
        {
            return await _context.DeveloperCompanies
                .Include(c => c.Projects)
                .Include(c => c.Reviews)
                .ToListAsync();
        }

        public async Task<DeveloperCompany?> GetByIdAsync(int id)
        {
            return await _context.DeveloperCompanies
                .Include(c => c.Projects)
                    .ThenInclude(p => p.Properties)
                .Include(c => c.Reviews)
                    .ThenInclude(r => r.User)
                .Include(c => c.Analytics)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<DeveloperCompany>> SearchAsync(string? name, string? hq)
        {
            var query = _context.DeveloperCompanies
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(c => c.Name.Contains(name));

            if (!string.IsNullOrEmpty(hq))
                query = query.Where(c => c.HQ.Contains(hq));

            return await query.ToListAsync();
        }

        public async Task AddAsync(DeveloperCompany company)
        {
            await _context.DeveloperCompanies.AddAsync(company);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DeveloperCompany company)
        {
            _context.DeveloperCompanies.Update(company);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var company = await _context.DeveloperCompanies.FindAsync(id);
            if (company == null) return;

            _context.DeveloperCompanies.Remove(company);
            await _context.SaveChangesAsync();
        }

        public async Task<double> GetAverageRatingAsync(int companyId)
        {
            var reviews = await _context.CompanyReviews
                .Where(r => r.CompanyId == companyId)
                .ToListAsync();

            if (!reviews.Any()) return 0;
            return reviews.Average(r => r.Rating);
        }
    }
}