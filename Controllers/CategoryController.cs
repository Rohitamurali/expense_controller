using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using net_project.Data;
using net_project.Models;

namespace net_project.Controllers
{
    public class CategoryController : Controller
    {
        private readonly FinancialTrackerDbContext _context;

        public CategoryController(FinancialTrackerDbContext context)
        {
            _context = context;
        }

        // GET: Category
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Include(c => c.Budgets)
                .OrderBy(c => c.Name)
                .ToListAsync();

            // Set up target month/year for display in budget settings
            ViewBag.CurrentYear = DateTime.Now.Year;
            ViewBag.CurrentMonth = DateTime.Now.Month;

            return View(categories);
        }

        // GET: Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,Name,Icon,Color,BudgetLimit")] Category category)
        {
            if (ModelState.IsValid)
            {
                // Check if name is unique
                if (await _context.Categories.AnyAsync(c => c.Name.ToLower() == category.Name.ToLower()))
                {
                    ModelState.AddModelError("Name", "A category with this name already exists.");
                    return View(category);
                }

                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Category created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Category/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name,Icon,Color,BudgetLimit")] Category category)
        {
            if (id != category.CategoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Check for name duplicates excluding itself
                if (await _context.Categories.AnyAsync(c => c.Name.ToLower() == category.Name.ToLower() && c.CategoryId != category.CategoryId))
                {
                    ModelState.AddModelError("Name", "A category with this name already exists.");
                    return View(category);
                }

                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Category updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // POST: Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Category and all its associated expenses/budgets deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Category/Budgets
        // Display list of monthly budgets and allow adding/updating them
        public async Task<IActionResult> Budgets(int? year, int? month)
        {
            int targetYear = year ?? DateTime.Now.Year;
            int targetMonth = month ?? DateTime.Now.Month;
            var targetDate = new DateTime(targetYear, targetMonth, 1);

            ViewBag.SelectedYear = targetYear;
            ViewBag.SelectedMonth = targetMonth;
            ViewBag.MonthLabel = targetDate.ToString("MMMM yyyy");

            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            var budgets = await _context.Budgets
                .Where(b => b.MonthYear.Year == targetYear && b.MonthYear.Month == targetMonth)
                .ToDictionaryAsync(b => b.CategoryId);

            ViewBag.Budgets = budgets;
            return View(categories);
        }

        // POST: Category/SetBudget
        // AJAX/Form endpoint to save/update a specific category's budget for a month
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetBudget(int categoryId, decimal limit, int year, int month, string? notes)
        {
            var targetDate = new DateTime(year, month, 1);

            var existingBudget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.CategoryId == categoryId && b.MonthYear == targetDate);

            if (limit <= 0)
            {
                // Delete budget if limit set to 0 or negative
                if (existingBudget != null)
                {
                    _context.Budgets.Remove(existingBudget);
                    await _context.SaveChangesAsync();
                }
                TempData["SuccessMessage"] = "Budget cleared for this category.";
            }
            else
            {
                if (existingBudget != null)
                {
                    existingBudget.MonthlyLimit = limit;
                    existingBudget.Notes = notes;
                    _context.Update(existingBudget);
                }
                else
                {
                    var newBudget = new Budget
                    {
                        CategoryId = categoryId,
                        MonthlyLimit = limit,
                        MonthYear = targetDate,
                        Notes = notes
                    };
                    _context.Add(newBudget);
                }
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Budget set to {limit:C} for this category.";
            }

            return RedirectToAction(nameof(Budgets), new { year = year, month = month });
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.CategoryId == id);
        }
    }
}
