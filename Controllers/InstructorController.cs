using ITISystem.Data;
using ITISystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Controllers
{
    public class InstructorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InstructorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Instructor
        public async Task<IActionResult> Index()
        {
            var instructors = await _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Course)
                .ToListAsync();
            return View(instructors);
        }

        // GET: Instructor/Detail/5
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
                return NotFound();

            var instructor = await _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Course)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound();

            return View(instructor);
        }

        // GET: Instructor/Upsert (Create)
        // GET: Instructor/Upsert/5 (Edit)
        public async Task<IActionResult> Upsert(int? id)
        {
            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");
            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "Name");

            if (id == null || id == 0)
            {
                // Create
                return View(new Instructor());
            }

            // Edit
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
                return NotFound();

            return View(instructor);
        }

        // POST: Instructor/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                if (instructor.Id == 0)
                {
                    _context.Instructors.Add(instructor);
                }
                else
                {
                    _context.Instructors.Update(instructor);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", instructor.Dept_Id);
            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "Name", instructor.Crs_Id);
            return View(instructor);
        }

        // POST: Instructor/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
