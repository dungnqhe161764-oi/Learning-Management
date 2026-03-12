using System.ComponentModel.DataAnnotations;

namespace PRN222_Project_G5.Models
{
    public class EnrollDateValidation : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var date = value as DateOnly?;

            if (date.HasValue && date.Value > DateOnly.FromDateTime(DateTime.Now))
            {
                return new ValidationResult(ErrorMessage ?? "Ngày đăng ký không hợp lệ");
            }

            return ValidationResult.Success;
        }
    }
}
