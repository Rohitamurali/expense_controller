namespace net_project.Models.ViewModels
{
    public class SpendingInsightDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#6c757d";
        public string CategoryIcon { get; set; } = "fa-tags";
        public decimal BudgetLimit { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal RemainingBudget { get; set; }
        public decimal PercentageUsed { get; set; }
        public string BudgetStatus { get; set; } = "Healthy";
    }
}
