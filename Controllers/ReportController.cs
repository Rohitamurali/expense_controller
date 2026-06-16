using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using net_project.Data;
using net_project.Services;

namespace net_project.Controllers
{
    public class ReportController : Controller
    {
        private readonly FinancialTrackerDbContext _context;
        private readonly IDatabaseService _databaseService;

        public ReportController(FinancialTrackerDbContext context, IDatabaseService databaseService)
        {
            _context = context;
            _databaseService = databaseService;
        }

        // GET: Report
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, int? categoryId)
        {
            // Default dates: current month start to current date
            DateTime start = startDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime end = endDate ?? DateTime.Now;

            // Load categories for drop-down filter
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            
            // Execute the stored procedure / CTE analytics report query
            var reportModel = await _databaseService.GetMonthlyReportAsync(start, end, categoryId);

            // Set categories select list in the model
            reportModel.CategoriesList = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name,
                Selected = c.CategoryId == categoryId
            }).ToList();

            return View(reportModel);
        }

        // GET: Report/ExportCsv
        // Exports the filtered dataset to a downloadable CSV file
        public async Task<IActionResult> ExportCsv(DateTime startDate, DateTime endDate, int? categoryId)
        {
            var reportModel = await _databaseService.GetMonthlyReportAsync(startDate, endDate, categoryId);

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("ExpenseID,Date,Title,Amount,Category,Notes");

            foreach (var item in reportModel.ExpensesList)
            {
                string title = item.Title.Contains(",") ? $"\"{item.Title.Replace("\"", "\"\"")}\"" : item.Title;
                string notes = string.IsNullOrEmpty(item.Notes) ? "" : 
                    (item.Notes.Contains(",") ? $"\"{item.Notes.Replace("\"", "\"\"")}\"" : item.Notes);
                string category = item.CategoryName;

                csvBuilder.AppendLine($"{item.ExpenseId},{item.Date:yyyy-MM-dd},{title},{item.Amount},{category},{notes}");
            }

            string fileName = $"FinancialReport_{startDate:yyyyMMdd}_to_{endDate:yyyyMMdd}.csv";
            byte[] fileBytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());

            return File(fileBytes, "text/csv", fileName);
        }
    }
}
