using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace net_project.Models.ViewModels
{
    public class ReportViewModel
    {
        // Filters
        public DateTime StartDate { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        public DateTime EndDate { get; set; } = DateTime.Now;
        public int? SelectedCategoryId { get; set; }

        // Category Selection list
        public List<SelectListItem> CategoriesList { get; set; } = new List<SelectListItem>();

        // Query Output Data
        public List<ReportExpenseItem> ExpensesList { get; set; } = new List<ReportExpenseItem>();
        
        // Stored procedure summary metrics
        public decimal TotalSpent { get; set; }
        public decimal AverageTransaction { get; set; }
        public int TransactionCount { get; set; }
    }

    public class ReportExpenseItem
    {
        public int ExpenseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#6c757d";
        public string CategoryIcon { get; set; } = "fa-tags";
    }
}
