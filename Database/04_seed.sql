-- SQL Server Seed Data Script
-- Project: Expense & Financial Analytics Tracker

USE FinancialTrackerDb;
GO

-- 1. Seed Categories (using MERGE to prevent duplicate entries)
MERGE INTO Categories AS Target
USING (VALUES 
    ('Food & Dining', 'fa-utensils', '#FF6384', 500.00),
    ('Housing & Rent', 'fa-home', '#36A2EB', 1200.00),
    ('Transportation', 'fa-car', '#FFCE56', 300.00),
    ('Entertainment', 'fa-gamepad', '#9966FF', 200.00),
    ('Utilities & Bills', 'fa-bolt', '#4BC0C0', 400.00),
    ('Healthcare & Fitness', 'fa-heartbeat', '#FF9F40', 150.00),
    ('Shopping & Clothing', 'fa-shopping-bag', '#E7E9ED', 250.00)
) AS Source (Name, Icon, Color, BudgetLimit)
ON Target.Name = Source.Name
WHEN NOT MATCHED THEN
    INSERT (Name, Icon, Color, BudgetLimit)
    VALUES (Source.Name, Source.Icon, Source.Color, Source.BudgetLimit);
GO

-- 2. Seed Budgets for May 2026 and June 2026
DECLARE @FoodId INT, @HousingId INT, @TransId INT, @EntertId INT, @UtilityId INT, @HealthId INT, @ShopId INT;

SELECT @FoodId = CategoryId FROM Categories WHERE Name = 'Food & Dining';
SELECT @HousingId = CategoryId FROM Categories WHERE Name = 'Housing & Rent';
SELECT @TransId = CategoryId FROM Categories WHERE Name = 'Transportation';
SELECT @EntertId = CategoryId FROM Categories WHERE Name = 'Entertainment';
SELECT @UtilityId = CategoryId FROM Categories WHERE Name = 'Utilities & Bills';
SELECT @HealthId = CategoryId FROM Categories WHERE Name = 'Healthcare & Fitness';
SELECT @ShopId = CategoryId FROM Categories WHERE Name = 'Shopping & Clothing';

-- Budgets for May 2026
IF NOT EXISTS (SELECT 1 FROM Budgets WHERE MonthYear = '2026-05-01 00:00:00')
BEGIN
    INSERT INTO Budgets (CategoryId, MonthlyLimit, MonthYear, Notes) VALUES
    (@FoodId, 500.00, '2026-05-01 00:00:00', 'May budget food'),
    (@HousingId, 1200.00, '2026-05-01 00:00:00', 'May rent fixed'),
    (@TransId, 250.00, '2026-05-01 00:00:00', 'May commute budget'),
    (@EntertId, 200.00, '2026-05-01 00:00:00', 'May movies and gaming'),
    (@UtilityId, 450.00, '2026-05-01 00:00:00', 'May summer bills'),
    (@ShopId, 300.00, '2026-05-01 00:00:00', 'May clothing purchases');
END

-- Budgets for June 2026
IF NOT EXISTS (SELECT 1 FROM Budgets WHERE MonthYear = '2026-06-01 00:00:00')
BEGIN
    INSERT INTO Budgets (CategoryId, MonthlyLimit, MonthYear, Notes) VALUES
    (@FoodId, 550.00, '2026-06-01 00:00:00', 'June food'),
    (@HousingId, 1200.00, '2026-06-01 00:00:00', 'June rent fixed'),
    (@TransId, 300.00, '2026-06-01 00:00:00', 'June commute & fuel'),
    (@EntertId, 150.00, '2026-06-01 00:00:00', 'Reduced entertainment budget'),
    (@UtilityId, 400.00, '2026-06-01 00:00:00', 'June utilities'),
    (@HealthId, 150.00, '2026-06-01 00:00:00', 'Gym membership renewal');
END
GO

-- 3. Seed Expenses for May and June 2026
DECLARE @FoodId INT, @HousingId INT, @TransId INT, @EntertId INT, @UtilityId INT, @HealthId INT, @ShopId INT;

SELECT @FoodId = CategoryId FROM Categories WHERE Name = 'Food & Dining';
SELECT @HousingId = CategoryId FROM Categories WHERE Name = 'Housing & Rent';
SELECT @TransId = CategoryId FROM Categories WHERE Name = 'Transportation';
SELECT @EntertId = CategoryId FROM Categories WHERE Name = 'Entertainment';
SELECT @UtilityId = CategoryId FROM Categories WHERE Name = 'Utilities & Bills';
SELECT @HealthId = CategoryId FROM Categories WHERE Name = 'Healthcare & Fitness';
SELECT @ShopId = CategoryId FROM Categories WHERE Name = 'Shopping & Clothing';

-- Only insert expenses if table is completely empty
IF NOT EXISTS (SELECT 1 FROM Expenses)
BEGIN
    INSERT INTO Expenses (Title, Amount, Date, CategoryId, Notes) VALUES
    -- May 2026 Expenses
    ('Monthly Apartment Rent', 1200.00, '2026-05-01 10:00:00', @HousingId, 'Paid rent direct bank transfer'),
    ('Grocery Shopping - Whole Foods', 145.50, '2026-05-03 15:30:00', @FoodId, 'Weekly groceries'),
    ('Gas Station Fuel', 45.00, '2026-05-04 08:20:00', @TransId, 'Filled up sedan tank'),
    ('Netflix Subscription', 15.99, '2026-05-05 02:00:00', @EntertId, 'Monthly standard plan auto-debit'),
    ('Dinner at Italian Restaurant', 85.00, '2026-05-09 20:30:00', @FoodId, 'Celebration dinner with family'),
    ('Electricity Bill Payment', 120.45, '2026-05-12 11:00:00', @UtilityId, 'Power utility company payment'),
    ('Water Bill Payment', 45.60, '2026-05-14 14:00:00', @UtilityId, 'Water utility'),
    ('Uber Ride to Office', 22.50, '2026-05-16 08:45:00', @TransId, 'Rainy day commute'),
    ('Steam Game Purchase', 59.99, '2026-05-18 21:00:00', @EntertId, 'Bought RPG game'),
    ('Grocery Shopping - Trader Joes', 98.40, '2026-05-20 18:00:00', @FoodId, 'Mid-month grocery run'),
    ('Gas Station Fuel', 48.00, '2026-05-22 09:15:00', @TransId, 'Refueled car'),
    ('Internet Bill', 65.00, '2026-05-24 10:00:00', @UtilityId, 'High-speed broadband auto-pay'),
    ('Concert Ticket', 75.00, '2026-05-26 19:00:00', @EntertId, 'Weekend live music'),
    ('New Running Shoes', 120.00, '2026-05-28 16:30:00', @ShopId, 'Nike Pegasus on discount'),

    -- June 2026 Expenses (Current Month)
    ('Monthly Apartment Rent', 1200.00, '2026-06-01 10:00:00', @HousingId, 'Paid rent direct bank transfer'),
    ('Grocery Shopping - Whole Foods', 165.20, '2026-06-02 17:30:00', @FoodId, 'Weekly stock up'),
    ('Gym Monthly Membership', 80.00, '2026-06-03 08:00:00', @HealthId, 'Monthly membership fee'),
    ('Gas Station Fuel', 50.00, '2026-06-04 07:45:00', @TransId, 'Fuel fill up'),
    ('Netflix Subscription', 15.99, '2026-06-05 02:00:00', @EntertId, 'Auto-debit recurring'),
    ('Electricity Bill Payment', 158.30, '2026-06-10 11:30:00', @UtilityId, 'Higher summer aircon usage'),
    ('Dinner Date at Sushi Bar', 110.00, '2026-06-07 21:00:00', @FoodId, 'Weekend dinner'),
    ('Uber Ride', 18.00, '2026-06-08 18:30:00', @TransId, 'Commute to meet friends'),
    ('Grocery Shopping - Local Market', 62.40, '2026-06-11 12:00:00', @FoodId, 'Fresh veggies and dairy'),
    ('Pharmacy Prescription Refill', 35.00, '2026-06-09 15:00:00', @HealthId, 'Allergy medication'),
    ('Water Bill Payment', 42.10, '2026-06-12 10:00:00', @UtilityId, 'Monthly billing cycle');
END
GO
