using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Controllers;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Tests;

public class DashboardAndTransactionTests
{
    private static (AppDbContext Context, SqliteConnection Connection) CreateSqliteInMemoryContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return (context, connection);
    }

    private static ITempDataDictionary CreateTempData()
    {
        return new TempDataDictionary(new DefaultHttpContext(), new DummyTempDataProvider());
    }

    private sealed class DummyTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    [Fact]
    public async Task Dashboard_CalculatesTotalsBalanceAndCharts_ForSelectedMonthAndYear()
    {
        var (context, connection) = CreateSqliteInMemoryContext();
        await using var _ = connection;
        await using var __ = context;

        context.Transactions.AddRange(
            new Transaction { Title = "Lương T5", Amount = 15_000_000m, Type = TransactionType.Income, Category = "Lương", TransactionDate = new DateTime(2026, 5, 1) },
            new Transaction { Title = "Thưởng T5", Amount = 2_000_000m, Type = TransactionType.Income, Category = "Thưởng", TransactionDate = new DateTime(2026, 5, 10) },
            new Transaction { Title = "Ăn uống", Amount = 3_000_000m, Type = TransactionType.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 5, 12) },
            new Transaction { Title = "Chi khác", Amount = 500_000m, Type = TransactionType.Expense, Category = null, TransactionDate = new DateTime(2026, 5, 15) },
            // Tháng khác trong cùng năm
            new Transaction { Title = "Lương T4", Amount = 10_000_000m, Type = TransactionType.Income, Category = "Lương", TransactionDate = new DateTime(2026, 4, 1) }
        );
        await context.SaveChangesAsync();

        var controller = new HomeController(context);
        var result = await controller.Index(5, 2026);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<DashboardViewModel>(viewResult.Model);

        Assert.Equal(5, model.SelectedMonth);
        Assert.Equal(2026, model.SelectedYear);
        Assert.Equal(17_000_000m, model.TotalIncome);
        Assert.Equal(3_500_000m, model.TotalExpense);
        Assert.Equal(13_500_000m, model.Balance);
        Assert.Equal(4, model.TransactionCount);

        // Kiểm tra biểu đồ cột 12 tháng (index 3 = tháng 4, index 4 = tháng 5)
        Assert.Equal(12, model.MonthlyIncome.Count);
        Assert.Equal(10_000_000m, model.MonthlyIncome[3]);
        Assert.Equal(17_000_000m, model.MonthlyIncome[4]);
        Assert.Equal(3_500_000m, model.MonthlyExpense[4]);

        // Kiểm tra doughnut cơ cấu chi theo Category
        Assert.Equal(new[] { "Ăn uống", "Chưa phân loại" }, model.ExpenseCategoryLabels);
        Assert.Equal(new[] { 3_000_000m, 500_000m }, model.ExpenseCategoryAmounts);
    }

    [Fact]
    public async Task Dashboard_EmptyMonth_ReturnsZeroTotalsAndEmptyCategoryChart()
    {
        var (context, connection) = CreateSqliteInMemoryContext();
        await using var _ = connection;
        await using var __ = context;

        var controller = new HomeController(context);
        var result = await controller.Index(1, 2026);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<DashboardViewModel>(viewResult.Model);

        Assert.Equal(0m, model.TotalIncome);
        Assert.Equal(0m, model.TotalExpense);
        Assert.Equal(0m, model.Balance);
        Assert.Equal(0, model.TransactionCount);
        Assert.Empty(model.ExpenseCategoryLabels);
        Assert.Empty(model.ExpenseCategoryAmounts);
    }

    [Theory]
    [InlineData("", 1000, TransactionType.Expense, false)]
    [InlineData("Mua sắm", 0, TransactionType.Expense, false)]
    [InlineData("Mua sắm", -500, TransactionType.Expense, false)]
    [InlineData("Mua sắm", 1000, (TransactionType)999, false)]
    [InlineData("Mua sắm", 1000, TransactionType.Expense, true)]
    public void Transaction_Validation_ChecksRequiredAndRanges(string title, decimal amount, TransactionType type, bool expectedValid)
    {
        var tx = new Transaction
        {
            Title = title,
            Amount = amount,
            Type = type,
            TransactionDate = new DateTime(2026, 5, 1)
        };

        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(tx, new ValidationContext(tx), validationResults, validateAllProperties: true);

        Assert.Equal(expectedValid, isValid);
    }

    [Fact]
    public async Task TransactionsController_CreateEditDelete_WorksWithSqlite()
    {
        var (context, connection) = CreateSqliteInMemoryContext();
        await using var _ = connection;
        await using var __ = context;

        var controller = new TransactionsController(context)
        {
            TempData = CreateTempData()
        };

        // Create
        var newTx = new Transaction
        {
            Title = "Cà phê",
            Amount = 45_000m,
            Type = TransactionType.Expense,
            Category = "Ăn uống",
            TransactionDate = new DateTime(2026, 5, 20)
        };
        var createResult = await controller.Create(newTx);
        Assert.IsType<RedirectToActionResult>(createResult);
        Assert.Equal(1, await context.Transactions.CountAsync());

        // Edit
        var saved = await context.Transactions.FirstAsync();
        saved.Amount = 55_000m;
        var editResult = await controller.Edit(saved.Id, saved);
        Assert.IsType<RedirectToActionResult>(editResult);
        Assert.Equal(55_000m, (await context.Transactions.FirstAsync()).Amount);

        // Delete
        var deleteResult = await controller.DeleteConfirmed(saved.Id);
        Assert.IsType<RedirectToActionResult>(deleteResult);
        Assert.Equal(0, await context.Transactions.CountAsync());
    }

    [Fact]
    public async Task TransactionsController_Index_FiltersSortsAndPaginatesInDatabase()
    {
        var (context, connection) = CreateSqliteInMemoryContext();
        await using var _ = connection;
        await using var __ = context;

        context.Transactions.AddRange(
            new Transaction { Title = "Cà phê sáng", Amount = 35_000m, Type = TransactionType.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 5, 1) },
            new Transaction { Title = "Cơm trưa", Amount = 55_000m, Type = TransactionType.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 5, 3) },
            new Transaction { Title = "Cà phê chiều", Amount = 45_000m, Type = TransactionType.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 5, 2) },
            new Transaction { Title = "Lương tháng 5", Amount = 15_000_000m, Type = TransactionType.Income, Category = "Lương", TransactionDate = new DateTime(2026, 5, 5) },
            new Transaction { Title = "Đổ xăng", Amount = 120_000m, Type = TransactionType.Expense, Category = "Di chuyển", TransactionDate = new DateTime(2026, 5, 4) }
        );
        await context.SaveChangesAsync();

        var controller = new TransactionsController(context);

        // Lọc kết hợp: Expense + Category "Ăn uống" + MinAmount 40,000 + SortBy amount_desc
        var filter = new TransactionListViewModel
        {
            Type = TransactionType.Expense,
            Category = "Ăn uống",
            MinAmount = 40_000m,
            SortBy = "amount_desc",
            Page = 1,
            PageSize = 1
        };

        var result = await controller.Index(filter);
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<TransactionListViewModel>(viewResult.Model);

        Assert.Equal(2, model.TotalItems);
        Assert.Equal(2, model.TotalPages);
        Assert.Single(model.Transactions);
        Assert.Equal("Cơm trưa", model.Transactions[0].Title);
        Assert.Equal(100_000m, model.TotalExpense);
        Assert.Equal(0m, model.TotalIncome);
    }
}
