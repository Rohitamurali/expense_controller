using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using net_project.Data;
using net_project.Models.ViewModels;

namespace net_project.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly FinancialTrackerDbContext _context;

        public DatabaseService(FinancialTrackerDbContext context)
        {
            _context = context;
        }

        public async Task<List<SpendingInsightDto>> GetSpendingInsightsAsync(DateTime monthYear)
        {
            var insights = new List<SpendingInsightDto>();
            var connection = _context.Database.GetDbConnection();
            var provider = _context.Database.ProviderName;
            bool wasOpen = connection.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    if (provider != null && provider.Contains("SqlServer"))
                    {
                        // SQL Server Stored Procedure Call
                        command.CommandText = "EXEC sp_GetSpendingInsights @MonthYear";
                        command.CommandType = CommandType.Text;

                        var param = command.CreateParameter();
                        param.ParameterName = "@MonthYear";
                        param.Value = monthYear;
                        command.Parameters.Add(param);
                    }
                    else
                    {
                        // SQLite Raw SQL Simulation with CTE (Common Table Expression)
                        command.CommandText = @"
                            WITH CategorySpending AS (
                                SELECT CategoryId, SUM(Amount) AS TotalSpent
                                FROM Expenses
                                WHERE strftime('%Y-%m', Date) = @TargetMonth
                                GROUP BY CategoryId
                            )
                            SELECT 
                                c.CategoryId,
                                c.Name AS CategoryName,
                                c.Color AS CategoryColor,
                                c.Icon AS CategoryIcon,
                                COALESCE(b.MonthlyLimit, c.BudgetLimit) AS BudgetLimit,
                                COALESCE(s.TotalSpent, 0.00) AS TotalSpent,
                                COALESCE(b.MonthlyLimit, c.BudgetLimit) - COALESCE(s.TotalSpent, 0.00) AS RemainingBudget,
                                CASE 
                                    WHEN COALESCE(b.MonthlyLimit, c.BudgetLimit) = 0 THEN 0.00
                                    ELSE ROUND((COALESCE(s.TotalSpent, 0.00) / COALESCE(b.MonthlyLimit, c.BudgetLimit)) * 100, 2)
                                END AS PercentageUsed,
                                CASE 
                                    WHEN COALESCE(b.MonthlyLimit, c.BudgetLimit) = 0 THEN 'No Budget Set'
                                    WHEN COALESCE(s.TotalSpent, 0.00) > COALESCE(b.MonthlyLimit, c.BudgetLimit) THEN 'Exceeded (Red)'
                                    WHEN COALESCE(s.TotalSpent, 0.00) >= (COALESCE(b.MonthlyLimit, c.BudgetLimit) * 0.8) THEN 'Warning (Yellow)'
                                    ELSE 'Healthy (Green)'
                                END AS BudgetStatus
                            FROM Categories c
                            LEFT JOIN Budgets b ON c.CategoryId = b.CategoryId 
                                AND strftime('%Y-%m', b.MonthYear) = @TargetMonth
                            LEFT JOIN CategorySpending s ON c.CategoryId = s.CategoryId
                            ORDER BY PercentageUsed DESC;";

                        var param = command.CreateParameter();
                        param.ParameterName = "@TargetMonth";
                        param.Value = monthYear.ToString("yyyy-MM");
                        command.Parameters.Add(param);
                    }

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            insights.Add(new SpendingInsightDto
                            {
                                CategoryId = reader.GetInt32(0),
                                CategoryName = reader.GetString(1),
                                CategoryColor = reader.IsDBNull(2) ? "#6c757d" : reader.GetString(2),
                                CategoryIcon = reader.IsDBNull(3) ? "fa-tags" : reader.GetString(3),
                                BudgetLimit = reader.GetDecimal(4),
                                TotalSpent = reader.GetDecimal(5),
                                RemainingBudget = reader.GetDecimal(6),
                                PercentageUsed = Convert.ToDecimal(reader.GetValue(7)),
                                BudgetStatus = reader.GetString(8)
                            });
                        }
                    }
                }
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }

            return insights;
        }

        public async Task<ReportViewModel> GetMonthlyReportAsync(DateTime startDate, DateTime endDate, int? categoryId)
        {
            var report = new ReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                SelectedCategoryId = categoryId,
                ExpensesList = new List<ReportExpenseItem>()
            };

            var connection = _context.Database.GetDbConnection();
            var provider = _context.Database.ProviderName;
            bool wasOpen = connection.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    if (provider != null && provider.Contains("SqlServer"))
                    {
                        // SQL Server Multi-Result Stored Procedure Call
                        command.CommandText = "EXEC sp_GetMonthlyReport @StartDate, @EndDate, @CategoryId";
                        
                        var paramStart = command.CreateParameter();
                        paramStart.ParameterName = "@StartDate";
                        paramStart.Value = startDate;
                        command.Parameters.Add(paramStart);

                        var paramEnd = command.CreateParameter();
                        paramEnd.ParameterName = "@EndDate";
                        paramEnd.Value = endDate;
                        command.Parameters.Add(paramEnd);

                        var paramCat = command.CreateParameter();
                        paramCat.ParameterName = "@CategoryId";
                        paramCat.Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;
                        command.Parameters.Add(paramCat);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            // Result Set 1: List of expenses
                            while (await reader.ReadAsync())
                            {
                                report.ExpensesList.Add(new ReportExpenseItem
                                {
                                    ExpenseId = reader.GetInt32(0),
                                    Title = reader.GetString(1),
                                    Amount = reader.GetDecimal(2),
                                    Date = reader.GetDateTime(3),
                                    Notes = reader.IsDBNull(4) ? null : reader.GetString(4),
                                    CategoryName = reader.GetString(5),
                                    CategoryColor = reader.IsDBNull(6) ? "#6c757d" : reader.GetString(6),
                                    CategoryIcon = reader.IsDBNull(7) ? "fa-tags" : reader.GetString(7)
                                });
                            }

                            // Result Set 2: Aggregated summary stats (optimized single database call)
                            if (await reader.NextResultAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    report.TotalSpent = reader.GetDecimal(0);
                                    report.AverageTransaction = reader.GetDecimal(1);
                                    report.TransactionCount = reader.GetInt32(2);
                                }
                            }
                        }
                    }
                    else
                    {
                        // SQLite fallback queries
                        command.CommandText = @"
                            SELECT 
                                e.ExpenseId,
                                e.Title,
                                e.Amount,
                                e.Date,
                                e.Notes,
                                c.Name AS CategoryName,
                                c.Color AS CategoryColor,
                                c.Icon AS CategoryIcon
                            FROM Expenses e
                            INNER JOIN Categories c ON e.CategoryId = c.CategoryId
                            WHERE e.Date >= @StartDate AND e.Date <= @EndDate
                              AND (@CategoryId IS NULL OR e.CategoryId = @CategoryId)
                            ORDER BY e.Date DESC;";

                        var paramStart = command.CreateParameter();
                        paramStart.ParameterName = "@StartDate";
                        paramStart.Value = startDate;
                        command.Parameters.Add(paramStart);

                        var paramEnd = command.CreateParameter();
                        paramEnd.ParameterName = "@EndDate";
                        paramEnd.Value = endDate;
                        command.Parameters.Add(paramEnd);

                        var paramCat = command.CreateParameter();
                        paramCat.ParameterName = "@CategoryId";
                        paramCat.Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;
                        command.Parameters.Add(paramCat);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                report.ExpensesList.Add(new ReportExpenseItem
                                {
                                    ExpenseId = reader.GetInt32(0),
                                    Title = reader.GetString(1),
                                    Amount = reader.GetDecimal(2),
                                    Date = reader.GetDateTime(3),
                                    Notes = reader.IsDBNull(4) ? null : reader.GetString(4),
                                    CategoryName = reader.GetString(5),
                                    CategoryColor = reader.IsDBNull(6) ? "#6c757d" : reader.GetString(6),
                                    CategoryIcon = reader.IsDBNull(7) ? "fa-tags" : reader.GetString(7)
                                });
                            }
                        }

                        // Run the second query for SQLite to fetch aggregates
                        using (var commandStats = connection.CreateCommand())
                        {
                            commandStats.CommandText = @"
                                SELECT 
                                    COALESCE(SUM(Amount), 0.00) AS TotalSpent,
                                    COALESCE(AVG(Amount), 0.00) AS AverageTransaction,
                                    COUNT(ExpenseId) AS TransactionCount
                                FROM Expenses
                                WHERE Date >= @StartDate AND Date <= @EndDate
                                  AND (@CategoryId IS NULL OR CategoryId = @CategoryId);";

                            var pStart = commandStats.CreateParameter();
                            pStart.ParameterName = "@StartDate";
                            pStart.Value = startDate;
                            commandStats.Parameters.Add(pStart);

                            var pEnd = commandStats.CreateParameter();
                            pEnd.ParameterName = "@EndDate";
                            pEnd.Value = endDate;
                            commandStats.Parameters.Add(pEnd);

                            var pCat = commandStats.CreateParameter();
                            pCat.ParameterName = "@CategoryId";
                            pCat.Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;
                            commandStats.Parameters.Add(pCat);

                            using (var readerStats = await commandStats.ExecuteReaderAsync())
                            {
                                if (await readerStats.ReadAsync())
                                {
                                    report.TotalSpent = readerStats.GetDecimal(0);
                                    report.AverageTransaction = readerStats.GetDecimal(1);
                                    report.TransactionCount = readerStats.GetInt32(2);
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }

            return report;
        }
    }
}
