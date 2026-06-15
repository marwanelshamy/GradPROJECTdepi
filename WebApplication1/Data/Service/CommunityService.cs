using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class CommunityService : ICommunityService
    {
        private readonly AppDbContext _context;

        public CommunityService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Community>> GetAllAsync()
        {
            return await _context.Communities.ToListAsync();
        }

        public async Task<Community?> GetByIdAsync(int id)
        {
            return await _context.Communities
                .Include(c => c.Properties)
                    .ThenInclude(p => p.Images)
                .Include(c => c.Properties)
                    .ThenInclude(p => p.Seller)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Community>> SearchAsync(string? name, string? lifestyle)
        {
            var query = _context.Communities.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(c => c.Name.Contains(name));

            if (!string.IsNullOrEmpty(lifestyle))
                query = query.Where(c => c.Lifestyle.Contains(lifestyle));

            return await query.ToListAsync();
        }

        public async Task<List<Property>> GetPropertiesByCommunityAsync(int communityId)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Where(p => p.CommunityId == communityId)
                .ToListAsync();
        }

        public async Task AddAsync(Community community)
        {
            await _context.Communities.AddAsync(community);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Community community)
        {
            _context.Communities.Update(community);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var community = await _context.Communities.FindAsync(id);
            if (community == null) return;

            _context.Communities.Remove(community);
            await _context.SaveChangesAsync();
        }
    }
}