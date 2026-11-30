using ExpenseTrackerApi.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTrackerApi.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            if (dbContext.Categories.Any() == false)
            {
                var categories = new List<Category>
                {
                    new Category 
                    { 
                        Name = "Groceries" 
                    },
                    new Category 
                    { 
                        Name = "Transport" 
                    },
                    new Category 
                    { 
                        Name = "Media" 
                    },
                    new Category 
                    { 
                        Name = "Entertainment" 
                    }
                };

                dbContext.Categories.AddRange(categories);

                await dbContext.SaveChangesAsync();
            }

            if (dbContext.Users.Any() == false)
            {
                var passwordHasher = new PasswordHasher<User>();

                var user1 = new User
                {
                    Email = "user1@example.com"
                };

                user1.PasswordHash = passwordHasher.HashPassword(user1, "password");

                var user2 = new User
                {
                    Email = "user2@example.com"
                };

                user2.PasswordHash = passwordHasher.HashPassword(user2, "password");

                var user3 = new User
                {
                    Email = "user3@example.com"
                };

                user3.PasswordHash = passwordHasher.HashPassword(user3, "password");

                dbContext.Users.AddRange(user1, user2, user3);

                await dbContext.SaveChangesAsync();
            }

            if (dbContext.Expenses.Any() == false)
            {
                var expenses = new List<Expense>
                {
                    new Expense
                    {
                        Amount = 12.50m,
                        Description = "Coffee",
                        Date = DateTime.UtcNow.AddDays(-20),
                        CategoryId = 1,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 89.90m,
                        Description = "Supermarket",
                        Date = DateTime.UtcNow.AddDays(-19),
                        CategoryId = 1,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 25.00m,
                        Description = "Bus ticket",
                        Date = DateTime.UtcNow.AddDays(-18),
                        CategoryId = 2,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 49.99m,
                        Description = "Spotify",
                        Date = DateTime.UtcNow.AddDays(-17),
                        CategoryId = 3,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 35.00m,
                        Description = "Cinema",
                        Date = DateTime.UtcNow.AddDays(-16),
                        CategoryId = 4,
                        UserId = 1
                    },

                    new Expense
                    {
                        Amount = 15.99m,
                        Description = "Breakfast",
                        Date = DateTime.UtcNow.AddDays(-15),
                        CategoryId = 1,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 120.00m,
                        Description = "Fuel",
                        Date = DateTime.UtcNow.AddDays(-14),
                        CategoryId = 2,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 59.99m,
                        Description = "Internet",
                        Date = DateTime.UtcNow.AddDays(-13),
                        CategoryId = 3,
                        UserId = 1
                    },
                    new Expense
                    {
                        Amount = 22.00m,
                        Description = "Bowling",
                        Date = DateTime.UtcNow.AddDays(-12),
                        CategoryId = 4,
                        UserId = 2
                    },
                    new Expense
                    {
                        Amount = 62.50m,
                        Description = "Groceries",
                        Date = DateTime.UtcNow.AddDays(-11),
                        CategoryId = 1,
                        UserId = 2
                    },

                    new Expense
                    {
                        Amount = 9.99m,
                        Description = "Coffee",
                        Date = DateTime.UtcNow.AddDays(-10),
                        CategoryId = 1,
                        UserId = 2
                    },
                    new Expense
                    {
                        Amount = 30.00m,
                        Description = "Train ticket",
                        Date = DateTime.UtcNow.AddDays(-9),
                        CategoryId = 2,
                        UserId = 2
                    },
                    new Expense
                    {
                        Amount = 15.99m,
                        Description = "Cloud storage",
                        Date = DateTime.UtcNow.AddDays(-8),
                        CategoryId = 3,
                        UserId = 2
                    },
                    new Expense
                    {
                        Amount = 75.00m,
                        Description = "Concert",
                        Date = DateTime.UtcNow.AddDays(-7),
                        CategoryId = 4,
                        UserId = 2
                    },
                    new Expense
                    {
                        Amount = 105.20m,
                        Description = "Supermarket",
                        Date = DateTime.UtcNow.AddDays(-6),
                        CategoryId = 1,
                        UserId = 3
                    },

                    new Expense
                    {
                        Amount = 17.80m,
                        Description = "Lunch",
                        Date = DateTime.UtcNow.AddDays(-5),
                        CategoryId = 1,
                        UserId = 3
                    },
                    new Expense
                    {
                        Amount = 44.00m,
                        Description = "Taxi",
                        Date = DateTime.UtcNow.AddDays(-4),
                        CategoryId = 2,
                        UserId = 3
                    },
                    new Expense
                    {
                        Amount = 29.99m,
                        Description = "Netflix",
                        Date = DateTime.UtcNow.AddDays(-3),
                        CategoryId = 3,
                        UserId = 3
                    },
                    new Expense
                    {
                        Amount = 55.00m,
                        Description = "Restaurant",
                        Date = DateTime.UtcNow.AddDays(-2),
                        CategoryId = 4,
                        UserId = 3
                    },
                    new Expense
                    {
                        Amount = 78.40m,
                        Description = "Supermarket",
                        Date = DateTime.UtcNow.AddDays(-1),
                        CategoryId = 1,
                        UserId = 3
                    }
                };

                dbContext.Expenses.AddRange(expenses);

                await dbContext.SaveChangesAsync();
            }
        }
    }
}