using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Enum;
using PropAi.Data.Service;
using PropAi.ViewModels.Broker;

namespace PropAi.Controllers
{
    [Authorize(Roles = "Broker")]
    public class BrokerController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IBrokerService _brokerService;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public BrokerController(IBrokerService brokerService)
        {
            _brokerService = brokerService;
        }

        // ─────────────────────────────────────────
        // GET /Broker/Index
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var allDeals = await _brokerService.GetAllDealsAsync();
            var allListings = await _brokerService.GetAllListingsAsync();

            var vm = new BrokerDashboardViewModel
            {
                TotalProperties = allListings.Count,
                TotalDeals = allDeals.Count,
                PendingDeals = allDeals.Count(d =>
                                    d.Status == DealStatus.Submitted),
                TotalBuyers = await _brokerService.GetTotalBuyersAsync(),
                TotalSellers = await _brokerService.GetTotalSellersAsync(),
                RecentDeals = await _brokerService.GetRecentDealsAsync(5)
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /Broker/Listings
        // ─────────────────────────────────────────
        public async Task<IActionResult> Listings(string? search)
        {
            var listings = await _brokerService.GetAllListingsAsync();

            if (!string.IsNullOrEmpty(search))
                listings = listings.Where(l =>
                    l.Title.Contains(search,
                        StringComparison.OrdinalIgnoreCase) ||
                    l.Location.Contains(search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var vm = new BrokerListingsViewModel
            {
                Properties = listings.Select(p =>
                    new PropAi.ViewModels.Property.PropertyCardViewModel
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Price = p.Price,
                        Location = p.Location,
                        Area = p.Area,
                        Type = p.Type,
                        ImagePath = p.Images?.FirstOrDefault()?.ImagePath,
                        CompanyName = p.CompanyProject?
                                       .DeveloperCompany?.Name
                    }).ToList(),
                TotalCount = listings.Count,
                SearchQuery = search
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /Broker/Reports
        // ─────────────────────────────────────────
        public async Task<IActionResult> Reports()
        {
            var allDeals = await _brokerService.GetAllDealsAsync();
            var dealsPerMonth = await _brokerService.GetDealsPerMonthAsync();

            var vm = new BrokerReportsViewModel
            {
                TotalDeals = allDeals.Count,
                ApprovedDeals = allDeals.Count(d =>
                                    d.Status == DealStatus.Approved),
                RejectedDeals = allDeals.Count(d =>
                                    d.Status == DealStatus.Rejected),
                CancelledDeals = allDeals.Count(d =>
                                    d.Status == DealStatus.Cancelled),
                TotalRevenue = allDeals
                                    .Where(d => d.Status == DealStatus.Approved)
                                    .Sum(d => d.Property?.Price ?? 0),
                Months = dealsPerMonth.Keys.ToList(),
                DealsPerMonth = dealsPerMonth.Values.ToList()
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Broker/UpdateDealStatus
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> UpdateDealStatus(
            int dealId, DealStatus status)
        {
            await _brokerService.UpdateDealStatusAsync(dealId, status);
            return RedirectToAction("Index");
        }
    }
}