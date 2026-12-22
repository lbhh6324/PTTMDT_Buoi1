using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLChiTieu.Models;

public enum TransactionType
{
    [Display(Name = "Thu (Income)")]
    Income = 1,

    [Display(Name = "Chi (Expense)")]
    Expense = 2
}

public class Transaction
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề giao dịch.")]
    [StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số tiền.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Số tiền")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại giao dịch.")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Loại giao dịch không hợp lệ.")]
    [Display(Name = "Loại")]
    public TransactionType Type { get; set; }

    [StringLength(100, ErrorMessage = "Danh mục tối đa 100 ký tự.")]
    [Display(Name = "Danh mục")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày giao dịch.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày giao dịch")]
    public DateTime TransactionDate { get; set; } = DateTime.Today;

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }
}
