using System;
using System.Linq;
using net_project.Models;

namespace net_project.Data
{
    public static class DbInitializer
    {
        public static void Initialize(FinancialTrackerDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if there are any categories already
            if (context.Categories.Any())
            {
                return;   // DB has been seeded already
            }

            // 1. Seed Categories
            var categories = new Category[]
            {
                new Category { Name = "Food & Dining", Icon = "fa-utensils", Color = "#FF6384", BudgetLimit = 500.00m },
                new Category { Name = "Housing & Rent", Icon = "fa-home", Color = "#36A2EB", BudgetLimit = 1200.00m },
                new Category { Name = "Transportation", Icon = "fa-car", Color = "#FFCE56", BudgetLimit = 300.00m },
                new Category { Name = "Entertainment", Icon = "fa-gamepad", Color = "#9966FF", BudgetLimit = 200.00m },
                new Category { Name = "Utilities & Bills", Icon = "fa-bolt", Color = "#4BC0C0", BudgetLimit = 400.00m },
                new Category { Name = "Healthcare & Fitness", Icon = "fa-heartbeat", Color = "#FF9F40", BudgetLimit = 150.00m },
                new Category { Name = "Shopping & Clothing", Icon = "fa-shopping-bag", Color = "#E7E9ED", BudgetLimit = 250.00m }
            };

            foreach (var c in categories)
            {
                context.Categories.Add(c);
            }
            context.SaveChanges();

            // Fetch IDs assigned by database
            var foodId = categories.First(c => c.Name == "Food & Dining").CategoryId;
            var housingId = categories.First(c => c.Name == "Housing & Rent").CategoryId;
            var transId = categories.First(c => c.Name == "Transportation").CategoryId;
            var entertId = categories.First(c => c.Name == "Entertainment").CategoryId;
            var utilityId = categories.First(c => c.Name == "Utilities & Bills").CategoryId;
            var healthId = categories.First(c => c.Name == "Healthcare & Fitness").CategoryId;
            var shopId = categories.First(c => c.Name == "Shopping & Clothing").CategoryId;

            // 2. Seed Budgets for May and June 2026
            var budgets = new Budget[]
            {
                // May 2026 Budgets
                new Budget { CategoryId = foodId, MonthlyLimit = 500.00m, MonthYear = new DateTime(2026, 5, 1), Notes = "May food budget" },
                new Budget { CategoryId = housingId, MonthlyLimit = 1200.00m, MonthYear = new DateTime(2026, 5, 1), Notes = "May rent fixed" },
                new Budget { CategoryId = transId, MonthlyLimit = 250.00m, MonthYear = new DateTime(2026, 5, 1), Notes = "May commute budget" },
                new Budget { CategoryId = entertId, MonthlyLimit = 200.00m, MonthYear = new DateTime(2026, 5, 1), Notes = "May movies and gaming" },
                new Budget { CategoryId = utilityId, MonthlyLimit = 450.00m, MonthYear = new DateTime(2026, 5, 1), Notes = "May summer bills" },
                new Budget { CategoryId = shopId, MonthlyLimit = 300.00m, MonthYear = new DateTime(2026, 5, 1), Notes = "May clothing purchases" },

                // June 2026 Budgets (Current Month)
                new Budget { CategoryId = foodId, MonthlyLimit = 550.00m, MonthYear = new DateTime(2026, 6, 1), Notes = "June food" },
                new Budget { CategoryId = housingId, MonthlyLimit = 1200.00m, MonthYear = new DateTime(2026, 6, 1), Notes = "June rent fixed" },
                new Budget { CategoryId = transId, MonthlyLimit = 300.00m, MonthYear = new DateTime(2026, 6, 1), Notes = "June commute & fuel" },
                new Budget { CategoryId = entertId, MonthlyLimit = 150.00m, MonthYear = new DateTime(2026, 6, 1), Notes = "Reduced entertainment budget" },
                new Budget { CategoryId = utilityId, MonthlyLimit = 400.00m, MonthYear = new DateTime(2026, 6, 1), Notes = "June utilities" },
                new Budget { CategoryId = healthId, MonthlyLimit = 150.00m, MonthYear = new DateTime(2026, 6, 1), Notes = "Gym membership renewal" }
            };

            foreach (var b in budgets)
            {
                context.Budgets.Add(b);
            }
            context.SaveChanges();

            // 3. Seed Expenses for May and June 2026
            var expenses = new Expense[]
            {
                // May 2026 Expenses
                new Expense { Title = "Monthly Apartment Rent", Amount = 1200.00m, Date = new DateTime(2026, 5, 1, 10, 0, 0), CategoryId = housingId, Notes = "Paid rent direct bank transfer" },
                new Expense { Title = "Grocery Shopping - Whole Foods", Amount = 145.50m, Date = new DateTime(2026, 5, 3, 15, 30, 0), CategoryId = foodId, Notes = "Weekly groceries" },
                new Expense { Title = "Gas Station Fuel", Amount = 45.00m, Date = new DateTime(2026, 5, 4, 8, 20, 0), CategoryId = transId, Notes = "Filled up sedan tank" },
                new Expense { Title = "Netflix Subscription", Amount = 15.99m, Date = new DateTime(2026, 5, 5, 2, 0, 0), CategoryId = entertId, Notes = "Monthly standard plan auto-debit" },
                new Expense { Title = "Dinner at Italian Restaurant", Amount = 85.00m, Date = new DateTime(2026, 5, 9, 20, 30, 0), CategoryId = foodId, Notes = "Celebration dinner with family" },
                new Expense { Title = "Electricity Bill Payment", Amount = 120.45m, Date = new DateTime(2026, 5, 12, 11, 0, 0), CategoryId = utilityId, Notes = "Power utility company payment" },
                new Expense { Title = "Water Bill Payment", Amount = 45.60m, Date = new DateTime(2026, 5, 14, 14, 0, 0), CategoryId = utilityId, Notes = "Water utility" },
                new Expense { Title = "Uber Ride to Office", Amount = 22.50m, Date = new DateTime(2026, 5, 16, 8, 45, 0), CategoryId = transId, Notes = "Rainy day commute" },
                new Expense { Title = "Steam Game Purchase", Amount = 59.99m, Date = new DateTime(2026, 5, 18, 21, 0, 0), CategoryId = entertId, Notes = "Bought RPG game" },
                new Expense { Title = "Grocery Shopping - Trader Joes", Amount = 98.40m, Date = new DateTime(2026, 5, 20, 18, 0, 0), CategoryId = foodId, Notes = "Mid-month grocery run" },
                new Expense { Title = "Gas Station Fuel", Amount = 48.00m, Date = new DateTime(2026, 5, 22, 9, 15, 0), CategoryId = transId, Notes = "Refueled car" },
                new Expense { Title = "Internet Bill", Amount = 65.00m, Date = new DateTime(2026, 5, 24, 10, 0, 0), CategoryId = utilityId, Notes = "High-speed broadband auto-pay" },
                new Expense { Title = "Concert Ticket", Amount = 75.00m, Date = new DateTime(2026, 5, 26, 19, 0, 0), CategoryId = entertId, Notes = "Weekend live music" },
                new Expense { Title = "New Running Shoes", Amount = 120.00m, Date = new DateTime(2026, 5, 28, 16, 30, 0), CategoryId = shopId, Notes = "Nike Pegasus on discount" },

                // June 2026 Expenses
                new Expense { Title = "Monthly Apartment Rent", Amount = 1200.00m, Date = new DateTime(2026, 6, 1, 10, 0, 0), CategoryId = housingId, Notes = "Paid rent direct bank transfer" },
                new Expense { Title = "Grocery Shopping - Whole Foods", Amount = 165.20m, Date = new DateTime(2026, 6, 2, 17, 30, 0), CategoryId = foodId, Notes = "Weekly stock up" },
                new Expense { Title = "Gym Monthly Membership", Amount = 80.00m, Date = new DateTime(2026, 6, 3, 8, 0, 0), CategoryId = healthId, Notes = "Monthly membership fee" },
                new Expense { Title = "Gas Station Fuel", Amount = 50.00m, Date = new DateTime(2026, 6, 4, 7, 45, 0), CategoryId = transId, Notes = "Fuel fill up" },
                new Expense { Title = "Netflix Subscription", Amount = 15.99m, Date = new DateTime(2026, 6, 5, 2, 0, 0), CategoryId = entertId, Notes = "Auto-debit recurring" },
                new Expense { Title = "Electricity Bill Payment", Amount = 158.30m, Date = new DateTime(2026, 6, 10, 11, 30, 0), CategoryId = utilityId, Notes = "Higher summer aircon usage" },
                new Expense { Title = "Dinner Date at Sushi Bar", Amount = 110.00m, Date = new DateTime(2026, 6, 7, 21, 0, 0), CategoryId = foodId, Notes = "Weekend dinner" },
                new Expense { Title = "Uber Ride", Amount = 18.00m, Date = new DateTime(2026, 6, 8, 18, 30, 0), CategoryId = transId, Notes = "Commute to meet friends" },
                new Expense { Title = "Grocery Shopping - Local Market", Amount = 62.40m, Date = new DateTime(2026, 6, 11, 12, 0, 0), CategoryId = foodId, Notes = "Fresh veggies and dairy" },
                new Expense { Title = "Pharmacy Prescription Refill", Amount = 35.00m, Date = new DateTime(2026, 6, 9, 15, 0, 0), CategoryId = healthId, Notes = "Allergy medication" },
                new Expense { Title = "Water Bill Payment", Amount = 42.10m, Date = new DateTime(2026, 6, 12, 10, 0, 0), CategoryId = utilityId, Notes = "Monthly billing cycle" }
            };

            foreach (var e in expenses)
            {
                context.Expenses.Add(e);
            }
            context.SaveChanges();
        }
    }
}
