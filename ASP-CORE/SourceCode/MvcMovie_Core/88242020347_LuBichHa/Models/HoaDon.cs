using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _88242020347_LuBichHa.Models;

public class HoaDon
{
    [Key]
    public int ID { get; set; }

    public string UserID { get; set; }

    [Display(Name = "Họ tên người nhận")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
    public string TenKhachHang { get; set; }

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    public string SoDienThoai { get; set; }

    [Display(Name = "Địa chỉ giao hàng")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    public string DiaChi { get; set; }

    [Display(Name = "Ngày đặt hàng")]
    public DateTime NgayDat { get; set; } = DateTime.Now;

    [Display(Name = "Tổng tiền (VNĐ)")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTien { get; set; }

    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "Chờ xác nhận";

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
}