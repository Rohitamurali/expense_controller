using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using net_project.Data;
using net_project.Models;
using net_project.Models.ViewModels;
using net_project.Services;

namespace net_project.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinancialTrackerDbContext _context;
        private readonly IDatabaseService _databaseService;

        public HomeController(FinancialTrackerDbContext context, IDatabaseService databaseService)
        {
            _context = context;
            _databaseService = databaseService;
        }

        public async Task<IActionResult> Index(int? year, int? month)
        {
            // Determine active year and month
            int targetYear = year ?? DateTime.Now.Year;
            int targetMonth = month ?? DateTime.Now.Month;

            // Fallback to seed data month (June 2026) if database has no records for the current system date.
            // This ensures a stunning experience on first launch.
            if (!year.HasValue && !month.HasValue && !_context.Expenses.Any(e => e.Date.Year == targetYear && e.Date.Month == targetMonth))
            {
                var latestExpense = _context.Expenses.OrderByDescending(e => e.Date).FirstOrDefault();
                if (latestExpense != null)
                {
                    targetYear = latestExpense.Date.Year;
                    targetMonth = latestExpense.Date.Month;
                }
            }

            var targetDate = new DateTime(targetYear, targetMonth, 1);

            // 1. Fetch KPI Statistics
            var monthlyExpenses = await _context.Expenses
                .Where(e => e.Date.Year == targetYear && e.Date.Month == targetMonth)
                .ToListAsync();

            decimal totalSpent = monthlyExpenses.Sum(e => e.Amount);

            // Get total budget limits set in the budgets table for this month
            decimal totalBudget = (await _context.Budgets
                .Where(b => b.MonthYear.Year == targetYear && b.MonthYear.Month == targetMonth)
                .Select(b => b.MonthlyLimit)
                .ToListAsync())
                .Sum();

            // If no budgets are defined in the Budgets table, fallback to sum of Categories' Default Budget Limits
            if (totalBudget == 0.00m)
            {
                totalBudget = (await _context.Categories
                    .Select(c => c.BudgetLimit)
                    .ToListAsync())
                    .Sum();
            }

            decimal remainingBudget = totalBudget - totalSpent;
            decimal usagePercentage = totalBudget > 0 ? (totalSpent / totalBudget) * 100 : 0;

            // 2. Fetch Recent Expenses (limit 5)
            var recentExpenses = await _context.Expenses
                .Include(e => e.Category)
                .OrderByDescending(e => e.Date)
                .Take(5)
                .ToListAsync();

            // 3. Category Breakdown (Doughnut Chart data)
            var categoryBreakdown = monthlyExpenses
                .GroupBy(e => e.CategoryId)
                .Select(g => {
                    var category = _context.Categories.Find(g.Key);
                    var categorySpent = g.Sum(e => e.Amount);
                    return new CategoryBreakdownItem
                    {
                        CategoryName = category?.Name ?? "Uncategorized",
                        Color = category?.Color ?? "#6c757d",
                        TotalSpent = categorySpent,
                        Percentage = totalSpent > 0 ? (categorySpent / totalSpent) * 100 : 0
                    };
                })
                .OrderByDescending(item => item.TotalSpent)
                .ToList();

            // 4. Monthly Trend (Line Chart data)
            var dailyTrends = monthlyExpenses
                .GroupBy(e => e.Date.Day)
                .Select(g => new MonthlyTrendItem
                {
                    DateLabel = $"{targetDate:MMM} {g.Key:D2}",
                    Amount = g.Sum(e => e.Amount)
                })
                .OrderBy(item => item.DateLabel)
                .ToList();

            // 5. Budget insights using SQL Server Stored Procedure or SQLite fallback CTE
            var budgetInsights = await _databaseService.GetSpendingInsightsAsync(targetDate);

            // 6. Assemble DashboardViewModel
            var viewModel = new DashboardViewModel
            {
                TotalSpent = totalSpent,
                TotalBudget = totalBudget,
                RemainingBudget = remainingBudget,
                BudgetUsagePercentage = usagePercentage,
                CurrentMonthName = targetDate.ToString("MMMM yyyy"),
                RecentExpenses = recentExpenses,
                CategoryBreakdown = categoryBreakdown,
                MonthlyTrends = dailyTrends,
                BudgetInsights = budgetInsights
            };

            // Setup ViewBag for Month/Year selection drop-down or toggle
            ViewBag.CurrentYear = targetYear;
            ViewBag.CurrentMonth = targetMonth;

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
