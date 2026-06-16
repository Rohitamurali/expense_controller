using System.Collections.Generic;
using net_project.Models;

namespace net_project.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalSpent { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal RemainingBudget { get; set; }
        public decimal BudgetUsagePercentage { get; set; }
        public string CurrentMonthName { get; set; } = string.Empty;

        public List<Expense> RecentExpenses { get; set; } = new List<Expense>();
        public List<CategoryBreakdownItem> CategoryBreakdown { get; set; } = new List<CategoryBreakdownItem>();
        public List<MonthlyTrendItem> MonthlyTrends { get; set; } = new List<MonthlyTrendItem>();
        public List<SpendingInsightDto> BudgetInsights { get; set; } = new List<SpendingInsightDto>();
    }

    public class CategoryBreakdownItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public string Color { get; set; } = "#6c757d";
        public decimal TotalSpent { get; set; }
        public decimal Percentage { get; set; }
    }

    public class MonthlyTrendItem
    {
        public string DateLabel { get; set; } = string.Empty; // e.g. "Jun 01", "Jun 02"
        public decimal Amount { get; set; }
    }
}
