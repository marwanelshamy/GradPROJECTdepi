using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PropAi.Data.Service;
using PropAi.Models;
using PropAi.ViewModels.AIRecommendation;

namespace PropAi.Controllers
{
    [Authorize]
    public class AIRecommendationController : Controller
    {
        // ─────────────────────────────────────────
        // Fields
        // ─────────────────────────────────────────
        private readonly IAIRecommendationService _aiService;
        private readonly UserManager<User> _userManager;

        // ─────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────
        public AIRecommendationController(
            IAIRecommendationService aiService,
            UserManager<User> userManager)
        {
            _aiService = aiService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // GET /AIRecommendation/Step1
        // Budget step
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Step1()
        {
            return View(new StepOneViewModel());
        }

        // ─────────────────────────────────────────
        // POST /AIRecommendation/Step1
        // Save budget → go to step 2
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Step1(StepOneViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // Save to session
            HttpContext.Session.SetString("MinBudget",
                vm.MinBudget.ToString());
            HttpContext.Session.SetString("MaxBudget",
                vm.MaxBudget.ToString());

            return RedirectToAction("Step2");
        }

        // ─────────────────────────────────────────
        // GET /AIRecommendation/Step2
        // Lifestyle step
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Step2()
        {
            return View(new StepTwoViewModel());
        }

        // ─────────────────────────────────────────
        // POST /AIRecommendation/Step2
        // Save lifestyle → go to step 3
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Step2(StepTwoViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            HttpContext.Session.SetString("Lifestyle", vm.Lifestyle);

            return RedirectToAction("Step3");
        }

        // ─────────────────────────────────────────
        // GET /AIRecommendation/Step3
        // Purpose step
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Step3()
        {
            return View(new StepThreeViewModel());
        }

        // ─────────────────────────────────────────
        // POST /AIRecommendation/Step3
        // Save purpose → go to step 4
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Step3(StepThreeViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            HttpContext.Session.SetString("Purpose", vm.Purpose);

            return RedirectToAction("Step4");
        }

        // ─────────────────────────────────────────
        // GET /AIRecommendation/Step4
        // Preferred areas step
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Step4()
        {
            return View(new StepFourViewModel());
        }

        // ─────────────────────────────────────────
        // POST /AIRecommendation/Step4
        // Save areas → go to results
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult Step4(StepFourViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            HttpContext.Session.SetString("PreferredAreas",
                string.Join(",", vm.PreferredAreas));

            return RedirectToAction("Results");
        }

        // ─────────────────────────────────────────
        // GET /AIRecommendation/Results
        // Show matched properties
        // ─────────────────────────────────────────
        public async Task<IActionResult> Results()
        {
            // Get all data from session
            var minBudget = decimal.Parse(
                HttpContext.Session.GetString("MinBudget") ?? "0");

            var maxBudget = decimal.Parse(
                HttpContext.Session.GetString("MaxBudget") ?? "99999999");

            var lifestyle = HttpContext.Session.GetString("Lifestyle") ?? "";

            var purpose = HttpContext.Session.GetString("Purpose") ?? "";

            var areasString = HttpContext.Session
                .GetString("PreferredAreas") ?? "";

            var preferredAreas = areasString
                .Split(',')
                .Where(a => !string.IsNullOrEmpty(a))
                .ToList();

            var userId = _userManager.GetUserId(User);

            // Get recommendations from service
            var recommendations = await _aiService
                .GetRecommendationsAsync(
                    userId,
                    minBudget,
                    maxBudget,
                    lifestyle,
                    purpose,
                    preferredAreas);

            // Save recommendations to database
            await _aiService.ClearUserRecommendationsAsync(userId);
            await _aiService.SaveRecommendationsAsync(recommendations);

            // Map to ViewModel
            var vm = new RecommendationResultViewModel
            {
                Recommendations = recommendations.Select(r =>
                    new RecommendationItemViewModel
                    {
                        PropertyId = r.PropertyId,
                        Title = r.Property.Title,
                        Price = r.Property.Price,
                        Location = r.Property.Location,
                        Area = r.Property.Area,
                        Type = r.Property.Type,
                        ImagePath = r.Property.Images?
                                           .FirstOrDefault()?.ImagePath,
                        CompanyName = r.Property.CompanyProject?
                                           .DeveloperCompany?.Name,
                        MatchPercentage = r.MatchPercentage
                    }).ToList(),

                MinBudget = minBudget,
                MaxBudget = maxBudget,
                Lifestyle = lifestyle,
                Purpose = purpose,
                PreferredAreas = preferredAreas
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET /AIRecommendation/Reset
        // Clear session and start over
        // ─────────────────────────────────────────
        public IActionResult Reset()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Step1");
        }
    }
}