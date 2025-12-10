using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ========================
        // Template Method: Index
        // ========================
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin" && role != "Lecturer" && role != "Student")
                return Forbid();

            return View(GetCourses());
        }

        private List<Course> GetCourses()
        {
            // Step: load Courses kèm Department
            return _context.Courses.Include(c => c.Department).ToList();
        }

        // ========================
        // Template Method: Create
        // ========================
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            PopulateDepartmentsDropdown();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            if (TryAddCourse(course))
                return RedirectToAction(nameof(Index));

            // Nếu lỗi, load lại dropdown
            PopulateDepartmentsDropdown(course.DepartmentId);
            return View(course);
        }

        private bool TryAddCourse(Course course)
        {
            try
            {
                _context.Courses.Add(course);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void PopulateDepartmentsDropdown(object selectedId = null)
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", selectedId);
        }

        // ========================
        // Template Method: Edit
        // ========================
        public async Task<IActionResult> Edit(int? id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();
            if (id == null) return NotFound();

            var course = await FindCourseAsync(id.Value);
            if (course == null) return NotFound();

            PopulateDepartmentsDropdown(course.DepartmentId);
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();
            if (id != course.Id) return NotFound();

            if (await TryUpdateCourse(course))
                return RedirectToAction(nameof(Index));

            PopulateDepartmentsDropdown(course.DepartmentId);
            return View(course);
        }

        private async Task<Course?> FindCourseAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        private async Task<bool> TryUpdateCourse(Course course)
        {
            try
            {
                _context.Update(course);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Courses.Any(e => e.Id == course.Id)) return false;
                throw;
            }
            catch
            {
                return false;
            }
        }

        // ========================
        // Template Method: Delete
        // ========================
        public async Task<IActionResult> Delete(int? id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();
            if (id == null) return NotFound();

            var course = await FindCourseWithDepartmentAsync(id.Value);
            if (course == null) return NotFound();

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await DeleteCourseAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<Course?> FindCourseWithDepartmentAsync(int id)
        {
            return await _context.Courses.Include(c => c.Department).FirstOrDefaultAsync(c => c.Id == id);
        }

        private async Task DeleteCourseAsync(int id)
        {
            var course = await FindCourseAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }
    }
}
