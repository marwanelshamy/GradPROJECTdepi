using Microsoft.EntityFrameworkCore;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class AIRecommendationService : IAIRecommendationService
    {
        private readonly AppDbContext _context;

        public AIRecommendationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AIRecommendation>> GetRecommendationsAsync(
            string userId,
            decimal minBudget,
            decimal maxBudget,
            string lifestyle,
            string purpose,
            List<string> preferredAreas)
        {
            // Step 1 — Get all available properties
            var properties = await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Include(p => p.CompanyProject)
                    .ThenInclude(cp => cp.DeveloperCompany)
                .Where(p => p.IsAvailable)
                .ToListAsync();

            // Step 2 — Filter by budget
            properties = properties
                .Where(p => p.Price >= minBudget && p.Price <= maxBudget)
                .ToList();

            // Step 3 — Filter by preferred areas
            if (preferredAreas != null && preferredAreas.Any())
            {
                properties = properties
                    .Where(p => preferredAreas.Any(area =>
                        p.Location.Contains(area,
                            StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            // Step 4 — Calculate match percentage for each property
            var recommendations = new List<AIRecommendation>();

            foreach (var property in properties)
            {
                var matchPercentage = CalculateMatchPercentage(
                    property,
                    minBudget,
                    maxBudget,
                    lifestyle,
                    purpose,
                    preferredAreas);

                // Only include properties with match >= 60%
                if (matchPercentage >= 60)
                {
                    recommendations.Add(new AIRecommendation
                    {
                        UserId = userId,
                        PropertyId = property.Id,
                        Property = property,
                        MinBudget = minBudget,
                        MaxBudget = maxBudget,
                        Lifestyle = lifestyle,
                        Purpose = purpose,
                        PreferredAreas = string.Join(",", preferredAreas),
                        MatchPercentage = matchPercentage,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            // Step 5 — Sort by match percentage descending
            return recommendations
                .OrderByDescending(r => r.MatchPercentage)
                .Take(10)
                // Return top 10 matches only
                .ToList();
        }

        public async Task<List<AIRecommendation>> GetByUserIdAsync(string userId)
        {
            return await _context.AIRecommendations
                .Include(r => r.Property)
                    .ThenInclude(p => p.Images)
                .Include(r => r.Property)
                    .ThenInclude(p => p.CompanyProject)
                        .ThenInclude(cp => cp.DeveloperCompany)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.MatchPercentage)
                .ToListAsync();
        }

        public async Task SaveRecommendationsAsync(
            List<AIRecommendation> recommendations)
        {
            await _context.AIRecommendations.AddRangeAsync(recommendations);
            await _context.SaveChangesAsync();
        }

        public async Task ClearUserRecommendationsAsync(string userId)
        {
            var existing = await _context.AIRecommendations
                .Where(r => r.UserId == userId)
                .ToListAsync();

            _context.AIRecommendations.RemoveRange(existing);
            await _context.SaveChangesAsync();
        }

        // ─────────────────────────────────────────
        // Match Percentage Calculation
        // ─────────────────────────────────────────
        private int CalculateMatchPercentage(
            Property property,
            decimal minBudget,
            decimal maxBudget,
            string lifestyle,
            string purpose,
            List<string> preferredAreas)
        {
            int score = 0;
            int maxScore = 0;

            // ── Budget Score (40 points) ──
            maxScore += 40;
            if (property.Price >= minBudget && property.Price <= maxBudget)
            {
                // Perfect budget match
                score += 40;
            }
            else if (property.Price < minBudget * 1.1m &&
                     property.Price > maxBudget * 0.9m)
            {
                // Within 10% of budget range
                score += 20;
            }

            // ── Location Score (30 points) ──
            maxScore += 30;
            if (preferredAreas != null && preferredAreas.Any())
            {
                foreach (var area in preferredAreas)
                {
                    if (property.Location.Contains(area,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        score += 30;
                        break;
                        // Full score for location match
                    }
                }
            }
            else
            {
                score += 30;
                // No area preference → full location score
            }

            // ── Lifestyle Score (20 points) ──
            maxScore += 20;
            if (!string.IsNullOrEmpty(lifestyle))
            {
                var loc = property.Location.ToLower();
                var type = property.Type.ToString().ToLower();

                if (lifestyle == "Family" &&
                    (loc.Contains("new cairo") ||
                     loc.Contains("madinaty") ||
                     loc.Contains("rehab")))
                    score += 20;
                // Family → compounds in New Cairo area

                else if (lifestyle == "Luxury" &&
                    (type.Contains("villa") ||
                     type.Contains("penthouse") ||
                     loc.Contains("zamalek") ||
                     loc.Contains("sheikh zayed")))
                    score += 20;
                // Luxury → villas, penthouses, premium areas

                else if (lifestyle == "Beach" &&
                    loc.Contains("north coast"))
                    score += 20;
                // Beach → North Coast

                else if (lifestyle == "Investment" &&
                    (loc.Contains("new capital") ||
                     loc.Contains("6th of october")))
                    score += 20;
                // Investment → New Capital, 6th October

                else
                    score += 10;
                // Partial match for other lifestyles
            }
            else
            {
                score += 20;
                // No lifestyle preference → full score
            }

            // ── Purpose Score (10 points) ──
            maxScore += 10;
            if (!string.IsNullOrEmpty(purpose))
            {
                if (property.Purpose == purpose)
                    score += 10;
                // Exact purpose match
                else
                    score += 5;
                // Partial match
            }
            else
            {
                score += 10;
                // No purpose preference → full score
            }

            // ── Calculate final percentage ──
            return (int)Math.Round((double)score / maxScore * 100);
        }
    }
}