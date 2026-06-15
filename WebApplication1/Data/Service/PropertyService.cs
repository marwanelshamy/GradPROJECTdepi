using Microsoft.EntityFrameworkCore;
using PropAi.Data.Enum;
using PropAi.Models;
using PropAi.ViewModels.Property;
using WebApplication1.Data;

namespace PropAi.Data.Service
{
    public class PropertyService : IPropertyService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PropertyService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<List<Property>> GetAllAsync()
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Include(p => p.CompanyProject)
                .ToListAsync();
        }

        public async Task<Property?> GetByIdAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.VirtualTours)
                .Include(p => p.Seller)
                .Include(p => p.CompanyProject)
                    .ThenInclude(cp => cp.DeveloperCompany)
                .Include(p => p.PricePrediction)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Property>> GetBySellerIdAsync(string sellerId)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Where(p => p.SellerId == sellerId)
                .ToListAsync();
        }

        public async Task<List<Property>> SearchAsync(string? location, PropertyType? type, decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .AsQueryable();

            if (!string.IsNullOrEmpty(location))
                query = query.Where(p => p.Location.Contains(location));

            if (type.HasValue)
                query = query.Where(p => p.Type == type);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);

            return await query.ToListAsync();
        }

        public async Task AddAsync(PropertyCreateViewModel vm, string sellerId)
        {
            var property = new Property
            {
                Title = vm.Title,
                Description = vm.Description,
                Price = vm.Price,
                Location = vm.Location,
                Lat = vm.Lat,
                Lng = vm.Lng,
                Area = vm.Area,
                Type = vm.Type,
                CompanyProjectId = vm.CompanyProjectId,
                SellerId = sellerId,
                CreatedAt = DateTime.Now
            };

            await _context.Properties.AddAsync(property);
            await _context.SaveChangesAsync();

            // Generate AI price prediction automatically
            var predictionService = new PricePredictionService(_context);
            await predictionService.GenerateAsync(property.Id);

            // Save images
            if (vm.Images != null && vm.Images.Any())
            {
                foreach (var image in vm.Images)
                {
                    var imagePath = await SaveFileAsync(image, "properties");
                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = property.Id,
                        ImagePath = imagePath
                    });
                }
            }

            // Save virtual tour
            if (vm.VirtualTour != null)
            {
                var tourPath = await SaveFileAsync(vm.VirtualTour, "properties");
                _context.VirtualTours.Add(new VirtualTour
                {
                    PropertyId = property.Id,
                    FilePath = tourPath,
                    ThumbnailPath = "/uploads/properties/tour_thumb.jpg"
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PropertyEditViewModel vm)
        {
            var property = await _context.Properties.FindAsync(vm.Id);
            if (property == null) return;

            property.Title = vm.Title;
            property.Description = vm.Description;
            property.Price = vm.Price;
            property.Location = vm.Location;
            property.Lat = vm.Lat;
            property.Lng = vm.Lng;
            property.Area = vm.Area;
            property.Type = vm.Type;
            property.CompanyProjectId = vm.CompanyProjectId;

            if (vm.NewImages != null && vm.NewImages.Any())
            {
                foreach (var image in vm.NewImages)
                {
                    var imagePath = await SaveFileAsync(image, "properties");
                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = property.Id,
                        ImagePath = imagePath
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return;

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
        }

        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return $"/uploads/{folder}/{fileName}";
        }
    }
}