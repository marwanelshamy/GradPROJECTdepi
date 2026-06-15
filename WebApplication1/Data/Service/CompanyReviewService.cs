using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class CompanyReviewService : ICompanyReviewService
    {
        private readonly AppDbContext _context;

        public CompanyReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyReview>> GetByCompanyIdAsync(int companyId)
        {
            return await _context.CompanyReviews
                .Include(r => r.User)
                .Where(r => r.CompanyId == companyId)
                .OrderByDescending(r => r.Date)
                .ToListAsync();
        }

        public async Task AddAsync(CompanyReview review)
        {
            review.Date = DateTime.Now;
            await _context.CompanyReviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _context.CompanyReviews.FindAsync(id);
            if (review == null) return;

            _context.CompanyReviews.Remove(review);
            await _context.SaveChangesAsync();
        }
    }
}