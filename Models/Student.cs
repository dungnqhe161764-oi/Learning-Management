using System.ComponentModel.DataAnnotations;

namespace PRN222_Project_G5.Models;

public partial class Student
{
    [Key]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Tên sinh viên là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên sinh viên không được vượt quá 100 ký tự")]
    [Display(Name = "Tên sinh viên")]
    public string StudentName { get; set; } = null!;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.(com|net|org|edu|gov|vn)$",
    ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = null!;


    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = null!;

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
