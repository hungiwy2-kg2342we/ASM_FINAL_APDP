using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context; // DI sẵn có
        }

        // GET: Department
        public async Task<IActionResult> Index()
        {
            return View(await _context.Departments.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Department department)
        {
            if (!ModelState.IsValid) return View(department);

            await AddDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var department = await FindDepartmentAsync(id.Value);
            if (department == null) return NotFound();
            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Department department)
        {
            if (id != department.Id) return NotFound();
            if (!ModelState.IsValid) return View(department);

            await UpdateDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var department = await FindDepartmentAsync(id.Value);
            if (department == null) return NotFound();
            return View(department);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await DeleteDepartmentAsync(id);
            return RedirectToAction(nameof(Index));
        }


        private async Task<Department?> FindDepartmentAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.Lecturers)
                .Include(d => d.Students)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        private async Task AddDepartmentAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
        }

        private async Task UpdateDepartmentAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }

        private async Task DeleteDepartmentAsync(int id)
        {
            var department = await FindDepartmentAsync(id);
            if (department == null) return;

            if (department.Students != null && department.Students.Any())
                _context.Students.RemoveRange(department.Students);

            if (department.Lecturers != null && department.Lecturers.Any())
                _context.Lecturers.RemoveRange(department.Lecturers);

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
        }
    }
}
