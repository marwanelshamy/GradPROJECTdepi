namespace PropAi.Data;

using Microsoft.AspNetCore.Identity;
using PropAi.Data.Enum;
using PropAi.Models;
using WebApplication1.Data;

public class PropAIDbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var context = serviceProvider.GetRequiredService<AppDbContext>();

        // Seed Roles
        string[] roles = { "Buyer", "Seller", "Broker", "DeveloperCompany" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed Developer Companies
        if (!context.DeveloperCompanies.Any())
        {
            var companies = new List<DeveloperCompany>
            {
                new DeveloperCompany
                {
                    Name = "Mountain View",
                    LogoPath = "/uploads/Mountain View/mountainview.png",
                    FoundedYear = 2005,
                    HQ = "New Cairo",
                    Website = "https://www.mountainview.com.eg"
                },
                new DeveloperCompany
                {
                    Name = "Reedy Group",
                    LogoPath = "/uploads/Reedy Group/reedy.png",
                    FoundedYear = 1994,
                    HQ = "Nasr City",
                    Website = "https://www.reedygroup.com"
                },
                new DeveloperCompany
                {
                    Name = "Sodic",
                    LogoPath = "/uploads/Sodic/sodic.png",
                    FoundedYear = 1996,
                    HQ = "Sheikh Zayed",
                    Website = "https://www.sodic.com"
                },
                new DeveloperCompany
                {
                    Name = "Talaat Moustafa Group",
                    LogoPath = "/uploads/TMG/tmg.png",
                    FoundedYear = 1970,
                    HQ = "Sheikh Zayed",
                    Website = "https://www.tmg.com.eg"
                },
                new DeveloperCompany
                {
                    Name = "Hassan Allam Properties",
                    LogoPath = "/uploads/Hassan Allam/hassanallam.png",
                    FoundedYear = 2007,
                    HQ = "New Capital",
                    Website = "https://www.hassanallamproperties.com"
                },
                new DeveloperCompany
                {
                    Name = "Palm Hills",
                    LogoPath = "/uploads/Palm Hills/palmhills.png",
                    FoundedYear = 2005,
                    HQ = "Sheikh Zayed",
                    Website = "https://www.palmhillsdevelopments.com"
                }
            };

            await context.DeveloperCompanies.AddRangeAsync(companies);
            await context.SaveChangesAsync();
        }

        // Seed Company Projects
        if (!context.CompanyProjects.Any())
        {
            var mountainView = context.DeveloperCompanies.First(c => c.Name == "Mountain View");
            var reedy = context.DeveloperCompanies.First(c => c.Name == "Reedy Group");
            var sodic = context.DeveloperCompanies.First(c => c.Name == "Sodic");
            var tmg = context.DeveloperCompanies.First(c => c.Name == "Talaat Moustafa Group");
            var hassanAllam = context.DeveloperCompanies.First(c => c.Name == "Hassan Allam Properties");
            var palmHills = context.DeveloperCompanies.First(c => c.Name == "Palm Hills");

            var projects = new List<CompanyProject>
            {
                new CompanyProject
                {
                    Name = "Mountain View Hyde Park",
                    Location = "New Cairo",
                    TotalUnits = 1200,
                    Status = CompanyProjectStatus.ReadyToMove,
                    CompanyId = mountainView.Id
                },
                new CompanyProject
                {
                    Name = "Mountain View North Coast",
                    Location = "North Coast",
                    TotalUnits = 800,
                    Status = CompanyProjectStatus.UnderConstruction,
                    CompanyId = mountainView.Id
                },
                new CompanyProject
                {
                    Name = "Lake View",
                    Location = "New Cairo",
                    TotalUnits = 600,
                    Status = CompanyProjectStatus.ReadyToMove,
                    CompanyId = reedy.Id
                },
                new CompanyProject
                {
                    Name = "Eastown",
                    Location = "New Cairo",
                    TotalUnits = 2000,
                    Status = CompanyProjectStatus.ReadyToMove,
                    CompanyId = sodic.Id
                },
                new CompanyProject
                {
                    Name = "Villette",
                    Location = "New Cairo",
                    TotalUnits = 1500,
                    Status = CompanyProjectStatus.UnderConstruction,
                    CompanyId = sodic.Id
                },
                new CompanyProject
                {
                    Name = "Madinaty",
                    Location = "New Cairo",
                    TotalUnits = 50000,
                    Status = CompanyProjectStatus.ReadyToMove,
                    CompanyId = tmg.Id
                },
                new CompanyProject
                {
                    Name = "Al Maqsad",
                    Location = "New Capital",
                    TotalUnits = 3000,
                    Status = CompanyProjectStatus.UnderConstruction,
                    CompanyId = hassanAllam.Id
                },
                new CompanyProject
                {
                    Name = "Palm Hills New Cairo",
                    Location = "New Cairo",
                    TotalUnits = 4000,
                    Status = CompanyProjectStatus.ReadyToMove,
                    CompanyId = palmHills.Id
                }
            };

            await context.CompanyProjects.AddRangeAsync(projects);
            await context.SaveChangesAsync();
        }

        // Seed Admin Users
        if (await userManager.FindByEmailAsync("admin@propai.com") == null)
        {
            var admin = new User
            {
                FullName = "Admin User",
                UserName = "admin@propai.com",
                Email = "admin@propai.com",
                Role = UserRole.Broker,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Broker");
        }

        if (await userManager.FindByEmailAsync("admin2@propai.com") == null)
        {
            var admin2 = new User
            {
                FullName = "Layla Samir",
                UserName = "admin2@propai.com",
                Email = "admin2@propai.com",
                Role = UserRole.Broker,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin2, "Admin@123");
            await userManager.AddToRoleAsync(admin2, "Broker");
        }

        if (await userManager.FindByEmailAsync("admin3@propai.com") == null)
        {
            var admin3 = new User
            {
                FullName = "Karim Waheed",
                UserName = "admin3@propai.com",
                Email = "admin3@propai.com",
                Role = UserRole.Broker,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin3, "Admin@123");
            await userManager.AddToRoleAsync(admin3, "Broker");
        }

        // Seed Buyers
        if (await userManager.FindByEmailAsync("buyer@propai.com") == null)
        {
            var buyer = new User
            {
                FullName = "Ahmed Mohamed",
                UserName = "buyer@propai.com",
                Email = "buyer@propai.com",
                Role = UserRole.Buyer,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(buyer, "Buyer@123");
            await userManager.AddToRoleAsync(buyer, "Buyer");
        }

        if (await userManager.FindByEmailAsync("buyer2@propai.com") == null)
        {
            var buyer2 = new User
            {
                FullName = "Mohamed Khaled",
                UserName = "buyer2@propai.com",
                Email = "buyer2@propai.com",
                Role = UserRole.Buyer,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(buyer2, "Buyer@123");
            await userManager.AddToRoleAsync(buyer2, "Buyer");
        }

        if (await userManager.FindByEmailAsync("buyer3@propai.com") == null)
        {
            var buyer3 = new User
            {
                FullName = "Nour Hassan",
                UserName = "buyer3@propai.com",
                Email = "buyer3@propai.com",
                Role = UserRole.Buyer,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(buyer3, "Buyer@123");
            await userManager.AddToRoleAsync(buyer3, "Buyer");
        }

        if (await userManager.FindByEmailAsync("buyer4@propai.com") == null)
        {
            var buyer4 = new User
            {
                FullName = "Youssef Ibrahim",
                UserName = "buyer4@propai.com",
                Email = "buyer4@propai.com",
                Role = UserRole.Buyer,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(buyer4, "Buyer@123");
            await userManager.AddToRoleAsync(buyer4, "Buyer");
        }

        if (await userManager.FindByEmailAsync("buyer5@propai.com") == null)
        {
            var buyer5 = new User
            {
                FullName = "Mariam Tarek",
                UserName = "buyer5@propai.com",
                Email = "buyer5@propai.com",
                Role = UserRole.Buyer,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(buyer5, "Buyer@123");
            await userManager.AddToRoleAsync(buyer5, "Buyer");
        }

        // Seed Sellers
        if (await userManager.FindByEmailAsync("seller@propai.com") == null)
        {
            var seller = new User
            {
                FullName = "Sara Ali",
                UserName = "seller@propai.com",
                Email = "seller@propai.com",
                Role = UserRole.Seller,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seller, "Seller@123");
            await userManager.AddToRoleAsync(seller, "Seller");
        }

        if (await userManager.FindByEmailAsync("seller2@propai.com") == null)
        {
            var seller2 = new User
            {
                FullName = "Khaled Mostafa",
                UserName = "seller2@propai.com",
                Email = "seller2@propai.com",
                Role = UserRole.Seller,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seller2, "Seller@123");
            await userManager.AddToRoleAsync(seller2, "Seller");
        }

        if (await userManager.FindByEmailAsync("seller3@propai.com") == null)
        {
            var seller3 = new User
            {
                FullName = "Hana Mahmoud",
                UserName = "seller3@propai.com",
                Email = "seller3@propai.com",
                Role = UserRole.Seller,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seller3, "Seller@123");
            await userManager.AddToRoleAsync(seller3, "Seller");
        }

        if (await userManager.FindByEmailAsync("seller4@propai.com") == null)
        {
            var seller4 = new User
            {
                FullName = "Omar Farouk",
                UserName = "seller4@propai.com",
                Email = "seller4@propai.com",
                Role = UserRole.Seller,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seller4, "Seller@123");
            await userManager.AddToRoleAsync(seller4, "Seller");
        }

        if (await userManager.FindByEmailAsync("seller5@propai.com") == null)
        {
            var seller5 = new User
            {
                FullName = "Dina Adel",
                UserName = "seller5@propai.com",
                Email = "seller5@propai.com",
                Role = UserRole.Seller,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(seller5, "Seller@123");
            await userManager.AddToRoleAsync(seller5, "Seller");
        }

        // Seed Brokers
        if (await userManager.FindByEmailAsync("broker2@propai.com") == null)
        {
            var broker2 = new User
            {
                FullName = "Tarek Salah",
                UserName = "broker2@propai.com",
                Email = "broker2@propai.com",
                Role = UserRole.Broker,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(broker2, "Broker@123");
            await userManager.AddToRoleAsync(broker2, "Broker");
        }

        if (await userManager.FindByEmailAsync("broker3@propai.com") == null)
        {
            var broker3 = new User
            {
                FullName = "Rania Fathy",
                UserName = "broker3@propai.com",
                Email = "broker3@propai.com",
                Role = UserRole.Broker,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(broker3, "Broker@123");
            await userManager.AddToRoleAsync(broker3, "Broker");
        }

        if (await userManager.FindByEmailAsync("broker4@propai.com") == null)
        {
            var broker4 = new User
            {
                FullName = "Sherif Nasser",
                UserName = "broker4@propai.com",
                Email = "broker4@propai.com",
                Role = UserRole.Broker,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(broker4, "Broker@123");
            await userManager.AddToRoleAsync(broker4, "Broker");
        }

        // Seed Developer Company Users
        if (await userManager.FindByEmailAsync("mountainview@propai.com") == null)
        {
            var dev1 = new User
            {
                FullName = "Mountain View Rep",
                UserName = "mountainview@propai.com",
                Email = "mountainview@propai.com",
                Role = UserRole.DeveloperCompany,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(dev1, "Dev@123");
            await userManager.AddToRoleAsync(dev1, "DeveloperCompany");
        }

        if (await userManager.FindByEmailAsync("sodic@propai.com") == null)
        {
            var dev2 = new User
            {
                FullName = "Sodic Rep",
                UserName = "sodic@propai.com",
                Email = "sodic@propai.com",
                Role = UserRole.DeveloperCompany,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(dev2, "Dev@123");
            await userManager.AddToRoleAsync(dev2, "DeveloperCompany");
        }

        if (await userManager.FindByEmailAsync("tmg@propai.com") == null)
        {
            var dev3 = new User
            {
                FullName = "TMG Rep",
                UserName = "tmg@propai.com",
                Email = "tmg@propai.com",
                Role = UserRole.DeveloperCompany,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(dev3, "Dev@123");
            await userManager.AddToRoleAsync(dev3, "DeveloperCompany");
        }

        if (await userManager.FindByEmailAsync("palmhills@propai.com") == null)
        {
            var dev4 = new User
            {
                FullName = "Palm Hills Rep",
                UserName = "palmhills@propai.com",
                Email = "palmhills@propai.com",
                Role = UserRole.DeveloperCompany,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(dev4, "Dev@123");
            await userManager.AddToRoleAsync(dev4, "DeveloperCompany");
        }

        if (await userManager.FindByEmailAsync("hassanallam@propai.com") == null)
        {
            var dev5 = new User
            {
                FullName = "Hassan Allam Rep",
                UserName = "hassanallam@propai.com",
                Email = "hassanallam@propai.com",
                Role = UserRole.DeveloperCompany,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(dev5, "Dev@123");
            await userManager.AddToRoleAsync(dev5, "DeveloperCompany");
        }

        if (await userManager.FindByEmailAsync("reedy@propai.com") == null)
        {
            var dev6 = new User
            {
                FullName = "Reedy Group Rep",
                UserName = "reedy@propai.com",
                Email = "reedy@propai.com",
                Role = UserRole.DeveloperCompany,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(dev6, "Dev@123");
            await userManager.AddToRoleAsync(dev6, "DeveloperCompany");
        }

        // Seed Properties
        if (!context.Properties.Any())
        {
            var seller1 = await userManager.FindByEmailAsync("seller@propai.com");
            var seller2 = await userManager.FindByEmailAsync("seller2@propai.com");
            var seller3 = await userManager.FindByEmailAsync("seller3@propai.com");
            var seller4 = await userManager.FindByEmailAsync("seller4@propai.com");
            var seller5 = await userManager.FindByEmailAsync("seller5@propai.com");

            var hydepark = context.CompanyProjects.First(p => p.Name == "Mountain View Hyde Park");
            var northcoast = context.CompanyProjects.First(p => p.Name == "Mountain View North Coast");
            var lakeview = context.CompanyProjects.First(p => p.Name == "Lake View");
            var eastown = context.CompanyProjects.First(p => p.Name == "Eastown");
            var villette = context.CompanyProjects.First(p => p.Name == "Villette");
            var madinaty = context.CompanyProjects.First(p => p.Name == "Madinaty");
            var almaqsad = context.CompanyProjects.First(p => p.Name == "Al Maqsad");
            var palmhillsnc = context.CompanyProjects.First(p => p.Name == "Palm Hills New Cairo");

            var properties = new List<Property>
            {
                new Property { Title = "Luxury Villa in Hyde Park", Description = "Spacious 4-bedroom villa with private garden and pool in Mountain View Hyde Park compound.", Price = 8500000, Location = "New Cairo", Lat = 30.0131, Lng = 31.4961, Area = 350, Type = PropertyType.Villa, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = hydepark.Id },
                new Property { Title = "Modern Apartment Hyde Park", Description = "3-bedroom apartment with panoramic view, fully finished in Hyde Park.", Price = 3200000, Location = "New Cairo", Lat = 30.0140, Lng = 31.4970, Area = 180, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller2.Id, CompanyProjectId = hydepark.Id },
                new Property { Title = "Penthouse Hyde Park", Description = "Stunning penthouse with rooftop terrace and Jacuzzi, 5 bedrooms.", Price = 12000000, Location = "New Cairo", Lat = 30.0150, Lng = 31.4980, Area = 420, Type = PropertyType.Penthouse, CreatedAt = DateTime.Now, SellerId = seller3.Id, CompanyProjectId = hydepark.Id },
                new Property { Title = "Chalet North Coast", Description = "2-bedroom beachfront chalet in Mountain View North Coast, direct sea view.", Price = 4500000, Location = "North Coast", Lat = 31.0381, Lng = 28.9684, Area = 120, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = northcoast.Id },
                new Property { Title = "Twin House North Coast", Description = "4-bedroom twin house steps from the beach, private garden.", Price = 7200000, Location = "North Coast", Lat = 31.0400, Lng = 28.9700, Area = 280, Type = PropertyType.Villa, CreatedAt = DateTime.Now, SellerId = seller4.Id, CompanyProjectId = northcoast.Id },
                new Property { Title = "Apartment in Lake View", Description = "3-bedroom apartment overlooking the lake, semi-finished, great investment.", Price = 2800000, Location = "New Cairo", Lat = 30.0200, Lng = 31.4600, Area = 160, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller2.Id, CompanyProjectId = lakeview.Id },
                new Property { Title = "Duplex Lake View", Description = "Spacious duplex with lake view, 4 bedrooms, 2 terraces.", Price = 5100000, Location = "New Cairo", Lat = 30.0210, Lng = 31.4610, Area = 240, Type = PropertyType.Duplex, CreatedAt = DateTime.Now, SellerId = seller5.Id, CompanyProjectId = lakeview.Id },
                new Property { Title = "Studio in Eastown", Description = "Cozy studio apartment in Eastown, perfect for young professionals.", Price = 1500000, Location = "New Cairo", Lat = 30.0050, Lng = 31.4400, Area = 65, Type = PropertyType.Studio, CreatedAt = DateTime.Now, SellerId = seller3.Id, CompanyProjectId = eastown.Id },
                new Property { Title = "2-Bedroom Apartment Eastown", Description = "Fully finished 2-bedroom apartment in the heart of Eastown.", Price = 2400000, Location = "New Cairo", Lat = 30.0060, Lng = 31.4410, Area = 130, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = eastown.Id },
                new Property { Title = "Townhouse Eastown", Description = "3-floor townhouse with private entrance and garden in Eastown.", Price = 6800000, Location = "New Cairo", Lat = 30.0070, Lng = 31.4420, Area = 300, Type = PropertyType.Townhouse, CreatedAt = DateTime.Now, SellerId = seller4.Id, CompanyProjectId = eastown.Id },
                new Property { Title = "Apartment in Villette", Description = "2-bedroom apartment in Villette, modern design, close to AUC.", Price = 2900000, Location = "New Cairo", Lat = 30.0300, Lng = 31.4800, Area = 145, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller2.Id, CompanyProjectId = villette.Id },
                new Property { Title = "Villa in Villette", Description = "Stand-alone 5-bedroom villa with private pool in Villette.", Price = 15000000, Location = "New Cairo", Lat = 30.0310, Lng = 31.4810, Area = 500, Type = PropertyType.Villa, CreatedAt = DateTime.Now, SellerId = seller5.Id, CompanyProjectId = villette.Id },
                new Property { Title = "Apartment in Madinaty", Description = "3-bedroom apartment in Madinaty B10, ready to move, fully finished.", Price = 3500000, Location = "New Cairo", Lat = 30.1200, Lng = 31.6400, Area = 175, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller3.Id, CompanyProjectId = madinaty.Id },
                new Property { Title = "Villa in Madinaty", Description = "4-bedroom standalone villa in Madinaty G zone, huge garden.", Price = 9500000, Location = "New Cairo", Lat = 30.1210, Lng = 31.6410, Area = 380, Type = PropertyType.Villa, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = madinaty.Id },
                new Property { Title = "Duplex Madinaty", Description = "4-bedroom duplex with roof, overlooking the central park.", Price = 6200000, Location = "New Cairo", Lat = 30.1220, Lng = 31.6420, Area = 260, Type = PropertyType.Duplex, CreatedAt = DateTime.Now, SellerId = seller4.Id, CompanyProjectId = madinaty.Id },
                new Property { Title = "Apartment in Al Maqsad", Description = "2-bedroom apartment in Al Maqsad New Capital, prime location.", Price = 3100000, Location = "New Capital", Lat = 30.0200, Lng = 31.7500, Area = 140, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller2.Id, CompanyProjectId = almaqsad.Id },
                new Property { Title = "Penthouse Al Maqsad", Description = "Luxury penthouse with rooftop garden in New Capital.", Price = 8900000, Location = "New Capital", Lat = 30.0210, Lng = 31.7510, Area = 350, Type = PropertyType.Penthouse, CreatedAt = DateTime.Now, SellerId = seller5.Id, CompanyProjectId = almaqsad.Id },
                new Property { Title = "Villa in Palm Hills", Description = "5-bedroom standalone villa with private pool in Palm Hills New Cairo.", Price = 18000000, Location = "New Cairo", Lat = 30.0450, Lng = 31.5200, Area = 600, Type = PropertyType.Villa, CreatedAt = DateTime.Now, SellerId = seller3.Id, CompanyProjectId = palmhillsnc.Id },
                new Property { Title = "Apartment Palm Hills", Description = "3-bedroom fully finished apartment in Palm Hills, golf view.", Price = 4200000, Location = "New Cairo", Lat = 30.0460, Lng = 31.5210, Area = 190, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = palmhillsnc.Id },
                new Property { Title = "Townhouse Palm Hills", Description = "4-bedroom townhouse with garden and garage in Palm Hills.", Price = 9800000, Location = "New Cairo", Lat = 30.0470, Lng = 31.5220, Area = 320, Type = PropertyType.Townhouse, CreatedAt = DateTime.Now, SellerId = seller4.Id, CompanyProjectId = palmhillsnc.Id },
                new Property { Title = "Apartment in Zamalek", Description = "Classic 3-bedroom apartment on the Nile corniche, Zamalek.", Price = 5500000, Location = "Zamalek, Cairo", Lat = 30.0626, Lng = 31.2197, Area = 200, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller2.Id, CompanyProjectId = null },
                new Property { Title = "Studio in Maadi", Description = "Cozy studio in Maadi Degla, quiet street, close to Metro.", Price = 1200000, Location = "Maadi, Cairo", Lat = 29.9602, Lng = 31.2569, Area = 60, Type = PropertyType.Studio, CreatedAt = DateTime.Now, SellerId = seller5.Id, CompanyProjectId = null },
                new Property { Title = "Villa in Sheikh Zayed", Description = "6-bedroom standalone villa in Beverly Hills Sheikh Zayed.", Price = 22000000, Location = "Sheikh Zayed", Lat = 30.0626, Lng = 30.9740, Area = 700, Type = PropertyType.Villa, CreatedAt = DateTime.Now, SellerId = seller3.Id, CompanyProjectId = null },
                new Property { Title = "Duplex in Heliopolis", Description = "4-bedroom duplex in Korba Heliopolis, fully renovated.", Price = 4800000, Location = "Heliopolis, Cairo", Lat = 30.0911, Lng = 31.3424, Area = 220, Type = PropertyType.Duplex, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = null },
                new Property { Title = "Apartment in 6th of October", Description = "3-bedroom apartment in Dreamland, 6th of October City.", Price = 1900000, Location = "6th of October", Lat = 29.9340, Lng = 30.9170, Area = 150, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller4.Id, CompanyProjectId = null },
                new Property { Title = "Land in New Capital", Description = "Commercial land plot in R7 district, New Administrative Capital.", Price = 35000000, Location = "New Capital", Lat = 30.0100, Lng = 31.7300, Area = 1000, Type = PropertyType.Land, CreatedAt = DateTime.Now, SellerId = seller5.Id, CompanyProjectId = null },
                new Property { Title = "Penthouse in New Cairo", Description = "Luxury penthouse in Fifth Settlement, 4 bedrooms, huge terrace.", Price = 11000000, Location = "New Cairo", Lat = 30.0050, Lng = 31.4700, Area = 400, Type = PropertyType.Penthouse, CreatedAt = DateTime.Now, SellerId = seller2.Id, CompanyProjectId = null },
                new Property { Title = "Apartment in Nasr City", Description = "2-bedroom apartment near City Stars mall, Nasr City.", Price = 1600000, Location = "Nasr City, Cairo", Lat = 30.0626, Lng = 31.3411, Area = 110, Type = PropertyType.Apartment, CreatedAt = DateTime.Now, SellerId = seller3.Id, CompanyProjectId = null },
                new Property { Title = "Townhouse in Al Rehab", Description = "3-bedroom townhouse in Al Rehab City Phase 2, ready to move.", Price = 5800000, Location = "Al Rehab, New Cairo", Lat = 30.0720, Lng = 31.5800, Area = 250, Type = PropertyType.Townhouse, CreatedAt = DateTime.Now, SellerId = seller1.Id, CompanyProjectId = null },
                new Property { Title = "Studio in New Capital", Description = "Smart studio in R3 district, New Capital, close to government district.", Price = 980000, Location = "New Capital", Lat = 30.0150, Lng = 31.7100, Area = 55, Type = PropertyType.Studio, CreatedAt = DateTime.Now, SellerId = seller4.Id, CompanyProjectId = null }
            };

            await context.Properties.AddRangeAsync(properties);
            await context.SaveChangesAsync();
        }

        // Seed Price Predictions
        if (!context.PricePredictions.Any())
        {
            var properties = context.Properties.ToList();
            var predictions = properties.Select(p => new PricePrediction
            {
                PropertyId = p.Id,
                PredictedPrice = p.Price * (decimal)(new Random().NextDouble() * 0.2 + 0.9),
                GeneratedAt = DateTime.Now
            }).ToList();

            await context.PricePredictions.AddRangeAsync(predictions);
            await context.SaveChangesAsync();
        }

        // Seed Property Images
        if (!context.PropertyImages.Any())
        {
            var properties = context.Properties.ToList();
            var images = new List<PropertyImage>();

            var luxuryVilla = properties.First(p => p.Title == "Luxury Villa in Hyde Park");
            images.Add(new PropertyImage { PropertyId = luxuryVilla.Id, ImagePath = "/uploads/Mountain View/LuxuryVilla_Hydepark.jpg" });

            var modernApt = properties.First(p => p.Title == "Modern Apartment Hyde Park");
            images.Add(new PropertyImage { PropertyId = modernApt.Id, ImagePath = "/uploads/Mountain View/ModernApartmentHydePark.webp" });

            var penthouseHyde = properties.First(p => p.Title == "Penthouse Hyde Park");
            images.Add(new PropertyImage { PropertyId = penthouseHyde.Id, ImagePath = "/uploads/Mountain View/PenthouseHydePark.webp" });

            var chalet = properties.First(p => p.Title == "Chalet North Coast");
            images.Add(new PropertyImage { PropertyId = chalet.Id, ImagePath = "/uploads/Mountain View/MountainView_ChaletNorthCoast.jpg" });

            var twinHouse = properties.First(p => p.Title == "Twin House North Coast");
            images.Add(new PropertyImage { PropertyId = twinHouse.Id, ImagePath = "/uploads/Mountain View/Twin_HouseNorthCoast.jpg" });

            var aptLakeView = properties.First(p => p.Title == "Apartment in Lake View");
            images.Add(new PropertyImage { PropertyId = aptLakeView.Id, ImagePath = "/uploads/Reedy Group/Apartment_LakeView.jpg" });

            var duplexLakeView = properties.First(p => p.Title == "Duplex Lake View");
            images.Add(new PropertyImage { PropertyId = duplexLakeView.Id, ImagePath = "/uploads/Reedy Group/Duplex_LakeView.webp" });

            var studioEastown = properties.First(p => p.Title == "Studio in Eastown");
            images.Add(new PropertyImage { PropertyId = studioEastown.Id, ImagePath = "/uploads/Sodic/Studio_Eastown.jpg" });

            var aptEastown = properties.First(p => p.Title == "2-Bedroom Apartment Eastown");
            images.Add(new PropertyImage { PropertyId = aptEastown.Id, ImagePath = "/uploads/Sodic/2-BedroomApartmentEastown.jpg" });

            var townhouseEastown = properties.First(p => p.Title == "Townhouse Eastown");
            images.Add(new PropertyImage { PropertyId = townhouseEastown.Id, ImagePath = "/uploads/Sodic/Townhouse_Eastown.jpg" });

            var aptVillette = properties.First(p => p.Title == "Apartment in Villette");
            images.Add(new PropertyImage { PropertyId = aptVillette.Id, ImagePath = "/uploads/Sodic/Apartment_Villette.webp" });

            var villaVillette = properties.First(p => p.Title == "Villa in Villette");
            images.Add(new PropertyImage { PropertyId = villaVillette.Id, ImagePath = "/uploads/Sodic/Villa_Villette.webp" });

            var aptMadinaty = properties.First(p => p.Title == "Apartment in Madinaty");
            images.Add(new PropertyImage { PropertyId = aptMadinaty.Id, ImagePath = "/uploads/TMG/Apartment_Madinaty.jpeg" });

            var villaMadinaty = properties.First(p => p.Title == "Villa in Madinaty");
            images.Add(new PropertyImage { PropertyId = villaMadinaty.Id, ImagePath = "/uploads/TMG/Villa_Madinaty.jpg" });

            var duplexMadinaty = properties.First(p => p.Title == "Duplex Madinaty");
            images.Add(new PropertyImage { PropertyId = duplexMadinaty.Id, ImagePath = "/uploads/TMG/Duplex_Madinaty.jpg" });

            var aptMaqsad = properties.First(p => p.Title == "Apartment in Al Maqsad");
            images.Add(new PropertyImage { PropertyId = aptMaqsad.Id, ImagePath = "/uploads/Hassan Allam/Apartment_Al Maqsad.jpg" });

            var penthouseMaqsad = properties.First(p => p.Title == "Penthouse Al Maqsad");
            images.Add(new PropertyImage { PropertyId = penthouseMaqsad.Id, ImagePath = "/uploads/Hassan Allam/Penthouse_Maqsad.webp" });

            var villaPalmHills = properties.First(p => p.Title == "Villa in Palm Hills");
            images.Add(new PropertyImage { PropertyId = villaPalmHills.Id, ImagePath = "/uploads/Palm Hills/Villa_PalmHills.png" });

            var aptPalmHills = properties.First(p => p.Title == "Apartment Palm Hills");
            images.Add(new PropertyImage { PropertyId = aptPalmHills.Id, ImagePath = "/uploads/Palm Hills/Apartment_PalmHills.webp" });

            var townhousePalmHills = properties.First(p => p.Title == "Townhouse Palm Hills");
            images.Add(new PropertyImage { PropertyId = townhousePalmHills.Id, ImagePath = "/uploads/Palm Hills/Townhouse_PalmHills.jpg" });

            var aptZamalek = properties.First(p => p.Title == "Apartment in Zamalek");
            images.Add(new PropertyImage { PropertyId = aptZamalek.Id, ImagePath = "/uploads/Independent_Properties/Apartment_Zamalek.jpeg" });

            var studioMaadi = properties.First(p => p.Title == "Studio in Maadi");
            images.Add(new PropertyImage { PropertyId = studioMaadi.Id, ImagePath = "/uploads/Independent_Properties/Studio_Maadi.jpg" });

            var villaSheikh = properties.First(p => p.Title == "Villa in Sheikh Zayed");
            images.Add(new PropertyImage { PropertyId = villaSheikh.Id, ImagePath = "/uploads/Independent_Properties/Villa_SheikhZayed.jpeg" });

            var duplexHeliopolis = properties.First(p => p.Title == "Duplex in Heliopolis");
            images.Add(new PropertyImage { PropertyId = duplexHeliopolis.Id, ImagePath = "/uploads/Independent_Properties/Duplex_Heliopolis.jpg" });

            var apt6Oct = properties.First(p => p.Title == "Apartment in 6th of October");
            images.Add(new PropertyImage { PropertyId = apt6Oct.Id, ImagePath = "/uploads/Independent_Properties/Apartment_6thOctober.jpeg" });

            var landNewCapital = properties.First(p => p.Title == "Land in New Capital");
            images.Add(new PropertyImage { PropertyId = landNewCapital.Id, ImagePath = "/uploads/Independent_Properties/Land_NewCapital.jpg" });

            var penthouseNewCairo = properties.First(p => p.Title == "Penthouse in New Cairo");
            images.Add(new PropertyImage { PropertyId = penthouseNewCairo.Id, ImagePath = "/uploads/Independent_Properties/Penthouse_NewCairo.jpg" });

            var aptNasrCity = properties.First(p => p.Title == "Apartment in Nasr City");
            images.Add(new PropertyImage { PropertyId = aptNasrCity.Id, ImagePath = "/uploads/Independent_Properties/Apartment_NasrCity.jpg" });

            var townhouseRehab = properties.First(p => p.Title == "Townhouse in Al Rehab");
            images.Add(new PropertyImage { PropertyId = townhouseRehab.Id, ImagePath = "/uploads/Independent_Properties/Townhouse_AlRehab.jpg" });

            var studioNewCapital = properties.First(p => p.Title == "Studio in New Capital");
            images.Add(new PropertyImage { PropertyId = studioNewCapital.Id, ImagePath = "/uploads/Independent_Properties/Studio_NewCapital.webp" });

            await context.PropertyImages.AddRangeAsync(images);
            await context.SaveChangesAsync();
        }

        // Seed Virtual Tours
        if (!context.VirtualTours.Any())
        {
            var properties = context.Properties.ToList();
            var tours = new List<VirtualTour>();

            foreach (var property in properties)
            {
                tours.Add(new VirtualTour
                {
                    PropertyId = property.Id,
                    FilePath = "/uploads/properties/tour.mp4",
                    ThumbnailPath = "/uploads/properties/tour_thumb.jpg"
                });
            }

            await context.VirtualTours.AddRangeAsync(tours);
            await context.SaveChangesAsync();
        }

        // Seed Deals
        if (!context.Deals.Any())
        {
            var buyer1 = await userManager.FindByEmailAsync("buyer@propai.com");
            var buyer2 = await userManager.FindByEmailAsync("buyer2@propai.com");
            var buyer3 = await userManager.FindByEmailAsync("buyer3@propai.com");
            var buyer4 = await userManager.FindByEmailAsync("buyer4@propai.com");
            var buyer5 = await userManager.FindByEmailAsync("buyer5@propai.com");
            var seller1 = await userManager.FindByEmailAsync("seller@propai.com");
            var seller2 = await userManager.FindByEmailAsync("seller2@propai.com");
            var seller3 = await userManager.FindByEmailAsync("seller3@propai.com");
            var seller4 = await userManager.FindByEmailAsync("seller4@propai.com");
            var seller5 = await userManager.FindByEmailAsync("seller5@propai.com");
            var properties = context.Properties.ToList();

            var deals = new List<Deal>
            {
                new Deal { PropertyId = properties[0].Id, BuyerId = buyer1.Id, SellerId = seller1.Id, Status = DealStatus.Approved, Date = DateTime.Now.AddDays(-30) },
                new Deal { PropertyId = properties[1].Id, BuyerId = buyer2.Id, SellerId = seller2.Id, Status = DealStatus.Submitted, Date = DateTime.Now.AddDays(-20) },
                new Deal { PropertyId = properties[2].Id, BuyerId = buyer3.Id, SellerId = seller3.Id, Status = DealStatus.Approved, Date = DateTime.Now.AddDays(-15) },
                new Deal { PropertyId = properties[3].Id, BuyerId = buyer4.Id, SellerId = seller4.Id, Status = DealStatus.Draft, Date = DateTime.Now.AddDays(-10) },
                new Deal { PropertyId = properties[4].Id, BuyerId = buyer5.Id, SellerId = seller5.Id, Status = DealStatus.Submitted, Date = DateTime.Now.AddDays(-8) },
                new Deal { PropertyId = properties[5].Id, BuyerId = buyer1.Id, SellerId = seller2.Id, Status = DealStatus.Approved, Date = DateTime.Now.AddDays(-25) },
                new Deal { PropertyId = properties[6].Id, BuyerId = buyer2.Id, SellerId = seller3.Id, Status = DealStatus.Rejected, Date = DateTime.Now.AddDays(-12) },
                new Deal { PropertyId = properties[7].Id, BuyerId = buyer3.Id, SellerId = seller4.Id, Status = DealStatus.Draft, Date = DateTime.Now.AddDays(-5) },
                new Deal { PropertyId = properties[8].Id, BuyerId = buyer4.Id, SellerId = seller5.Id, Status = DealStatus.Approved, Date = DateTime.Now.AddDays(-40) },
                new Deal { PropertyId = properties[9].Id, BuyerId = buyer5.Id, SellerId = seller1.Id, Status = DealStatus.Cancelled, Date = DateTime.Now.AddDays(-18) },
                new Deal { PropertyId = properties[10].Id, BuyerId = buyer1.Id, SellerId = seller3.Id, Status = DealStatus.Submitted, Date = DateTime.Now.AddDays(-7) },
                new Deal { PropertyId = properties[11].Id, BuyerId = buyer2.Id, SellerId = seller4.Id, Status = DealStatus.Approved, Date = DateTime.Now.AddDays(-50) },
                new Deal { PropertyId = properties[12].Id, BuyerId = buyer3.Id, SellerId = seller5.Id, Status = DealStatus.Draft, Date = DateTime.Now.AddDays(-3) },
                new Deal { PropertyId = properties[13].Id, BuyerId = buyer4.Id, SellerId = seller1.Id, Status = DealStatus.Approved, Date = DateTime.Now.AddDays(-60) },
                new Deal { PropertyId = properties[14].Id, BuyerId = buyer5.Id, SellerId = seller2.Id, Status = DealStatus.Submitted, Date = DateTime.Now.AddDays(-2) }
            };

            await context.Deals.AddRangeAsync(deals);
            await context.SaveChangesAsync();
        }

        // Seed Messages
        if (!context.Messages.Any())
        {
            var buyer1 = await userManager.FindByEmailAsync("buyer@propai.com");
            var buyer2 = await userManager.FindByEmailAsync("buyer2@propai.com");
            var buyer3 = await userManager.FindByEmailAsync("buyer3@propai.com");
            var buyer4 = await userManager.FindByEmailAsync("buyer4@propai.com");
            var buyer5 = await userManager.FindByEmailAsync("buyer5@propai.com");
            var seller1 = await userManager.FindByEmailAsync("seller@propai.com");
            var seller2 = await userManager.FindByEmailAsync("seller2@propai.com");
            var seller3 = await userManager.FindByEmailAsync("seller3@propai.com");
            var seller4 = await userManager.FindByEmailAsync("seller4@propai.com");
            var seller5 = await userManager.FindByEmailAsync("seller5@propai.com");

            var messages = new List<Message>
            {
                new Message { SenderId = buyer1.Id, ReceiverId = seller1.Id, Content = "Hello, is this property still available?", SentAt = DateTime.Now.AddHours(-10) },
                new Message { SenderId = seller1.Id, ReceiverId = buyer1.Id, Content = "Yes it is! Would you like to schedule a visit?", SentAt = DateTime.Now.AddHours(-9) },
                new Message { SenderId = buyer1.Id, ReceiverId = seller1.Id, Content = "That would be great, how about this weekend?", SentAt = DateTime.Now.AddHours(-8) },
                new Message { SenderId = seller1.Id, ReceiverId = buyer1.Id, Content = "Saturday at 11am works for me.", SentAt = DateTime.Now.AddHours(-7) },
                new Message { SenderId = buyer2.Id, ReceiverId = seller2.Id, Content = "What is the final price for the apartment?", SentAt = DateTime.Now.AddHours(-5) },
                new Message { SenderId = seller2.Id, ReceiverId = buyer2.Id, Content = "We can negotiate, please call me.", SentAt = DateTime.Now.AddHours(-4) },
                new Message { SenderId = buyer2.Id, ReceiverId = seller2.Id, Content = "Can you drop by 10%?", SentAt = DateTime.Now.AddHours(-3) },
                new Message { SenderId = seller2.Id, ReceiverId = buyer2.Id, Content = "I can do 5%, that is my best offer.", SentAt = DateTime.Now.AddHours(-2) },
                new Message { SenderId = buyer3.Id, ReceiverId = seller3.Id, Content = "Is the villa pet friendly?", SentAt = DateTime.Now.AddHours(-6) },
                new Message { SenderId = seller3.Id, ReceiverId = buyer3.Id, Content = "Yes, we have a large garden perfect for pets.", SentAt = DateTime.Now.AddHours(-5) },
                new Message { SenderId = buyer4.Id, ReceiverId = seller4.Id, Content = "Does the apartment come furnished?", SentAt = DateTime.Now.AddDays(-1) },
                new Message { SenderId = seller4.Id, ReceiverId = buyer4.Id, Content = "It is semi-furnished, kitchen and ACs included.", SentAt = DateTime.Now.AddDays(-1).AddHours(1) },
                new Message { SenderId = buyer4.Id, ReceiverId = seller4.Id, Content = "Can I visit tomorrow morning?", SentAt = DateTime.Now.AddDays(-1).AddHours(2) },
                new Message { SenderId = seller4.Id, ReceiverId = buyer4.Id, Content = "Sure, 10am is fine.", SentAt = DateTime.Now.AddDays(-1).AddHours(3) },
                new Message { SenderId = buyer5.Id, ReceiverId = seller5.Id, Content = "What floor is the penthouse on?", SentAt = DateTime.Now.AddHours(-2) },
                new Message { SenderId = seller5.Id, ReceiverId = buyer5.Id, Content = "It is on the 12th floor, top floor of the building.", SentAt = DateTime.Now.AddHours(-1) },
                new Message { SenderId = buyer5.Id, ReceiverId = seller5.Id, Content = "Amazing, I am very interested!", SentAt = DateTime.Now.AddMinutes(-30) },
                new Message { SenderId = buyer1.Id, ReceiverId = seller3.Id, Content = "Is there a parking spot included?", SentAt = DateTime.Now.AddHours(-3) },
                new Message { SenderId = seller3.Id, ReceiverId = buyer1.Id, Content = "Yes, two covered parking spots.", SentAt = DateTime.Now.AddHours(-2) },
                new Message { SenderId = buyer2.Id, ReceiverId = seller5.Id, Content = "How old is the building?", SentAt = DateTime.Now.AddHours(-4) },
                new Message { SenderId = seller5.Id, ReceiverId = buyer2.Id, Content = "It was built in 2021, brand new finishing.", SentAt = DateTime.Now.AddHours(-3) }
            };

            await context.Messages.AddRangeAsync(messages);
            await context.SaveChangesAsync();
        }

        // Seed Notifications
        if (!context.Notifications.Any())
        {
            var buyer1 = await userManager.FindByEmailAsync("buyer@propai.com");
            var buyer2 = await userManager.FindByEmailAsync("buyer2@propai.com");
            var buyer3 = await userManager.FindByEmailAsync("buyer3@propai.com");
            var buyer4 = await userManager.FindByEmailAsync("buyer4@propai.com");
            var buyer5 = await userManager.FindByEmailAsync("buyer5@propai.com");
            var seller1 = await userManager.FindByEmailAsync("seller@propai.com");
            var seller2 = await userManager.FindByEmailAsync("seller2@propai.com");
            var broker = await userManager.FindByEmailAsync("admin@propai.com");

            var notifications = new List<Notification>
            {
                new Notification { UserId = buyer1.Id, Message = "Your deal on Luxury Villa in Hyde Park has been approved.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-1) },
                new Notification { UserId = buyer1.Id, Message = "New property matching your search has been listed in New Cairo.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-1) },
                new Notification { UserId = buyer2.Id, Message = "Seller responded to your message about the apartment.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-2) },
                new Notification { UserId = buyer2.Id, Message = "Your deal on Duplex Lake View has been submitted successfully.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-2) },
                new Notification { UserId = buyer3.Id, Message = "Price dropped on Villa in Villette, check it out!", IsRead = false, CreatedAt = DateTime.Now.AddHours(-3) },
                new Notification { UserId = buyer3.Id, Message = "Your deal on Penthouse Hyde Park has been approved.", IsRead = false, CreatedAt = DateTime.Now.AddDays(-1) },
                new Notification { UserId = buyer4.Id, Message = "New compound project listed in New Capital.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-3) },
                new Notification { UserId = buyer4.Id, Message = "Seller accepted your visit request.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-5) },
                new Notification { UserId = buyer5.Id, Message = "Your deal has been cancelled, please contact the broker.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-4) },
                new Notification { UserId = buyer5.Id, Message = "New penthouse listed in New Cairo matching your preferences.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-2) },
                new Notification { UserId = seller1.Id, Message = "A buyer is interested in your Luxury Villa in Hyde Park.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-1) },
                new Notification { UserId = seller1.Id, Message = "Your property listing has been approved by the broker.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-4) },
                new Notification { UserId = seller2.Id, Message = "New message received from a potential buyer.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-2) },
                new Notification { UserId = seller2.Id, Message = "Your deal on Apartment in Lake View has been submitted.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-1) },
                new Notification { UserId = broker.Id, Message = "New property listing awaiting your approval.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-1) },
                new Notification { UserId = broker.Id, Message = "Deal between buyer and seller has been completed.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-2) },
                new Notification { UserId = broker.Id, Message = "New user registered as DeveloperCompany.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-3) }
            };

            await context.Notifications.AddRangeAsync(notifications);
            await context.SaveChangesAsync();
        }

        // Seed Company Reviews
        if (!context.CompanyReviews.Any())
        {
            var buyer1 = await userManager.FindByEmailAsync("buyer@propai.com");
            var buyer2 = await userManager.FindByEmailAsync("buyer2@propai.com");
            var buyer3 = await userManager.FindByEmailAsync("buyer3@propai.com");
            var buyer4 = await userManager.FindByEmailAsync("buyer4@propai.com");
            var buyer5 = await userManager.FindByEmailAsync("buyer5@propai.com");

            var mountainView = context.DeveloperCompanies.First(c => c.Name == "Mountain View");
            var reedy = context.DeveloperCompanies.First(c => c.Name == "Reedy Group");
            var sodic = context.DeveloperCompanies.First(c => c.Name == "Sodic");
            var tmg = context.DeveloperCompanies.First(c => c.Name == "Talaat Moustafa Group");
            var hassanAllam = context.DeveloperCompanies.First(c => c.Name == "Hassan Allam Properties");
            var palmHills = context.DeveloperCompanies.First(c => c.Name == "Palm Hills");

            var reviews = new List<CompanyReview>
            {
                new CompanyReview { CompanyId = mountainView.Id, UserId = buyer1.Id, Rating = 5, Comment = "Excellent finishing and great location, very happy with my villa.", Date = DateTime.Now.AddDays(-20) },
                new CompanyReview { CompanyId = mountainView.Id, UserId = buyer2.Id, Rating = 4, Comment = "Good quality but delivery was delayed by 3 months.", Date = DateTime.Now.AddDays(-15) },
                new CompanyReview { CompanyId = mountainView.Id, UserId = buyer3.Id, Rating = 5, Comment = "Amazing compound, great facilities and security.", Date = DateTime.Now.AddDays(-10) },
                new CompanyReview { CompanyId = reedy.Id, UserId = buyer4.Id, Rating = 4, Comment = "Lake View is a beautiful project, very peaceful area.", Date = DateTime.Now.AddDays(-25) },
                new CompanyReview { CompanyId = reedy.Id, UserId = buyer5.Id, Rating = 3, Comment = "Average finishing but good price for the location.", Date = DateTime.Now.AddDays(-18) },
                new CompanyReview { CompanyId = sodic.Id, UserId = buyer1.Id, Rating = 5, Comment = "Eastown is by far the best compound in New Cairo.", Date = DateTime.Now.AddDays(-30) },
                new CompanyReview { CompanyId = sodic.Id, UserId = buyer2.Id, Rating = 5, Comment = "Villette has an incredible lifestyle, love the greenery.", Date = DateTime.Now.AddDays(-12) },
                new CompanyReview { CompanyId = sodic.Id, UserId = buyer3.Id, Rating = 4, Comment = "High quality but prices are on the expensive side.", Date = DateTime.Now.AddDays(-8) },
                new CompanyReview { CompanyId = tmg.Id, UserId = buyer4.Id, Rating = 5, Comment = "Madinaty is a complete city on its own, everything you need is there.", Date = DateTime.Now.AddDays(-40) },
                new CompanyReview { CompanyId = tmg.Id, UserId = buyer5.Id, Rating = 4, Comment = "Al Rehab is well established and very family friendly.", Date = DateTime.Now.AddDays(-22) },
                new CompanyReview { CompanyId = tmg.Id, UserId = buyer1.Id, Rating = 3, Comment = "Good compound but traffic around Madinaty is a problem.", Date = DateTime.Now.AddDays(-5) },
                new CompanyReview { CompanyId = hassanAllam.Id, UserId = buyer2.Id, Rating = 5, Comment = "Al Maqsad in New Capital is absolutely stunning.", Date = DateTime.Now.AddDays(-14) },
                new CompanyReview { CompanyId = hassanAllam.Id, UserId = buyer3.Id, Rating = 4, Comment = "Great developer, very professional team and good after-sales service.", Date = DateTime.Now.AddDays(-9) },
                new CompanyReview { CompanyId = palmHills.Id, UserId = buyer4.Id, Rating = 5, Comment = "Palm Hills New Cairo is a luxury experience, worth every penny.", Date = DateTime.Now.AddDays(-35) },
                new CompanyReview { CompanyId = palmHills.Id, UserId = buyer5.Id, Rating = 4, Comment = "Beautiful golf view and great amenities inside the compound.", Date = DateTime.Now.AddDays(-17) },
                new CompanyReview { CompanyId = palmHills.Id, UserId = buyer1.Id, Rating = 5, Comment = "Top tier developer in Egypt, no complaints at all.", Date = DateTime.Now.AddDays(-6) }
            };

            await context.CompanyReviews.AddRangeAsync(reviews);
            await context.SaveChangesAsync();
        }

        // Seed Company Analytics
        if (!context.CompanyAnalytics.Any())
        {
            var mountainView = context.DeveloperCompanies.First(c => c.Name == "Mountain View");
            var reedy = context.DeveloperCompanies.First(c => c.Name == "Reedy Group");
            var sodic = context.DeveloperCompanies.First(c => c.Name == "Sodic");
            var tmg = context.DeveloperCompanies.First(c => c.Name == "Talaat Moustafa Group");
            var hassanAllam = context.DeveloperCompanies.First(c => c.Name == "Hassan Allam Properties");
            var palmHills = context.DeveloperCompanies.First(c => c.Name == "Palm Hills");

            var analytics = new List<CompanyAnalytics>
            {
                new CompanyAnalytics { CompanyId = mountainView.Id, Views = 1200, Leads = 85, DealsCount = 12, Month = new DateTime(2025, 1, 1) },
                new CompanyAnalytics { CompanyId = mountainView.Id, Views = 1450, Leads = 102, DealsCount = 15, Month = new DateTime(2025, 2, 1) },
                new CompanyAnalytics { CompanyId = mountainView.Id, Views = 1800, Leads = 130, DealsCount = 18, Month = new DateTime(2025, 3, 1) },
                new CompanyAnalytics { CompanyId = mountainView.Id, Views = 2100, Leads = 155, DealsCount = 22, Month = new DateTime(2025, 4, 1) },
                new CompanyAnalytics { CompanyId = mountainView.Id, Views = 1950, Leads = 140, DealsCount = 20, Month = new DateTime(2025, 5, 1) },
                new CompanyAnalytics { CompanyId = mountainView.Id, Views = 2300, Leads = 170, DealsCount = 25, Month = new DateTime(2025, 6, 1) },
                new CompanyAnalytics { CompanyId = reedy.Id, Views = 800, Leads = 55, DealsCount = 8, Month = new DateTime(2025, 1, 1) },
                new CompanyAnalytics { CompanyId = reedy.Id, Views = 950, Leads = 68, DealsCount = 10, Month = new DateTime(2025, 2, 1) },
                new CompanyAnalytics { CompanyId = reedy.Id, Views = 1100, Leads = 80, DealsCount = 11, Month = new DateTime(2025, 3, 1) },
                new CompanyAnalytics { CompanyId = reedy.Id, Views = 1250, Leads = 90, DealsCount = 13, Month = new DateTime(2025, 4, 1) },
                new CompanyAnalytics { CompanyId = reedy.Id, Views = 1400, Leads = 105, DealsCount = 14, Month = new DateTime(2025, 5, 1) },
                new CompanyAnalytics { CompanyId = reedy.Id, Views = 1600, Leads = 118, DealsCount = 16, Month = new DateTime(2025, 6, 1) },
                new CompanyAnalytics { CompanyId = sodic.Id, Views = 2000, Leads = 145, DealsCount = 20, Month = new DateTime(2025, 1, 1) },
                new CompanyAnalytics { CompanyId = sodic.Id, Views = 2200, Leads = 160, DealsCount = 23, Month = new DateTime(2025, 2, 1) },
                new CompanyAnalytics { CompanyId = sodic.Id, Views = 2500, Leads = 182, DealsCount = 27, Month = new DateTime(2025, 3, 1) },
                new CompanyAnalytics { CompanyId = sodic.Id, Views = 2800, Leads = 200, DealsCount = 30, Month = new DateTime(2025, 4, 1) },
                new CompanyAnalytics { CompanyId = sodic.Id, Views = 3100, Leads = 225, DealsCount = 34, Month = new DateTime(2025, 5, 1) },
                new CompanyAnalytics { CompanyId = sodic.Id, Views = 3400, Leads = 248, DealsCount = 38, Month = new DateTime(2025, 6, 1) },
                new CompanyAnalytics { CompanyId = tmg.Id, Views = 3500, Leads = 260, DealsCount = 40, Month = new DateTime(2025, 1, 1) },
                new CompanyAnalytics { CompanyId = tmg.Id, Views = 3800, Leads = 280, DealsCount = 44, Month = new DateTime(2025, 2, 1) },
                new CompanyAnalytics { CompanyId = tmg.Id, Views = 4200, Leads = 310, DealsCount = 48, Month = new DateTime(2025, 3, 1) },
                new CompanyAnalytics { CompanyId = tmg.Id, Views = 4600, Leads = 340, DealsCount = 52, Month = new DateTime(2025, 4, 1) },
                new CompanyAnalytics { CompanyId = tmg.Id, Views = 5000, Leads = 370, DealsCount = 57, Month = new DateTime(2025, 5, 1) },
                new CompanyAnalytics { CompanyId = tmg.Id, Views = 5400, Leads = 400, DealsCount = 62, Month = new DateTime(2025, 6, 1) },
                new CompanyAnalytics { CompanyId = hassanAllam.Id, Views = 900, Leads = 65, DealsCount = 9, Month = new DateTime(2025, 1, 1) },
                new CompanyAnalytics { CompanyId = hassanAllam.Id, Views = 1050, Leads = 75, DealsCount = 11, Month = new DateTime(2025, 2, 1) },
                new CompanyAnalytics { CompanyId = hassanAllam.Id, Views = 1200, Leads = 88, DealsCount = 13, Month = new DateTime(2025, 3, 1) },
                new CompanyAnalytics { CompanyId = hassanAllam.Id, Views = 1400, Leads = 102, DealsCount = 15, Month = new DateTime(2025, 4, 1) },
                new CompanyAnalytics { CompanyId = hassanAllam.Id, Views = 1600, Leads = 118, DealsCount = 17, Month = new DateTime(2025, 5, 1) },
                new CompanyAnalytics { CompanyId = hassanAllam.Id, Views = 1850, Leads = 135, DealsCount = 20, Month = new DateTime(2025, 6, 1) },
                new CompanyAnalytics { CompanyId = palmHills.Id, Views = 1800, Leads = 130, DealsCount = 18, Month = new DateTime(2025, 1, 1) },
                new CompanyAnalytics { CompanyId = palmHills.Id, Views = 2000, Leads = 148, DealsCount = 21, Month = new DateTime(2025, 2, 1) },
                new CompanyAnalytics { CompanyId = palmHills.Id, Views = 2300, Leads = 168, DealsCount = 24, Month = new DateTime(2025, 3, 1) },
                new CompanyAnalytics { CompanyId = palmHills.Id, Views = 2600, Leads = 190, DealsCount = 28, Month = new DateTime(2025, 4, 1) },
                new CompanyAnalytics { CompanyId = palmHills.Id, Views = 2900, Leads = 212, DealsCount = 32, Month = new DateTime(2025, 5, 1) },
                new CompanyAnalytics { CompanyId = palmHills.Id, Views = 3200, Leads = 235, DealsCount = 36, Month = new DateTime(2025, 6, 1) }
            };

            await context.CompanyAnalytics.AddRangeAsync(analytics);
            await context.SaveChangesAsync();
        }
        // Seed Communities
        if (!context.Communities.Any())
        {
            var communities = new List<Community>
    {
        new Community
        {
            Name              = "New Cairo",
            Description       = "New Cairo is one of Egypt's most prestigious residential areas, featuring luxury compounds, international schools, and modern infrastructure. Home to some of Egypt's finest gated communities.",
            ImagePath         = "/uploads/communities/newcairo.jpg",
            Location          = "New Cairo, Cairo",
            Lat               = 30.0131,
            Lng               = 31.4961,
            AveragePricePerM2 = 22000,
            TotalProperties   = 15,
            Lifestyle         = "Family"
        },
        new Community
        {
            Name              = "Sheikh Zayed",
            Description       = "Sheikh Zayed is a premium residential city on the western side of Cairo, known for its wide streets, upscale compounds, and proximity to smart village and business parks.",
            ImagePath         = "/uploads/communities/sheikhzayed.jpg",
            Location          = "Sheikh Zayed, Giza",
            Lat               = 30.0626,
            Lng               = 30.9740,
            AveragePricePerM2 = 19000,
            TotalProperties   = 8,
            Lifestyle         = "Luxury"
        },
        new Community
        {
            Name              = "North Coast",
            Description       = "Egypt's most popular summer destination, stretching along the Mediterranean Sea. Known for its white sand beaches, crystal clear water, and luxury beach resorts.",
            ImagePath         = "/uploads/communities/northcoast.jpg",
            Location          = "North Coast, Matrouh",
            Lat               = 31.0381,
            Lng               = 28.9684,
            AveragePricePerM2 = 20000,
            TotalProperties   = 5,
            Lifestyle         = "Beach"
        },
        new Community
        {
            Name              = "New Capital",
            Description       = "Egypt's brand new administrative capital, a massive modern city built from scratch featuring government districts, smart infrastructure, and modern residential compounds.",
            ImagePath         = "/uploads/communities/newcapital.jpg",
            Location          = "New Capital, Cairo",
            Lat               = 30.0200,
            Lng               = 31.7500,
            AveragePricePerM2 = 18000,
            TotalProperties   = 6,
            Lifestyle         = "Investment"
        },
        new Community
        {
            Name              = "Maadi",
            Description       = "One of Cairo's most established and prestigious neighborhoods, popular with expats and professionals. Known for its tree-lined streets, international restaurants, and calm atmosphere.",
            ImagePath         = "/uploads/communities/maadi.jpg",
            Location          = "Maadi, Cairo",
            Lat               = 29.9602,
            Lng               = 31.2569,
            AveragePricePerM2 = 25000,
            TotalProperties   = 3,
            Lifestyle         = "Family"
        },
        new Community
        {
            Name              = "Zamalek",
            Description       = "An island neighborhood in the heart of Cairo, surrounded by the Nile. Known for its art galleries, embassies, upscale cafes, and iconic Nile views.",
            ImagePath         = "/uploads/communities/zamalek.jpg",
            Location          = "Zamalek, Cairo",
            Lat               = 30.0626,
            Lng               = 31.2197,
            AveragePricePerM2 = 35000,
            TotalProperties   = 2,
            Lifestyle         = "Luxury"
        }
    };

            await context.Communities.AddRangeAsync(communities);
            await context.SaveChangesAsync();
        }

        // Link properties to communities
        if (context.Properties.Any() && context.Communities.Any())
        {
            var newCairo = context.Communities.First(c => c.Name == "New Cairo");
            var sheikhZayed = context.Communities.First(c => c.Name == "Sheikh Zayed");
            var northCoast = context.Communities.First(c => c.Name == "North Coast");
            var newCapital = context.Communities.First(c => c.Name == "New Capital");
            var maadi = context.Communities.First(c => c.Name == "Maadi");
            var zamalek = context.Communities.First(c => c.Name == "Zamalek");

            var properties = context.Properties.ToList();

            foreach (var property in properties)
            {
                if (property.Location.Contains("New Cairo") &&
                    property.CommunityId == null)
                    property.CommunityId = newCairo.Id;

                else if (property.Location.Contains("Sheikh Zayed") &&
                         property.CommunityId == null)
                    property.CommunityId = sheikhZayed.Id;

                else if (property.Location.Contains("North Coast") &&
                         property.CommunityId == null)
                    property.CommunityId = northCoast.Id;

                else if (property.Location.Contains("New Capital") &&
                         property.CommunityId == null)
                    property.CommunityId = newCapital.Id;

                else if (property.Location.Contains("Maadi") &&
                         property.CommunityId == null)
                    property.CommunityId = maadi.Id;

                else if (property.Location.Contains("Zamalek") &&
                         property.CommunityId == null)
                    property.CommunityId = zamalek.Id;
            }

            await context.SaveChangesAsync();
        }

        // Update properties with new fields
        if (context.Properties.Any(p => p.Bedrooms == 0))
        {
            var properties = context.Properties.ToList();

            foreach (var property in properties)
            {
                property.IsAvailable = true;
                property.Purpose = "Buy";

                switch (property.Type)
                {
                    case PropertyType.Villa:
                        property.Bedrooms = 4;
                        property.Bathrooms = 4;
                        property.IsFeatured = true;
                        break;
                    case PropertyType.Penthouse:
                        property.Bedrooms = 4;
                        property.Bathrooms = 3;
                        property.IsFeatured = true;
                        break;
                    case PropertyType.Duplex:
                        property.Bedrooms = 3;
                        property.Bathrooms = 3;
                        break;
                    case PropertyType.Townhouse:
                        property.Bedrooms = 3;
                        property.Bathrooms = 2;
                        break;
                    case PropertyType.Apartment:
                        property.Bedrooms = 2;
                        property.Bathrooms = 2;
                        break;
                    case PropertyType.Studio:
                        property.Bedrooms = 1;
                        property.Bathrooms = 1;
                        break;
                    case PropertyType.Land:
                        property.Bedrooms = 0;
                        property.Bathrooms = 0;
                        break;
                }
            }

            await context.SaveChangesAsync();
        }


    }
}