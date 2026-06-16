-- SQL Server Stored Procedures
-- Project: Expense & Financial Analytics Tracker

USE FinancialTrackerDb;
GO

-- 1. Stored Procedure: sp_GetMonthlyReport
-- Returns all expenses within a specific date range, optionally filtered by category.
-- Includes summary metadata (total spent, average transaction amount, and count).

IF OBJECT_ID('sp_GetMonthlyReport', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetMonthlyReport;
GO

CREATE PROCEDURE sp_GetMonthlyReport
    @StartDate DATETIME2,
    @EndDate DATETIME2,
    @CategoryId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Return the list of expenses matching the filters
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
    WHERE e.Date >= @StartDate 
      AND e.Date <= @EndDate
      AND (@CategoryId IS NULL OR e.CategoryId = @CategoryId)
    ORDER BY e.Date DESC;

    -- Return a second result set with summary calculations (highly optimized using SQL Server stats)
    SELECT 
        ISNULL(SUM(e.Amount), 0.00) AS TotalSpent,
        ISNULL(AVG(e.Amount), 0.00) AS AverageTransaction,
        COUNT(e.ExpenseId) AS TransactionCount
    FROM Expenses e
    WHERE e.Date >= @StartDate 
      AND e.Date <= @EndDate
      AND (@CategoryId IS NULL OR e.CategoryId = @CategoryId);
END;
GO


-- 2. Stored Procedure: sp_GetSpendingInsights
-- Compares spending against the category budget for a specific month.
-- Assigns warning levels (Green, Yellow, Red) based on percentage of budget spent.

IF OBJECT_ID('sp_GetSpendingInsights', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetSpendingInsights;
GO

CREATE PROCEDURE sp_GetSpendingInsights
    @MonthYear DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TargetMonth NVARCHAR(7);
    SET @TargetMonth = FORMAT(@MonthYear, 'yyyy-MM');

    -- CTE to calculate total spent per category in the target month
    WITH CategorySpending AS (
        SELECT 
            CategoryId,
            SUM(Amount) AS TotalSpent
        FROM Expenses
        WHERE FORMAT(Date, 'yyyy-MM') = @TargetMonth
        GROUP BY CategoryId
    )
    SELECT 
        c.CategoryId,
        c.Name AS CategoryName,
        c.Color AS CategoryColor,
        c.Icon AS CategoryIcon,
        ISNULL(b.MonthlyLimit, c.BudgetLimit) AS BudgetLimit,
        ISNULL(s.TotalSpent, 0.00) AS TotalSpent,
        ISNULL(b.MonthlyLimit, c.BudgetLimit) - ISNULL(s.TotalSpent, 0.00) AS RemainingBudget,
        -- Calculate percentage of budget used
        CASE 
            WHEN ISNULL(b.MonthlyLimit, c.BudgetLimit) = 0 THEN 0.00
            ELSE ROUND((ISNULL(s.TotalSpent, 0.00) / ISNULL(b.MonthlyLimit, c.BudgetLimit)) * 100, 2)
        END AS PercentageUsed,
        -- Generate insight alert category
        CASE 
            WHEN ISNULL(b.MonthlyLimit, c.BudgetLimit) = 0 THEN 'No Budget Set'
            WHEN ISNULL(s.TotalSpent, 0.00) > ISNULL(b.MonthlyLimit, c.BudgetLimit) THEN 'Exceeded (Red)'
            WHEN ISNULL(s.TotalSpent, 0.00) >= (ISNULL(b.MonthlyLimit, c.BudgetLimit) * 0.8) THEN 'Warning (Yellow)'
            ELSE 'Healthy (Green)'
        END AS BudgetStatus
    FROM Categories c
    LEFT JOIN Budgets b ON c.CategoryId = b.CategoryId 
        AND FORMAT(b.MonthYear, 'yyyy-MM') = @TargetMonth
    LEFT JOIN CategorySpending s ON c.CategoryId = s.CategoryId
    ORDER BY PercentageUsed DESC;
END;
GO
