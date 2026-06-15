using Microsoft.EntityFrameworkCore;
using PropAi.Data;
using PropAi.Data.Enum;
using PropAi.Models;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class PricePredictionService : IPricePredictionService
    {
        private readonly AppDbContext _context;

        public PricePredictionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PricePrediction?> GetByPropertyIdAsync(int propertyId)
        {
            return await _context.PricePredictions
                .FirstOrDefaultAsync(p => p.PropertyId == propertyId);
        }

        public async Task GenerateAsync(int propertyId)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null) return;

            var predictedPrice = CalculatePrice(property);

            var existing = await _context.PricePredictions
                .FirstOrDefaultAsync(p => p.PropertyId == propertyId);

            if (existing != null)
            {
                existing.PredictedPrice = predictedPrice;
                existing.GeneratedAt = DateTime.Now;
            }
            else
            {
                await _context.PricePredictions.AddAsync(new PricePrediction
                {
                    PropertyId = propertyId,
                    PredictedPrice = predictedPrice,
                    GeneratedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
        }

        // ─────────────────────────────────────────
        // Core Prediction Logic
        // ─────────────────────────────────────────
        private decimal CalculatePrice(Property property)
        {
            // Step 1 — Base price per m² by location
            var pricePerM2 = GetPricePerM2ByLocation(property.Location);

            // Step 2 — Multiply by area
            var basePrice = pricePerM2 * property.Area;

            // Step 3 — Apply type multiplier
            var typeMultiplier = GetTypeMultiplier(property.Type);
            var adjustedPrice = basePrice * typeMultiplier;

            // Step 4 — Apply small random variance ±5%
            // Makes prediction feel more realistic
            var random = new Random();
            var variance = 1 + (random.NextDouble() * 0.1 - 0.05);
            var finalPrice = adjustedPrice * (decimal)variance;

            // Step 5 — Round to nearest 1000
            return Math.Round(finalPrice / 1000) * 1000;
        }

        // ─────────────────────────────────────────
        // Price Per M² By Location (EGP)
        // Based on real Egyptian market rates
        // ─────────────────────────────────────────
        private decimal GetPricePerM2ByLocation(string location)
        {
            var loc = location.ToLower();

            if (loc.Contains("zamalek"))
                return 35000;
            // Zamalek → premium Cairo district

            if (loc.Contains("new capital") || loc.Contains("العاصمة"))
                return 18000;
            // New Administrative Capital → government area

            if (loc.Contains("new cairo") || loc.Contains("القاهرة الجديدة"))
                return 22000;
            // New Cairo → most popular compound area

            if (loc.Contains("north coast") || loc.Contains("الساحل"))
                return 20000;
            // North Coast → seasonal beach properties

            if (loc.Contains("sheikh zayed") || loc.Contains("الشيخ زايد"))
                return 19000;
            // Sheikh Zayed → western Cairo premium

            if (loc.Contains("maadi") || loc.Contains("المعادي"))
                return 25000;
            // Maadi → expat area, high demand

            if (loc.Contains("heliopolis") || loc.Contains("مصر الجديدة"))
                return 20000;
            // Heliopolis → established east Cairo

            if (loc.Contains("nasr city") || loc.Contains("مدينة نصر"))
                return 14000;
            // Nasr City → central, affordable

            if (loc.Contains("6th of october") || loc.Contains("أكتوبر"))
                return 12000;
            // 6th of October → western suburbs

            if (loc.Contains("rehab") || loc.Contains("الرحاب"))
                return 18000;
            // Al Rehab → gated community

            if (loc.Contains("madinaty") || loc.Contains("مدينتي"))
                return 16000;
            // Madinaty → TMG compound

            // Default for unknown locations
            return 15000;
        }

        // ─────────────────────────────────────────
        // Type Multiplier
        // ─────────────────────────────────────────
        private decimal GetTypeMultiplier(PropertyType type)
        {
            return type switch
            {
                PropertyType.Villa => 1.5m,
                // Villas cost 50% more per m² than apartments

                PropertyType.Penthouse => 1.4m,
                // Penthouses are premium

                PropertyType.Duplex => 1.2m,
                // Duplexes slightly above average

                PropertyType.Townhouse => 1.3m,
                // Townhouses between apartment and villa

                PropertyType.Apartment => 1.0m,
                // Base multiplier

                PropertyType.Studio => 0.9m,
                // Studios slightly cheaper per m²

                PropertyType.Land => 0.6m,
                // Land much cheaper — no construction cost

                _ => 1.0m
            };
        }
    }
}