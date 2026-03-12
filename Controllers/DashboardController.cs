using Microsoft.AspNetCore.Mvc;
using PRN222_Project_G5.Models;
using PRN222_Project_G5.ViewModels;
using System;
using System.Linq;

namespace PRN222_Project_G5.Controllers
{
    public class DashboardController : Controller
    {
        private readonly Prn222ProjectG5Context _context;

        public DashboardController(Prn222ProjectG5Context context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var viewModel = new DashboardViewModel
            {
                // Thống kê số lượng tổng
                TotalStudents = _context.Students.Count(),
                TotalCourses = _context.Courses.Count(),
                TotalTeachers = _context.Teachers.Count(),
                TotalEnrollments = _context.Enrollments.Count(),

                // Thống kê các khóa học được đăng ký nhiều nhất (TOP 5)
                TopCourses = _context.Enrollments
                    .GroupBy(e => e.CourseId)
                    .Select(g => new { CourseId = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .Join(_context.Courses,
                          enrollment => enrollment.CourseId,
                          course => course.CourseId,
                          (enrollment, course) => new { course.Course1, enrollment.Count })
                    .ToDictionary(x => x.Course1, x => x.Count),

                // KHẮC PHỤC LỖI TẠI ĐÂY
                StudentsPerMonth = _context.Enrollments
                    // Đảm bảo chỉ lấy các bản ghi có EnrollDate
                    .Where(e => e.EnrollDate.HasValue)
                    .GroupBy(e => new { e.EnrollDate.Value.Year, e.EnrollDate.Value.Month })
                    .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                    .AsEnumerable() // Chuyển sang xử lý trong bộ nhớ
                    .OrderBy(x => new DateTime(x.Year, x.Month, 1)) // Sắp xếp theo ngày tháng
                    .ToDictionary(x => $"{x.Month}/{x.Year}", x => x.Count)
            };
            return View(viewModel);
        }
    }
}