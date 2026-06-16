# FinTrack: Expense & Financial Analytics Tracker

FinTrack is a premium, resume-ready **ASP.NET Core MVC** web application designed to track expenses, manage monthly budgets, and analyze spending patterns. It is engineered with **C#**, **.NET 8.0**, and **Entity Framework Core** with built-in configurations to run on both **Microsoft SQL Server** (for production/enterprise showcasing) and **SQLite** (for zero-configuration local runs).

To showcase enterprise-level backend and database capabilities, FinTrack integrates raw SQL scripts, non-clustered indexes, custom database views, and multi-result stored procedures executed via ADO.NET command readers.

---

## 🎯 Resume bullet points (Ready to copy-paste!)

Below are impact-focused bullet points you can add directly to your resume under this project:

- **Full-Stack Development:** Designed and built a financial analytics dashboard using **C#**, **.NET 8.0 (ASP.NET Core MVC)**, **Entity Framework Core**, and **Chart.js** to track monthly spending trends, category distributions, and budget status.
- **Database Optimization & Indexing:** Implemented relational schemas in **SQL Server**, creating optimized non-clustered indexes on high-frequency query columns (`Date`, `CategoryId`) to reduce dashboard load times and query execution cost.
- **Advanced SQL Objects:** Wrote and optimized complex **Stored Procedures** (e.g., multi-result report engines calculating monthly aggregates) and **Database Views** (e.g., category-wise budget variance summaries) to push heavy aggregations to the database layer.
- **High-Performance Data Access:** Utilized **ADO.NET DbDataReader** inside EF Core to process multiple database result sets in a single round-trip, significantly reducing network overhead for report generation.
- **CSV Data Export Service:** Built a custom data-serialization stream in C# to export dynamically filtered transaction datasets into downloadable CSV files.
- **Cross-Database Portability:** Structured the database context to support runtime provider toggles, facilitating seamless transitions between **SQLite** (for lightweight local testing) and **MS SQL Server** (for enterprise deployment).

---

## 🛠️ Technology Stack

- **Backend:** C# / .NET 8.0 Web App (Model-View-Controller)
- **Database ORM:** Entity Framework Core (EF Core 8.0)
- **Primary Database:** Microsoft SQL Server
- **Local Testing Database:** SQLite (Zero configuration required)
- **Frontend Design:** HTML5, CSS3 (Custom Slate-Dark Glassmorphic design), Bootstrap 5
- **Visualizations:** Chart.js (Interactive line & doughnut charts)
- **Iconography:** FontAwesome 6

---

## 📂 Project Architecture

```text
FinTrack/
│
├── Database/                     # SQL Server Database Objects (Resume Showcase)
│   ├── 01_schema.sql             # Table structures, Constraints, & FKs
│   ├── 02_views_and_indexes.sql  # Optimized Indexes & Category Aggregation View
│   ├── 03_stored_procedures.sql  # Reporting & Budget Analysis Stored Procedures
│   └── 04_seed.sql               # May & June 2026 Realistic Seed Data
│
├── Controllers/                  # MVC Controllers (Presentation & Service Binding)
│   ├── HomeController.cs         # Dashboard stats, trend logic, and budget alerts
│   ├── ExpenseController.cs      # CRUD transactions with searching & column sorting
│   ├── CategoryController.cs     # Categories setup and Monthly Budget planner
│   └── ReportController.cs      # SQL execution filters and CSV download handler
│
├── Models/                       # Domain Entities & ViewModels
│   ├── Category.cs               # Category model
│   ├── Expense.cs                # Expense model
│   ├── Budget.cs                 # Monthly category budget limits
│   └── ViewModels/               # Aggregated models for charts & reports
│
├── Data/                         # Entity Framework Context & Initializers
│   ├── FinancialTrackerDbContext.cs  # Entity mappings & Db configuration
│   └── DbInitializer.cs         # In-app automatic seeder (populates May/June data)
│
├── Services/                     # Data Access Layer
│   ├── IDatabaseService.cs      # Database access contract
│   └── DatabaseService.cs       # Stored Procedure/CTE ADO.NET execution service
│
├── Views/                        # Razor Presentation Templates
│   ├── Shared/_Layout.cshtml     # App Shell, sidebar layout & CSS references
│   ├── Home/Index.cshtml         # Dashboard page with Chart.js configurations
│   ├── Expense/                  # Expense CRUD views
│   ├── Category/                 # Category list & Budgets planning workspace
│   └── Report/Index.cshtml       # Query runner grid with CSV export trigger
│
├── wwwroot/                      # Static Assets (Compiled styles and scripts)
│   └── css/site.css              # Custom premium glassmorphic dark theme stylesheet
│
├── appsettings.json              # Connection strings and DatabaseProvider toggle
└── Program.cs                    # Application bootstrapping and DI container
```

---

## 💾 Database Schema Details

The application models a clean, normalized relational structure:
1. **`Categories`**: Holds spending categories (e.g. Food, Rent) with custom hex colors, UI icons, and a default fallback budget limit.
2. **`Expenses`**: Holds individual transaction records with a title, decimal amount, date, and a foreign key constraint linking to `Categories` (`ON DELETE CASCADE`).
3. **`Budgets`**: Allows users to override default budget limits on a month-to-month basis. It has a unique constraint `UQ_Budget_Category_Month` preventing duplicate limits for the same category in the same month.

### Key Database Objects Built:
- **`v_CategorySpendingSummary` (View):** Joins Categories, Budgets, and Expenses to compute total monthly spending vs active limits per category.
- **`sp_GetSpendingInsights` (Stored Procedure):** Examines category expenditures for a target month, computing consumption percentages and designating alert states:
  - `Healthy (Green)` (spent < 80%)
  - `Warning (Yellow)` (spent 80% - 100%)
  - `Exceeded (Red)` (spent > 100%)
- **`sp_GetMonthlyReport` (Stored Procedure):** Retrieves filtered records and returns a second output set containing query-level aggregates (Total, Count, Average) using a single query round-trip.

---

## 🚀 Running the Project Locally

### Prerequisites
- .NET 8.0 SDK installed.

### 1. Zero-Configuration Mode (SQLite) - Default
1. Open the project folder in terminal.
2. Run the command:
   ```bash
   dotnet run
   ```
3. Open your browser and navigate to `http://localhost:5170` (or the port shown in console).
4. The database file `FinancialTracker.db` is automatically created, schema migrated, and seeded with realistic records for **June 2026** (current month) and **May 2026** (previous month).

### 2. SQL Server Mode
To run on a full MS SQL Server database:
1. Open `appsettings.json` and change the `"DatabaseProvider"` value to `"SqlServer"`:
   ```json
   "DatabaseProvider": "SqlServer"
   ```
2. Update the connection string `"SqlServerConnection"` with your server credentials.
3. Apply the schema and seed scripts located in the `Database/` folder onto your SQL Server instance:
   - Run `01_schema.sql`
   - Run `02_views_and_indexes.sql`
   - Run `03_stored_procedures.sql`
   - Run `04_seed.sql`
4. Run the project:
   ```bash
   dotnet run
   ```
