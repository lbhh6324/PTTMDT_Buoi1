using System.ComponentModel.DataAnnotations;
using _88242020347_LuBichHa.Data;

namespace _88242020347_LuBichHa.Validation;

public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null || !int.TryParse(value.ToString(), out int genreID))
        {
            return new ValidationResult(ErrorMessage ?? "Dòng lens không hợp lệ");
        }
        var _context = (ApplicationDbContext)validationContext
            .GetService(typeof(ApplicationDbContext));
        if (_context.Genres.Any(x => x.ID == genreID))
        {
            return ValidationResult.Success;
        }
        return new ValidationResult(ErrorMessage ?? "Dòng lens không tồn tại");
    }
}