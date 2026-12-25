using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _88242020347_LuBichHa.Models;

public class ShippingDetail
{
    [Key]
    public int ID { get; set; }

    [ForeignKey("HoaDon")]
    public int? HoaDonID { get; set; }
    public virtual HoaDon HoaDon { get; set; }

    [Display(Name = "Họ và tên người nhận")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    public string ReceiverName { get; set; }

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    public string PhoneNumber { get; set; }

    [Display(Name = "Địa chỉ nhận hàng")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    public string Address { get; set; }

    [Display(Name = "Ghi chú đơn hàng")]
    public string Note { get; set; }
}