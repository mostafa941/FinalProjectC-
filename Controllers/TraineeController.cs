using ITISystem.Data;
using ITISystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TraineeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Trainee
        public async Task<IActionResult> Index()
        {
            var trainees = await _context.Trainees
                .Include(t => t.Department)
                .ToListAsync();
            return View(trainees);
        }

        // GET: Trainee/Upsert
        public async Task<IActionResult> Upsert(int? id)
        {
            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");

            if (id == null || id == 0)
            {
                return View(new Trainee());
            }

            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null)
                return NotFound();

            return View(trainee);
        }

        // POST: Trainee/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                if (trainee.Id == 0)
                {
                    _context.Trainees.Add(trainee);
                }
                else
                {
                    _context.Trainees.Update(trainee);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", trainee.Dept_Id);
            return View(trainee);
        }

        // POST: Trainee/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee != null)
            {
                _context.Trainees.Remove(trainee);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
