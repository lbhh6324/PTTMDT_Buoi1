namespace QLChiTieu.Models.ViewModels;

public class DashboardViewModel
{
    public int SelectedMonth { get; set; }
    public int SelectedYear { get; set; }
    public List<int> AvailableYears { get; set; } = new();

    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
    public int TransactionCount { get; set; }

    // Dữ liệu biểu đồ cột thu/chi theo 12 tháng của năm được chọn
    public List<string> MonthLabels { get; set; } = new();
    public List<decimal> MonthlyIncome { get; set; } = new();
    public List<decimal> MonthlyExpense { get; set; } = new();

    // Dữ liệu biểu đồ doughnut cơ cấu chi theo Category trong tháng được chọn
    public List<string> ExpenseCategoryLabels { get; set; } = new();
    public List<decimal> ExpenseCategoryAmounts { get; set; } = new();
}
