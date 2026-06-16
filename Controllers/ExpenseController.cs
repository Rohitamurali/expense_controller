using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using net_project.Data;
using net_project.Models;

namespace net_project.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly FinancialTrackerDbContext _context;

        public ExpenseController(FinancialTrackerDbContext context)
        {
            _context = context;
        }

        // GET: Expense
        public async Task<IActionResult> Index(string searchString, int? categoryId, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["DateSortParm"] = string.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["AmountSortParm"] = sortOrder == "Amount" ? "amount_desc" : "Amount";
            ViewData["TitleSortParm"] = sortOrder == "Title" ? "title_desc" : "Title";
            ViewData["CurrentSort"] = sortOrder;

            // Load categories for filter dropdown
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            ViewBag.CategoriesList = new SelectList(categories, "CategoryId", "Name", categoryId);

            var expensesQuery = _context.Expenses.Include(e => e.Category).AsQueryable();

            // Apply Search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                expensesQuery = expensesQuery.Where(e => e.Title.Contains(searchString) || (e.Notes != null && e.Notes.Contains(searchString)));
            }

            // Apply Category filter
            if (categoryId.HasValue)
            {
                expensesQuery = expensesQuery.Where(e => e.CategoryId == categoryId.Value);
            }

            // Apply Sorting
            switch (sortOrder)
            {
                case "date_desc":
                    expensesQuery = expensesQuery.OrderByDescending(e => e.Date);
                    break;
                case "Amount":
                    expensesQuery = expensesQuery.OrderBy(e => e.Amount);
                    break;
                case "amount_desc":
                    expensesQuery = expensesQuery.OrderByDescending(e => e.Amount);
                    break;
                case "Title":
                    expensesQuery = expensesQuery.OrderBy(e => e.Title);
                    break;
                case "title_desc":
                    expensesQuery = expensesQuery.OrderByDescending(e => e.Title);
                    break;
                default:
                    expensesQuery = expensesQuery.OrderByDescending(e => e.Date); // Default sort
                    break;
            }

            return View(await expensesQuery.ToListAsync());
        }

        // GET: Expense/Create
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name");
            return View(new Expense { Date = DateTime.Now });
        }

        // POST: Expense/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ExpenseId,Title,Amount,Date,CategoryId,Notes")] Expense expense)
        {
            if (ModelState.IsValid)
            {
                _context.Add(expense);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Expense added successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", expense.CategoryId);
            return View(expense);
        }

        // GET: Expense/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null)
            {
                return NotFound();
            }
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", expense.CategoryId);
            return View(expense);
        }

        // POST: Expense/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ExpenseId,Title,Amount,Date,CategoryId,Notes")] Expense expense)
        {
            if (id != expense.ExpenseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(expense);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Expense updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExpenseExists(expense.ExpenseId))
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
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", expense.CategoryId);
            return View(expense);
        }

        // POST: Expense/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Expense deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ExpenseExists(int id)
        {
            return _context.Expenses.Any(e => e.ExpenseId == id);
        }
    }
}
