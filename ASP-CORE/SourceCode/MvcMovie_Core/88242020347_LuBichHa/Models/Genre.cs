using System.ComponentModel.DataAnnotations;

namespace _88242020347_LuBichHa.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Thể loại phim")]
    [Required(ErrorMessage = "Vui lòng nhập tên thể loại phim")]
    [StringLength(200)]
    public string Name { get; set; }

    public virtual IList<Movie> Movies { get; set; }
}