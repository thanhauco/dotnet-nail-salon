using NailSalonManager.Domain.Entities;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Infrastructure.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(NailSalonDbContext context)
    {
        // Seed Service Categories
        if (!context.ServiceCategories.Any())
        {
            var categories = new[]
            {
                new ServiceCategory { Id = Guid.NewGuid(), Name = "Manicure", Description = "Hand nail care services" },
                new ServiceCategory { Id = Guid.NewGuid(), Name = "Pedicure", Description = "Foot nail care services" },
                new ServiceCategory { Id = Guid.NewGuid(), Name = "Gel & Acrylic", Description = "Gel and acrylic nail services" },
                new ServiceCategory { Id = Guid.NewGuid(), Name = "Nail Art", Description = "Creative nail designs" }
            };
            
            await context.ServiceCategories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // Seed Services
            var manicureCategory = categories[0];
            var pedicureCategory = categories[1];
            var gelCategory = categories[2];
            var artCategory = categories[3];

            var services = new[]
            {
                new Service { Id = Guid.NewGuid(), Name = "Classic Manicure", Description = "Traditional manicure with polish", DurationMinutes = 30, Price = 25.00m, CategoryId = manicureCategory.Id },
                new Service { Id = Guid.NewGuid(), Name = "Spa Manicure", Description = "Luxury manicure with massage", DurationMinutes = 45, Price = 35.00m, CategoryId = manicureCategory.Id },
                new Service { Id = Guid.NewGuid(), Name = "Classic Pedicure", Description = "Traditional pedicure with polish", DurationMinutes = 45, Price = 35.00m, CategoryId = pedicureCategory.Id },
                new Service { Id = Guid.NewGuid(), Name = "Spa Pedicure", Description = "Luxury pedicure with massage", DurationMinutes = 60, Price = 50.00m, CategoryId = pedicureCategory.Id },
                new Service { Id = Guid.NewGuid(), Name = "Gel Manicure", Description = "Long-lasting gel polish", DurationMinutes = 45, Price = 40.00m, CategoryId = gelCategory.Id },
                new Service { Id = Guid.NewGuid(), Name = "Acrylic Full Set", Description = "Full set of acrylic nails", DurationMinutes = 90, Price = 65.00m, CategoryId = gelCategory.Id },
                new Service { Id = Guid.NewGuid(), Name = "Nail Art Design", Description = "Custom nail art per nail", DurationMinutes = 15, Price = 10.00m, CategoryId = artCategory.Id }
            };

            await context.Services.AddRangeAsync(services);
            await context.SaveChangesAsync();
        }

        // Seed Product Categories
        if (!context.ProductCategories.Any())
        {
            var productCategories = new[]
            {
                new ProductCategory { Id = Guid.NewGuid(), Name = "Nail Polish", Description = "Regular and gel nail polish" },
                new ProductCategory { Id = Guid.NewGuid(), Name = "Nail Care", Description = "Nail care products and tools" },
                new ProductCategory { Id = Guid.NewGuid(), Name = "Hand Care", Description = "Hand lotions and treatments" }
            };

            await context.ProductCategories.AddRangeAsync(productCategories);
            await context.SaveChangesAsync();

            // Seed Products
            var polishCategory = productCategories[0];
            var careCategory = productCategories[1];
            var handCategory = productCategories[2];

            var products = new[]
            {
                new Product { Id = Guid.NewGuid(), Name = "OPI Red Nail Polish", Description = "Classic red polish", Brand = "OPI", Price = 12.99m, StockQuantity = 50, CategoryId = polishCategory.Id },
                new Product { Id = Guid.NewGuid(), Name = "Essie Ballet Slippers", Description = "Soft pink polish", Brand = "Essie", Price = 9.99m, StockQuantity = 40, CategoryId = polishCategory.Id },
                new Product { Id = Guid.NewGuid(), Name = "Gel Polish Starter Kit", Description = "Complete gel polish kit", Brand = "Gelish", Price = 89.99m, StockQuantity = 15, CategoryId = polishCategory.Id },
                new Product { Id = Guid.NewGuid(), Name = "Nail File Set", Description = "Professional nail file set", Brand = "Sally Hansen", Price = 7.99m, StockQuantity = 100, CategoryId = careCategory.Id },
                new Product { Id = Guid.NewGuid(), Name = "Cuticle Oil", Description = "Nourishing cuticle oil", Brand = "CND", Price = 14.99m, StockQuantity = 60, CategoryId = careCategory.Id },
                new Product { Id = Guid.NewGuid(), Name = "Hand Cream Luxury", Description = "Moisturizing hand cream", Brand = "L'Occitane", Price = 24.99m, StockQuantity = 30, CategoryId = handCategory.Id }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        // Seed Technicians
        if (!context.Technicians.Any())
        {
            var technicians = new[]
            {
                new Technician { Id = Guid.NewGuid(), FirstName = "Sarah", LastName = "Johnson", Email = "sarah.j@nailsalon.com", Phone = "555-0101", Specialties = "Gel, Acrylic", HiredDate = new DateTime(2022, 1, 15), IsActive = true },
                new Technician { Id = Guid.NewGuid(), FirstName = "Maria", LastName = "Garcia", Email = "maria.g@nailsalon.com", Phone = "555-0102", Specialties = "Nail Art, Pedicure", HiredDate = new DateTime(2022, 3, 20), IsActive = true },
                new Technician { Id = Guid.NewGuid(), FirstName = "Lisa", LastName = "Chen", Email = "lisa.c@nailsalon.com", Phone = "555-0103", Specialties = "Manicure, Spa Services", HiredDate = new DateTime(2022, 6, 10), IsActive = true }
            };

            await context.Technicians.AddRangeAsync(technicians);
            await context.SaveChangesAsync();
        }

        // Seed Sample Customers
        if (!context.Customers.Any())
        {
            var customers = new[]
            {
                new Customer { Id = Guid.NewGuid(), FirstName = "Emily", LastName = "Smith", Email = "emily.smith@example.com", Phone = "555-1001", LoyaltyPoints = 150 },
                new Customer { Id = Guid.NewGuid(), FirstName = "Jessica", LastName = "Brown", Email = "jessica.brown@example.com", Phone = "555-1002", LoyaltyPoints = 200 },
                new Customer { Id = Guid.NewGuid(), FirstName = "Amanda", LastName = "Davis", Email = "amanda.davis@example.com", Phone = "555-1003", LoyaltyPoints = 75 }
            };

            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();
        }
    }
}
