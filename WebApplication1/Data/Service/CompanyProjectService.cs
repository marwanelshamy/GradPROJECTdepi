using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class CompanyProjectService : ICompanyProjectService
    {
        private readonly AppDbContext _context;

        public CompanyProjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyProject>> GetAllByCompanyIdAsync(int companyId)
        {
            return await _context.CompanyProjects
                .Include(p => p.Properties)
                .Where(p => p.CompanyId == companyId)
                .ToListAsync();
        }

        public async Task<CompanyProject?> GetByIdAsync(int id)
        {
            return await _context.CompanyProjects
                .Include(p => p.Properties)
                    .ThenInclude(p => p.Images)
                .Include(p => p.DeveloperCompany)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(CompanyProject project)
        {
            await _context.CompanyProjects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CompanyProject project)
        {
            _context.CompanyProjects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _context.CompanyProjects.FindAsync(id);
            if (project == null) return;

            _context.CompanyProjects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}