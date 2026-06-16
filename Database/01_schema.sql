-- SQL Server Database Schema Setup
-- Project: Expense & Financial Analytics Tracker

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FinancialTrackerDb')
BEGIN
    CREATE DATABASE FinancialTrackerDb;
END
GO

USE FinancialTrackerDb;
GO

-- 1. Create Categories Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    CREATE TABLE Categories (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL UNIQUE,
        Icon NVARCHAR(50) NULL,
        Color NVARCHAR(20) NULL,
        BudgetLimit DECIMAL(18,2) NOT NULL DEFAULT 0.00
    );
END
GO

-- 2. Create Expenses Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Expenses')
BEGIN
    CREATE TABLE Expenses (
        ExpenseId INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(100) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Date DATETIME2 NOT NULL,
        CategoryId INT NOT NULL,
        Notes NVARCHAR(500) NULL,
        CONSTRAINT FK_Expenses_Categories FOREIGN KEY (CategoryId) 
            REFERENCES Categories(CategoryId) ON DELETE CASCADE
    );
END
GO

-- 3. Create Budgets Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Budgets')
BEGIN
    CREATE TABLE Budgets (
        BudgetId INT IDENTITY(1,1) PRIMARY KEY,
        CategoryId INT NOT NULL,
        MonthlyLimit DECIMAL(18,2) NOT NULL,
        MonthYear DATETIME2 NOT NULL, -- Format: YYYY-MM-01 00:00:00
        Notes NVARCHAR(250) NULL,
        CONSTRAINT FK_Budgets_Categories FOREIGN KEY (CategoryId) 
            REFERENCES Categories(CategoryId) ON DELETE CASCADE,
        CONSTRAINT UQ_Budget_Category_Month UNIQUE (CategoryId, MonthYear)
    );
END
GO
