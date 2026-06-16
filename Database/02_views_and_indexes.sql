-- SQL Server Views and Indexes
-- Project: Expense & Financial Analytics Tracker

USE FinancialTrackerDb;
GO

-- 1. Indexes for Performance Optimization
-- Indexes on frequently filtered and joined columns to speed up dashboard queries

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Expenses_CategoryId_Date')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Expenses_CategoryId_Date 
    ON Expenses (CategoryId, Date)
    INCLUDE (Amount, Title);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Expenses_Date')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Expenses_Date
    ON Expenses (Date)
    INCLUDE (Amount, CategoryId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Budgets_MonthYear')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Budgets_MonthYear
    ON Budgets (MonthYear)
    INCLUDE (CategoryId, MonthlyLimit);
END
GO


-- 2. View: v_CategorySpendingSummary
-- Aggregates monthly spending per category and matches it with the budget limit for that month.
-- This helps the C# application pull aggregated data directly without complex LINQ queries.

IF OBJECT_ID('v_CategorySpendingSummary', 'V') IS NOT NULL
    DROP VIEW v_CategorySpendingSummary;
GO

CREATE VIEW v_CategorySpendingSummary AS
SELECT 
    c.CategoryId,
    c.Name AS CategoryName,
    c.Color AS CategoryColor,
    c.Icon AS CategoryIcon,
    ISNULL(b.MonthlyLimit, c.BudgetLimit) AS ActiveBudgetLimit,
    ISNULL(SUM(e.Amount), 0.00) AS TotalSpent,
    ISNULL(b.MonthlyLimit, c.BudgetLimit) - ISNULL(SUM(e.Amount), 0.00) AS RemainingBudget,
    -- Determine the month and year of spending; fallback to current month if no expenses
    COALESCE(
        CAST(FORMAT(e.Date, 'yyyy-MM-01') AS DATETIME2), 
        CAST(FORMAT(b.MonthYear, 'yyyy-MM-01') AS DATETIME2),
        CAST(FORMAT(GETDATE(), 'yyyy-MM-01') AS DATETIME2)
    ) AS MonthYear
FROM Categories c
LEFT JOIN Budgets b ON c.CategoryId = b.CategoryId
LEFT JOIN Expenses e ON c.CategoryId = e.CategoryId 
    AND FORMAT(e.Date, 'yyyy-MM') = FORMAT(ISNULL(b.MonthYear, GETDATE()), 'yyyy-MM')
GROUP BY 
    c.CategoryId, 
    c.Name, 
    c.Color, 
    c.Icon, 
    c.BudgetLimit,
    b.MonthlyLimit, 
    b.MonthYear,
    FORMAT(e.Date, 'yyyy-MM'),
    FORMAT(b.MonthYear, 'yyyy-MM');
GO
