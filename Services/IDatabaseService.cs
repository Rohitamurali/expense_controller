using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using net_project.Models.ViewModels;

namespace net_project.Services
{
    public interface IDatabaseService
    {
        Task<List<SpendingInsightDto>> GetSpendingInsightsAsync(DateTime monthYear);
        Task<ReportViewModel> GetMonthlyReportAsync(DateTime startDate, DateTime endDate, int? categoryId);
    }
}
