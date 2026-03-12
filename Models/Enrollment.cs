using System.ComponentModel.DataAnnotations;

namespace PRN222_Project_G5.Models;

public partial class Enrollment
{
    [Key]
    public int Eid { get; set; }

    [Required(ErrorMessage = "Sinh viên là bắt buộc")]
    [Display(Name = "Sinh viên")]
    public int? StudentId { get; set; }

    [Required(ErrorMessage = "Khóa học là bắt buộc")]
    [Display(Name = "Khóa học")]
    public int? CourseId { get; set; }

    [Required(ErrorMessage = "Ngày đăng ký là bắt buộc")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày đăng ký")]
    [EnrollDateValidation(ErrorMessage = "Ngày đăng ký không được ở tương lai")]
    public DateOnly? EnrollDate { get; set; }

    public virtual Course? Course { get; set; }
    public virtual Student? Student { get; set; }
}
