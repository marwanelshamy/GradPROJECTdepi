using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.ViewModels.Compare;

namespace PropAi.Controllers
{
    public class CompareController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly ICompareService _compareService;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public CompareController(ICompareService compareService)
        {
            _compareService = compareService;
        }

        // ─────────────────────────────────────────
        // GET /Compare/Index
        // Compare up to 3 properties side by side
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index(
            int? id1, int? id2, int? id3)
        {
            // Build list of property ids from query string
            // /Compare/Index?id1=1&id2=2&id3=3
            var ids = new List<int>();

            if (id1.HasValue) ids.Add(id1.Value);
            if (id2.HasValue) ids.Add(id2.Value);
            if (id3.HasValue) ids.Add(id3.Value);

            if (!ids.Any())
            {
                // No properties selected → show empty compare page
                return View(new CompareViewModel
                {
                    Properties = new List<PropAi.Models.Property>()
                });
            }

            var properties = await _compareService
                .GetPropertiesForCompareAsync(ids);

            var vm = new CompareViewModel
            {
                Properties = properties
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // POST /Compare/Add
        // Add a property to the compare list
        // Stores in session/cookie
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Add(int propertyId, string? returnUrl)
        {
            // Get existing compare list from cookie
            var compareList = GetCompareListFromCookie();

            if (!compareList.Contains(propertyId))
            {
                if (compareList.Count >= 3)
                {
                    TempData["Error"] =
                        "You can only compare up to 3 properties.";
                }
                else
                {
                    compareList.Add(propertyId);
                    TempData["Success"] = "Property added to compare.";
                }
            }

            // Save updated list back to cookie
            SaveCompareListToCookie(compareList);

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Property");
        }

        // ─────────────────────────────────────────
        // POST /Compare/Remove
        // Remove a property from compare list
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Remove(int propertyId)
        {
            var compareList = GetCompareListFromCookie();

            compareList.Remove(propertyId);

            SaveCompareListToCookie(compareList);

            TempData["Success"] = "Property removed from compare.";

            // Redirect to compare page with remaining ids
            var id1 = compareList.Count > 0 ? compareList[0] : (int?)null;
            var id2 = compareList.Count > 1 ? compareList[1] : (int?)null;
            var id3 = compareList.Count > 2 ? compareList[2] : (int?)null;

            return RedirectToAction("Index",
                new { id1, id2, id3 });
        }

        // ─────────────────────────────────────────
        // POST /Compare/Clear
        // Clear all properties from compare list
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Clear()
        {
            Response.Cookies.Delete("CompareList");
            TempData["Success"] = "Compare list cleared.";
            return RedirectToAction("Index");
        }

        // ─────────────────────────────────────────
        // GET /Compare/GoToCompare
        // Redirect to compare page with cookie ids
        // ─────────────────────────────────────────
        public IActionResult GoToCompare()
        {
            var compareList = GetCompareListFromCookie();

            var id1 = compareList.Count > 0 ? compareList[0] : (int?)null;
            var id2 = compareList.Count > 1 ? compareList[1] : (int?)null;
            var id3 = compareList.Count > 2 ? compareList[2] : (int?)null;

            return RedirectToAction("Index", new { id1, id2, id3 });
        }

        // ─────────────────────────────────────────
        // Helper — Get compare list from cookie
        // ─────────────────────────────────────────
        private List<int> GetCompareListFromCookie()
        {
            var cookie = Request.Cookies["CompareList"];
            if (string.IsNullOrEmpty(cookie))
                return new List<int>();

            return cookie.Split(',')
                .Where(x => int.TryParse(x, out _))
                .Select(int.Parse)
                .ToList();
        }

        // ─────────────────────────────────────────
        // Helper — Save compare list to cookie
        // ─────────────────────────────────────────
        private void SaveCompareListToCookie(List<int> ids)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(1),
                // Cookie expires after 1 day
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            };

            Response.Cookies.Append(
                "CompareList",
                string.Join(",", ids),
                cookieOptions);
        }
    }
}