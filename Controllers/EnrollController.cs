using System;
using System.Linq;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRN222_Project_G5.Models;

namespace PRN222_Project_G5.Controllers
{
    public class EnrollController : Controller
    {
        private readonly Prn222ProjectG5Context db;

        public EnrollController(Prn222ProjectG5Context context)
        {
            db = context;
        }

        // GET: EnrollController
        public ActionResult Index(string search, string sortOrder, DateTime? startDate, DateTime? endDate, int page = 1)
        {
            int pageSize = 5; // Số bản ghi mỗi trang
            var enrolls = db.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c.Teacher)
                .Include(e => e.Student)
                .AsQueryable();

            // Tìm kiếm theo tên học sinh, khóa học hoặc giảng viên
            if (!string.IsNullOrEmpty(search))
            {
                enrolls = enrolls.Where(e => e.Student.StudentName.Contains(search) ||
                                            e.Course.Course1.Contains(search) ||
                                            (e.Course.Teacher != null && e.Course.Teacher.Name.Contains(search)));
            }

            // Tìm kiếm theo khoảng ngày đăng ký
            if (startDate.HasValue)
            {
                enrolls = enrolls.Where(e => e.EnrollDate >= DateOnly.FromDateTime(startDate.Value));
            }
            if (endDate.HasValue)
            {
                enrolls = enrolls.Where(e => e.EnrollDate <= DateOnly.FromDateTime(endDate.Value));
            }

            // Sắp xếp
            ViewData["NameSortParam"] = string.IsNullOrEmpty(sortOrder) || sortOrder == "name_desc" ? "name_asc" : "name_desc";
            ViewData["DateSortParam"] = sortOrder == "date_asc" ? "date_desc" : "date_asc";

            switch (sortOrder)
            {
                case "name_desc":
                    enrolls = enrolls.OrderByDescending(e => e.Student.StudentName);
                    break;
                case "name_asc":
                    enrolls = enrolls.OrderBy(e => e.Student.StudentName);
                    break;
                case "date_desc":
                    enrolls = enrolls.OrderByDescending(e => e.EnrollDate);
                    break;
                case "date_asc":
                    enrolls = enrolls.OrderBy(e => e.EnrollDate);
                    break;
                default:
                    enrolls = enrolls.OrderBy(e => e.Eid);
                    break;
            }

            // Phân trang
            var totalItems = enrolls.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            page = Math.Max(1, Math.Min(page, totalPages));

            var paginatedEnrolls = enrolls
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewData["CurrentFilter"] = search;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = totalPages;

            return View(paginatedEnrolls);
        }

        // GET: EnrollController/Details/5
        public ActionResult Details(int id)
        {
            var enroll = db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Teacher)
                .FirstOrDefault(e => e.Eid == id);
            if (enroll == null)
            {
                return NotFound();
            }
            return View(enroll);
        }

        // GET: EnrollController/Create
        public ActionResult Create()
        {
            ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
            ViewBag.StudentId = new SelectList(db.Students.Select(s => new
            {
                StudentId = s.StudentId,
                Display = s.StudentName + " - " + s.Phone
            }), "StudentId", "Display");
            return View();
        }

        // POST: EnrollController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Enrollment enrollment)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Kiểm tra trùng lặp đăng ký
                    if (db.Enrollments.Any(e => e.StudentId == enrollment.StudentId && e.CourseId == enrollment.CourseId))
                    {
                        ModelState.AddModelError("", "This student is already enrolled in the selected course.");
                        ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
                        ViewBag.StudentId = new SelectList(db.Students.Select(s => new
                        {
                            StudentId = s.StudentId,
                            Display = s.StudentName + " - " + s.Phone
                        }), "StudentId", "Display");
                        return View(enrollment);
                    }

                    db.Enrollments.Add(enrollment);
                    db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
                ViewBag.StudentId = new SelectList(db.Students.Select(s => new
                {
                    StudentId = s.StudentId,
                    Display = s.StudentName + " - " + s.Phone
                }), "StudentId", "Display");
                return View(enrollment);
            }
            catch (Exception)
            {
                ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
                ViewBag.StudentId = new SelectList(db.Students.Select(s => new
                {
                    StudentId = s.StudentId,
                    Display = s.StudentName + " - " + s.Phone
                }), "StudentId", "Display");
                return View(enrollment);
            }
        }

        // GET: EnrollController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
            ViewBag.StudentId = new SelectList(db.Students.Select(s => new
            {
                StudentId = s.StudentId,
                Display = s.StudentName + " - " + s.Phone
            }), "StudentId", "Display");
            var enroll = db.Enrollments.Find(id);
            if (enroll == null)
            {
                return NotFound();
            }
            return View(enroll);
        }

        // POST: EnrollController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Enrollment enrollment)
        {
            try
            {
                if (id != enrollment.Eid)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    // Kiểm tra trùng lặp đăng ký (trừ bản ghi hiện tại)
                    if (db.Enrollments.Any(e => e.StudentId == enrollment.StudentId &&
                                               e.CourseId == enrollment.CourseId &&
                                               e.Eid != enrollment.Eid))
                    {
                        ModelState.AddModelError("", "This student is already enrolled in the selected course.");
                        ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
                        ViewBag.StudentId = new SelectList(db.Students.Select(s => new
                        {
                            StudentId = s.StudentId,
                            Display = s.StudentName + " - " + s.Phone
                        }), "StudentId", "Display");
                        return View(enrollment);
                    }

                    db.Update(enrollment);
                    db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
                ViewBag.StudentId = new SelectList(db.Students.Select(s => new
                {
                    StudentId = s.StudentId,
                    Display = s.StudentName + " - " + s.Phone
                }), "StudentId", "Display");
                return View(enrollment);
            }
            catch (Exception)
            {
                ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
                ViewBag.StudentId = new SelectList(db.Students.Select(s => new
                {
                    StudentId = s.StudentId,
                    Display = s.StudentName + " - " + s.Phone
                }), "StudentId", "Display");
                return View(enrollment);
            }
        }

        // POST: EnrollController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var enroll = db.Enrollments.Find(id);
            if (enroll != null)
            {
                db.Enrollments.Remove(enroll);
                db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }


        public IActionResult ExportToExcel(string search, DateTime? startDate, DateTime? endDate)
        {
            var enrolls = db.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c.Teacher)
                .Include(e => e.Student)
                .AsQueryable();

            // Lọc theo search
            if (!string.IsNullOrEmpty(search))
            {
                enrolls = enrolls.Where(e => e.Student.StudentName.Contains(search) ||
                                            e.Course.Course1.Contains(search) ||
                                            (e.Course.Teacher != null && e.Course.Teacher.Name.Contains(search)));
            }

            // Lọc theo ngày
            if (startDate.HasValue)
            {
                enrolls = enrolls.Where(e => e.EnrollDate >= DateOnly.FromDateTime(startDate.Value));
            }
            if (endDate.HasValue)
            {
                enrolls = enrolls.Where(e => e.EnrollDate <= DateOnly.FromDateTime(endDate.Value));
            }

            var list = enrolls.ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Enrollments");

                // Header
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Student Name";
                worksheet.Cell(1, 3).Value = "Course";
                worksheet.Cell(1, 4).Value = "Teacher";
                worksheet.Cell(1, 5).Value = "Enroll Date";

                // Data
                int row = 2;
                foreach (var e in list)
                {
                    worksheet.Cell(row, 1).Value = e.Eid;
                    worksheet.Cell(row, 2).Value = e.Student?.StudentName;
                    worksheet.Cell(row, 3).Value = e.Course?.Course1;
                    worksheet.Cell(row, 4).Value = e.Course?.Teacher?.Name;
                    worksheet.Cell(row, 5).Value = e.EnrollDate?.ToString("yyyy-MM-dd");
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Enrollments.xlsx");
                }
            }
        }

    }
}