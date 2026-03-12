using System.ComponentModel.DataAnnotations;

namespace PRN222_Project_G5.Models
{
    public class CompareDateAttribute : ValidationAttribute
    {
        private readonly string _startDateProperty;

        public CompareDateAttribute(string startDateProperty)
        {
            _startDateProperty = startDateProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var endDate = value as DateOnly?;
            var property = validationContext.ObjectType.GetProperty(_startDateProperty);

            if (property == null)
                return new ValidationResult($"Không tìm thấy thuộc tính {_startDateProperty}");

            var startDate = property.GetValue(validationContext.ObjectInstance) as DateOnly?;

            if (startDate.HasValue && endDate.HasValue && endDate < startDate)
            {
                return new ValidationResult(ErrorMessage ?? "Ngày kết thúc phải sau ngày bắt đầu");
            }

            return ValidationResult.Success;
        }
    }

}
