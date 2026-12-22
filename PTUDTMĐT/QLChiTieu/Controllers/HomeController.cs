using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? month, int? year)
    {
        var now = DateTime.Today;
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : now.Month;
        var selectedYear = year is >= 2000 and <= 2100 ? year.Value : now.Year;

        var availableYears = await _context.Transactions
            .Select(t => t.TransactionDate.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        if (!availableYears.Contains(selectedYear))
        {
            availableYears.Add(selectedYear);
            availableYears = availableYears.OrderByDescending(y => y).ToList();
        }

        // Lấy dữ liệu của năm được chọn để tổng hợp (tránh lỗi SQLite Sum trên decimal)
        var yearTransactions = await _context.Transactions
            .Where(t => t.TransactionDate.Year == selectedYear)
            .Select(t => new
            {
                t.Amount,
                t.Type,
                t.Category,
                t.TransactionDate.Month
            })
            .ToListAsync();

        var monthTransactions = yearTransactions
            .Where(t => t.Month == selectedMonth)
            .ToList();

        var totalIncome = monthTransactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var monthLabels = Enumerable.Range(1, 12)
            .Select(m => $"Tháng {m}")
            .ToList();

        var monthlyIncome = Enumerable.Range(1, 12)
            .Select(m => yearTransactions
                .Where(t => t.Month == m && t.Type == TransactionType.Income)
                .Sum(t => t.Amount))
            .ToList();

        var monthlyExpense = Enumerable.Range(1, 12)
            .Select(m => yearTransactions
                .Where(t => t.Month == m && t.Type == TransactionType.Expense)
                .Sum(t => t.Amount))
            .ToList();

        var expenseByCategory = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => string.IsNullOrWhiteSpace(t.Category) ? "Chưa phân loại" : t.Category.Trim())
            .Select(g => new
            {
                Category = g.Key,
                Amount = g.Sum(x => x.Amount)
            })
            .OrderByDescending(x => x.Amount)
            .ToList();

        var viewModel = new DashboardViewModel
        {
            SelectedMonth = selectedMonth,
            SelectedYear = selectedYear,
            AvailableYears = availableYears,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            TransactionCount = monthTransactions.Count,
            MonthLabels = monthLabels,
            MonthlyIncome = monthlyIncome,
            MonthlyExpense = monthlyExpense,
            ExpenseCategoryLabels = expenseByCategory.Select(x => x.Category).ToList(),
            ExpenseCategoryAmounts = expenseByCategory.Select(x => x.Amount).ToList()
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
