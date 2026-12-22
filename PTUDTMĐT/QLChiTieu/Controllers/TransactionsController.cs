using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Controllers;

public class TransactionsController : Controller
{
    private readonly AppDbContext _context;

    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Transactions
    public async Task<IActionResult> Index([FromQuery] TransactionListViewModel filter)
    {
        filter.Page = filter.Page < 1 ? 1 : filter.Page;
        filter.PageSize = filter.PageSize is < 1 or > 100 ? 10 : filter.PageSize;
        filter.SortBy = string.IsNullOrWhiteSpace(filter.SortBy) ? "date_desc" : filter.SortBy;

        if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate > filter.ToDate)
        {
            ModelState.AddModelError(string.Empty, "Từ ngày không được lớn hơn đến ngày.");
        }

        if (filter.MinAmount.HasValue && filter.MaxAmount.HasValue && filter.MinAmount > filter.MaxAmount)
        {
            ModelState.AddModelError(string.Empty, "Số tiền tối thiểu không được lớn hơn số tiền tối đa.");
        }

        var query = _context.Transactions.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var keyword = filter.Search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(keyword) ||
                (t.Category != null && t.Category.ToLower().Contains(keyword)) ||
                (t.Note != null && t.Note.ToLower().Contains(keyword)));
        }

        if (filter.Type.HasValue && Enum.IsDefined(typeof(TransactionType), filter.Type.Value))
        {
            query = query.Where(t => t.Type == filter.Type.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var cat = filter.Category.Trim();
            query = query.Where(t => t.Category == cat);
        }

        if (filter.FromDate.HasValue)
        {
            var from = filter.FromDate.Value.Date;
            query = query.Where(t => t.TransactionDate >= from);
        }

        if (filter.ToDate.HasValue)
        {
            var to = filter.ToDate.Value.Date;
            query = query.Where(t => t.TransactionDate <= to);
        }

        if (filter.MinAmount.HasValue)
        {
            var min = filter.MinAmount.Value;
            query = query.Where(t => t.Amount >= min);
        }

        if (filter.MaxAmount.HasValue)
        {
            var max = filter.MaxAmount.Value;
            query = query.Where(t => t.Amount <= max);
        }

        // Sắp xếp ở phía SQLite (cast double cho Amount để tương thích SQLite)
        query = filter.SortBy switch
        {
            "date_asc" => query.OrderBy(t => t.TransactionDate).ThenBy(t => t.Id),
            "amount_desc" => query.OrderByDescending(t => (double)t.Amount).ThenByDescending(t => t.TransactionDate),
            "amount_asc" => query.OrderBy(t => (double)t.Amount).ThenByDescending(t => t.TransactionDate),
            _ => query.OrderByDescending(t => t.TransactionDate).ThenByDescending(t => t.Id)
        };

        filter.TotalItems = await query.CountAsync();

        var totalPages = filter.TotalPages;
        if (totalPages > 0 && filter.Page > totalPages)
        {
            filter.Page = totalPages;
        }

        filter.Transactions = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        // Tổng hợp thu/chi trên tập kết quả lọc (chỉ select 2 cột nhẹ)
        var summary = await query
            .Select(t => new { t.Type, t.Amount })
            .ToListAsync();

        filter.TotalIncome = summary.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        filter.TotalExpense = summary.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        filter.AvailableCategories = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.Category != null && t.Category != "")
            .Select(t => t.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        return View(filter);
    }

    // GET: Transactions/Create
    public IActionResult Create()
    {
        var model = new Transaction
        {
            TransactionDate = DateTime.Today,
            Type = TransactionType.Expense
        };
        return View(model);
    }

    // POST: Transactions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transaction transaction)
    {
        if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
        {
            ModelState.AddModelError(nameof(transaction.Type), "Loại giao dịch không hợp lệ.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(transaction);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Thêm giao dịch thành công.";
            return RedirectToAction(nameof(Index));
        }

        return View(transaction);
    }

    // GET: Transactions/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Transaction transaction)
    {
        if (id != transaction.Id)
        {
            return NotFound();
        }

        if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
        {
            ModelState.AddModelError(nameof(transaction.Type), "Loại giao dịch không hợp lệ.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(transaction);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cập nhật giao dịch thành công.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Transactions.AnyAsync(e => e.Id == transaction.Id))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        return View(transaction);
    }

    // GET: Transactions/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(m => m.Id == id);

        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa giao dịch.";
        }

        return RedirectToAction(nameof(Index));
    }
}
