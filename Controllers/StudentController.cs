using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN222_Project_G5.Models;

namespace PRN222_Project_G5.Controllers
{
    public class StudentController : Controller
    {


        private readonly Prn222ProjectG5Context db;

        public StudentController(Prn222ProjectG5Context context)
        {
            db = context;
        }

        // GET: StudentController
        public ActionResult Index(String search)
        {
            var students = db.Students.ToList();
            if (!string.IsNullOrEmpty(search))
            {
                students = db.Students
                    .Where(s => s.StudentName.Contains(search) || s.Phone.Contains(search))
                    .ToList();
            }

            ViewData["CurrentFilter"] = search;
            return View(students);
        }

        // GET: StudentController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: StudentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: StudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var exists = db.Students.Any(s => s.Phone == student.Phone);
                    if (exists)
                    {
                        ModelState.AddModelError("Phone", "Số điện thoại đã được sử dụng trong hệ thống");
                        return View(student);
                    }

                    db.Students.Add(student);
                    db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }

                return View(student);
            }
            catch (Exception ex)
            {
                return View(student);
            }

        }

        // GET: StudentController/Edit/5
        public ActionResult Edit(int id)
        {
            var student = db.Students.Find(id);
            return View(student);
        }

        // POST: Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Student student)
        {
            try
            {
                if (id != student.StudentId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    var exists = db.Students.Any(s => s.Phone == student.Phone && s.StudentId != student.StudentId);
                    if (exists)
                    {
                        ModelState.AddModelError("Phone", "Số điện thoại đã được sử dụng trong hệ thống");
                        return View(student);
                    }

                    db.Update(student);
                    db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }

                return View(student);
            }
            catch (Exception)
            {
                return View(student);
            }
        }


        // GET: Student/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    var student = db.Students.Find(id);
        //    if (student == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(student);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var student = db.Students
                            .Include(s => s.Enrollments) // load luôn Enrollments
                            .FirstOrDefault(s => s.StudentId == id);

            if (student != null)
            {
                // Xóa hết các Enrollment trước
                if (student.Enrollments.Any())
                {
                    db.Enrollments.RemoveRange(student.Enrollments);
                }

                // Sau đó xóa Student
                db.Students.Remove(student);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
