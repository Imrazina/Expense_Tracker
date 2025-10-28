using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly AppDbContext _context;

        public ExpensesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Expenses
        [RequireLogin]
        public async Task<IActionResult> Index(int? categoryId, DateTime? dateFrom, DateTime? dateTo)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return RedirectToAction("Auth", "Account", new { form = "login" });
            
            var expensesQuery = _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.UserId == currentUserId.Value)
                .AsQueryable();
            
            if (dateFrom.HasValue)
                expensesQuery = expensesQuery.Where(e => e.Date >= DateTime.SpecifyKind(dateFrom.Value, DateTimeKind.Utc));
            if (dateTo.HasValue)
                expensesQuery = expensesQuery.Where(e => e.Date <= DateTime.SpecifyKind(dateTo.Value, DateTimeKind.Utc));

            if (categoryId.HasValue)
                expensesQuery = expensesQuery.Where(e => e.CategoryId == categoryId.Value);

            expensesQuery = expensesQuery.OrderByDescending(e => e.Date);

            var expensesList = await expensesQuery.ToListAsync();
            
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.TotalAmount = expensesList.Sum(e => e.Amount);
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedDateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.SelectedDateTo = dateTo?.ToString("yyyy-MM-dd");

            return View(expensesList);
        }

        // GET: Expenses/Create
        [RequireLogin]
        public IActionResult Create()
        {
            PopulateDropDowns();
            return View();
        }

        // POST: Expenses/Create
        [RequireLogin]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Expense expense)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return RedirectToAction("Auth", "Account", new { form = "login" });

            expense.UserId = currentUserId.Value;
            expense.Date = DateTime.SpecifyKind(expense.Date, DateTimeKind.Utc);

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == expense.CategoryId);
            if (!categoryExists)
                ModelState.AddModelError("CategoryId", "Selected category does not exist.");

            if (ModelState.IsValid)
            {
                _context.Expenses.Add(expense);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            PopulateDropDowns(expense);
            return View(expense);
        }

        // GET: Expenses/Edit/5
        [RequireLogin]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return NotFound();

            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return RedirectToAction("Auth", "Account", new { form = "login" });

            var expense = await _context.Expenses
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id.Value && e.UserId == currentUserId.Value);

            if (expense == null) return NotFound();

            PopulateDropDowns(expense);
            return View(expense);
        }

        // POST: Expenses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireLogin]
        public async Task<IActionResult> Edit(int id, Expense expense)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue || expense.UserId != currentUserId.Value)
                return RedirectToAction("Auth", "Account", new { form = "login" }); 

            if (id != expense.Id) return NotFound();

            expense.Date = DateTime.SpecifyKind(expense.Date, DateTimeKind.Utc);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(expense);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Expenses.AnyAsync(e => e.Id == expense.Id && e.UserId == currentUserId.Value))
                        return NotFound();
                    else
                        throw;
                }
            }

            PopulateDropDowns(expense);
            return View(expense);
        }

        // GET: Expenses/Delete/5
        [RequireLogin]
        public async Task<IActionResult> Delete(int? id)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return RedirectToAction("Auth", "Account", new { form = "login" });

            if (!id.HasValue) return NotFound();

            var expense = await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id.Value && e.UserId == currentUserId.Value);

            if (expense == null) return NotFound();

            return View(expense);
        }

        // POST: Expenses/DeleteConfirmed
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        [RequireLogin]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return RedirectToAction("Auth", "Account", new { form = "login" });

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == currentUserId.Value);

            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Expenses/All
        [HttpGet("All")]
        [RequireLogin]
        public IActionResult All(int? categoryId, DateTime? dateFrom, DateTime? dateTo)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return RedirectToAction("Auth", "Account", new { form = "login" });

            var expenses = _context.Expenses
                .Where(e => e.UserId == currentUserId.Value)
                .AsQueryable();

            if (categoryId.HasValue)
                expenses = expenses.Where(e => e.CategoryId == categoryId.Value);
            if (dateFrom.HasValue)
                expenses = expenses.Where(e => e.Date >= DateTime.SpecifyKind(dateFrom.Value, DateTimeKind.Utc));
            if (dateTo.HasValue)
                expenses = expenses.Where(e => e.Date <= DateTime.SpecifyKind(dateTo.Value, DateTimeKind.Utc));

            expenses = expenses.OrderByDescending(e => e.Date);

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.TotalAmount = expenses.Sum(e => e.Amount);
            
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedDateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.SelectedDateTo = dateTo?.ToString("yyyy-MM-dd");

            return View(expenses.ToList());
        }


    
        private void PopulateDropDowns(Expense? expense = null)
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", expense?.CategoryId);
        }
    }
}
