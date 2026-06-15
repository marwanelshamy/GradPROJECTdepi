using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.DeveloperCompany;
using WebApplication1.Data;

namespace PropAi.Controllers
{
    public class DeveloperCompanyController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly ICompanyProjectService _companyProjectService;
        private readonly ICompanyReviewService _companyReviewService;
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;

        public DeveloperCompanyController(
            ICompanyService companyService,
            ICompanyProjectService companyProjectService,
            ICompanyReviewService companyReviewService,
            UserManager<User> userManager,
            AppDbContext context)
        {
            _companyService = companyService;
            _companyProjectService = companyProjectService;
            _companyReviewService = companyReviewService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(string? name, string? hq)
        {
            var companies = await _companyService.SearchAsync(name, hq);

            // Compute counts/averages in one go from DB — no full collection load
            var companyIds = companies.Select(c => c.Id).ToList();

            var projectCounts = await _context.CompanyProjects
                .Where(p => companyIds.Contains(p.CompanyId))
                .GroupBy(p => p.CompanyId)
                .Select(g => new { CompanyId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompanyId, x => x.Count);

            var ratingAverages = await _context.CompanyReviews
                .Where(r => companyIds.Contains(r.CompanyId))
                .GroupBy(r => r.CompanyId)
                .Select(g => new { CompanyId = g.Key, Avg = g.Average(r => (double)r.Rating) })
                .ToDictionaryAsync(x => x.CompanyId, x => x.Avg);

            var vm = new CompanyDirectoryViewModel
            {
                Companies = companies.Select(c => new CompanyProfileViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    LogoPath = c.LogoPath,
                    FoundedYear = c.FoundedYear,
                    HQ = c.HQ,
                    Website = c.Website,
                    TotalProjects = projectCounts.GetValueOrDefault(c.Id, 0),
                    AverageRating = ratingAverages.GetValueOrDefault(c.Id, 0)
                }).ToList(),
                SearchQuery = name,
                FilterByHQ = hq
            };

            return View(vm);
        }

        public async Task<IActionResult> Profile(int id)
        {
            var company = await _companyService.GetByIdAsync(id);

            if (company == null) return NotFound();

            var vm = new CompanyProfileViewModel
            {
                Id = company.Id,
                Name = company.Name,
                LogoPath = company.LogoPath,
                FoundedYear = company.FoundedYear,
                HQ = company.HQ,
                Website = company.Website,
                TotalProjects = company.Projects.Count,
                AverageRating = company.Reviews.Any()
                                ? company.Reviews.Average(r => r.Rating)
                                : 0,
                Projects = company.Projects.Select(p => new CompanyProjectViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Location = p.Location,
                    TotalUnits = p.TotalUnits,
                    Status = p.Status,
                    CompanyId = p.CompanyId,
                    CompanyName = company.Name
                }).ToList(),
                Reviews = company.Reviews.Select(r => new CompanyReviewViewModel
                {
                    Id = r.Id,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    Date = r.Date,
                    ReviewerName = r.User.FullName,
                    CompanyId = r.CompanyId
                }).ToList()
            };

            return View(vm);
        }

        public async Task<IActionResult> Projects(int id)
        {
            var company = await _companyService.GetByIdAsync(id);

            if (company == null) return NotFound();

            var projects = await _companyProjectService.GetAllByCompanyIdAsync(id);

            var vm = projects.Select(p => new CompanyProjectViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Location = p.Location,
                TotalUnits = p.TotalUnits,
                Status = p.Status,
                CompanyId = p.CompanyId,
                CompanyName = company.Name
            }).ToList();

            return View(vm);
        }

        [Authorize(Roles = "DeveloperCompany")]
        public async Task<IActionResult> Analytics(int id)
        {
            var company = await _companyService.GetByIdAsync(id);

            if (company == null) return NotFound();

            var analytics = company.Analytics.OrderBy(a => a.Month).ToList();

            var vm = new CompanyAnalyticsViewModel
            {
                CompanyId = company.Id,
                CompanyName = company.Name,
                TotalViews = analytics.Sum(a => a.Views),
                TotalLeads = analytics.Sum(a => a.Leads),
                TotalDeals = analytics.Sum(a => a.DealsCount),
                Months = analytics.Select(a => a.Month.ToString("MMM yyyy")).ToList(),
                ViewsPerMonth = analytics.Select(a => a.Views).ToList(),
                LeadsPerMonth = analytics.Select(a => a.Leads).ToList(),
                DealsPerMonth = analytics.Select(a => a.DealsCount).ToList()
            };

            return View(vm);
        }

        [Authorize(Roles = "Buyer")]
        [HttpPost]
        public async Task<IActionResult> AddReview(int companyId, int rating, string comment)
        {
            var userId = _userManager.GetUserId(User);

            var review = new CompanyReview
            {
                CompanyId = companyId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                Date = DateTime.Now
            };

            await _companyReviewService.AddAsync(review);

            return RedirectToAction("Profile", new { id = companyId });
        }

        [Authorize(Roles = "Buyer")]
        [HttpPost]
        public async Task<IActionResult> DeleteReview(int reviewId, int companyId)
        {
            await _companyReviewService.DeleteAsync(reviewId);

            return RedirectToAction("Profile", new { id = companyId });
        }
    }
}