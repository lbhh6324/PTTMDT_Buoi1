using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _88242020347_LuBichHa.Models;

public class ChiTietHoaDon
{
    [Key]
    public int ID { get; set; }

    [ForeignKey("HoaDon")]
    public int HoaDonID { get; set; }
    public virtual HoaDon HoaDon { get; set; }

    [ForeignKey("Movie")]
    public int MovieID { get; set; }
    public virtual Movie Movie { get; set; }

    [Display(Name = "Số lượng")]
    public int SoLuong { get; set; }

    [Display(Name = "Đơn giá (VNĐ)")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal DonGia { get; set; }
}