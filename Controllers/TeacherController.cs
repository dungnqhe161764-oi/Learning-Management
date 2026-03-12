using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRN222_Project_G5.Models;

namespace PRN222_Project_G5.Controllers
{
    public class TeacherController : Controller
    {
        private readonly Prn222ProjectG5Context db;

        public TeacherController(Prn222ProjectG5Context context)
        {
            db = context;
        }
        // GET: TeacherController
        public ActionResult Index(string search)
        {
            var teachers = db.Teachers.Include(t => t.Courses).ToList();


            if (!string.IsNullOrEmpty(search))
            {
                teachers = db.Teachers
                    .Include(t => t.Courses)
                    .Where(t => t.Name.Contains(search)
                        || t.Courses.Any(c => c.Course1.Contains(search)))
                    .ToList();
            }
            ViewData["CurrentFilter"] = search;
            return View(teachers);
        }

        // GET: TeacherController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TeacherController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TeacherController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Teacher teacher)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Teachers.Add(teacher);
                    db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                return View(teacher);
            }
            catch (Exception)
            {
                return View(teacher);
            }
        }

        // GET: TeacherController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.CourseId = new SelectList(db.Courses, "CourseId", "Course1");
            var teacher = db.Teachers.Find(id);
            return View(teacher);
        }

        // POST: TeacherController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Teacher teacher)
        {
            try
            {
                if (id != teacher.TeacherId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    db.Update(teacher);
                    db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                return View(teacher);
            }
            catch (Exception)
            {
                return View(teacher);
            }
        }

        // GET: TeacherController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: TeacherController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var teacher = db.Teachers
                            .Include(t => t.Courses)
                            .FirstOrDefault(t => t.TeacherId == id);

            if (teacher != null)
            {
                // Gỡ liên kết thay vì xóa Course
                foreach (var course in teacher.Courses)
                {
                    course.TeacherId = null;
                }

                db.Teachers.Remove(teacher);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
