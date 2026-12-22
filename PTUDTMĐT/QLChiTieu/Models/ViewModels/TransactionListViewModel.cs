namespace QLChiTieu.Models.ViewModels;

public class TransactionListViewModel
{
    public string? Search { get; set; }
    public TransactionType? Type { get; set; }
    public string? Category { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public string SortBy { get; set; } = "date_desc";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalItems / PageSize) : 1;

    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }

    public List<string> AvailableCategories { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
}
