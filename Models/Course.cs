using System;
using System.Collections.Generic;

namespace PRN222_Project_G5.Models;

using System.ComponentModel.DataAnnotations;

public partial class Course
{
    [Key]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Tên khóa học là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên khóa học không được vượt quá 100 ký tự")]
    [Display(Name = "Tên khóa học")]
    public string Course1 { get; set; } = null!;

    [StringLength(50, ErrorMessage = "Thời lượng không được vượt quá 50 ký tự")]
    [Display(Name = "Thời lượng")]
    public string? Duration { get; set; }

    [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày bắt đầu")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "Ngày kết thúc là bắt buộc")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày kết thúc")]
    [CompareDate("StartDate", ErrorMessage = "Ngày kết thúc phải sau ngày bắt đầu")]
    public DateOnly? EndDate { get; set; }

    [Display(Name = "Giáo viên phụ trách")]
    public int? TeacherId { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Teacher? Teacher { get; set; }
}

