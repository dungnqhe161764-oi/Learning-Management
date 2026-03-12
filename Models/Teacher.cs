using System.ComponentModel.DataAnnotations;

namespace PRN222_Project_G5.Models;

public partial class Teacher
{
    [Key]
    public int TeacherId { get; set; }

    [Required(ErrorMessage = "Tên giáo viên là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên giáo viên không được vượt quá 100 ký tự")]
    [Display(Name = "Tên giáo viên")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Tuổi là bắt buộc")]
    [Range(22, 65, ErrorMessage = "Tuổi giáo viên phải từ 22 đến 65")]
    [Display(Name = "Tuổi")]
    public int? Age { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
