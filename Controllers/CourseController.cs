using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRN222_Project_G5.Models;
using X.PagedList;
using X.PagedList.Extensions;


namespace PRN222_Project_G5.Controllers
{
    public class CourseController : Controller
    {

        private readonly Prn222ProjectG5Context db;

        public CourseController(Prn222ProjectG5Context context)
        {
            db = context;
        }

        // GET: CourseController
        //public ActionResult Index(String search)
        //{
        //    var courses = db.Courses.ToList();

        //    if(!string.IsNullOrEmpty(search))
        //    {
        //        courses = db.Courses
        //            .Where(c => c.Course1.Contains(search))
        //            .ToList();
        //    }
        //    ViewData["CurrentFilter"] = search;
        //    return View(courses);
        //}

        public ActionResult Index(string search, int? teacherId, int page = 1)
        {
            int pageSize = 5; // 5 dòng mỗi trang

            var courses = db.Courses
                            .Include(c => c.Teacher)
                            .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                courses = courses.Where(c => c.Course1.Contains(search));
            }

            if (teacherId.HasValue && teacherId.Value > 0)
            {
                courses = courses.Where(c => c.TeacherId == teacherId.Value);
            }

            ViewBag.TeacherId = new SelectList(db.Teachers, "TeacherId", "Name", teacherId);
            ViewData["CurrentFilter"] = search;

            // Trả về phân trang
            return View(courses.OrderBy(c => c.CourseId).ToPagedList(page, pageSize));
        }




        // GET: CourseController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CourseController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CourseController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Course course)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var exists = db.Courses.Any(s => s.Course1 == course.Course1);
                    if (exists)
                    {
                        ModelState.AddModelError("Course1", "Môn học đã tồn tại trong hệ thống");
                        return View(course);
                    }

                    db.Courses.Add(course);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "✅ Thêm khóa học thành công!";
                    return RedirectToAction(nameof(Index));
                }
                return View(course);
            }
            catch (Exception)
            {
                return View(course);
            }
        }


        // GET: CourseController/Edit/5
        public ActionResult Edit(int id)
        {
            var course = db.Courses.Find(id);
            return View(course);
        }

        // POST: CourseController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Course course)
        {
            try
            {
                if (id != course.CourseId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {

                    var exists = db.Courses.Any(s => s.Course1 == course.Course1 && s.CourseId != course.CourseId);
                    if (exists)
                    {
                        ModelState.AddModelError("Course1", "Môn học đã tồn tại trong hệ thống");
                        return View(course);
                    }

                    db.Update(course);   
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "✅ Sửa khóa học thành công!";
                    return RedirectToAction(nameof(Index));
                }
                return View(course);
            }
            catch (Exception)
            {
                return View(course);
            }
        }

        // GET: CourseController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: CourseController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var course = db.Courses
                           .Include(c => c.Enrollments) // load Enrollments liên quan
                           .FirstOrDefault(c => c.CourseId == id);

            if (course != null)
            {
                // Xóa các enrollment trước
                if (course.Enrollments.Any())
                {
                    db.Enrollments.RemoveRange(course.Enrollments);
                }

                // Sau đó xóa course
                db.Courses.Remove(course);
                db.SaveChanges();
                TempData["SuccessMessage"] = "✅ Xóa khóa học thành công!";
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Teacher_Allocation()
        {
            ViewBag.TeacherId = new SelectList(db.Teachers, "TeacherId", "Name");
            ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Teacher_Allocation(int TeacherId, int CourseId, bool confirm = false)
        {
            var course = db.Courses
                           .Include(c => c.Teacher)
                           .FirstOrDefault(c => c.CourseId == CourseId);

            if (course == null)
            {
                return NotFound();
            }

            if (course.TeacherId != null && !confirm)
            {
                TempData["TeacherId"] = TeacherId;
                TempData["CourseId"] = CourseId;

                ViewBag.TeacherId = new SelectList(db.Teachers, "TeacherId", "Name", TeacherId);
                ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1", CourseId);

                ViewBag.Warning = $"⚠️ Khóa học này đã có giáo viên đảm nhiệm: {course.Teacher?.Name}. Bạn có muốn thay đổi không?";
                return View(course);
            }

            course.TeacherId = TeacherId;
            db.Update(course);
            db.SaveChanges();

            return RedirectToAction("Index");
        }



    }
}
