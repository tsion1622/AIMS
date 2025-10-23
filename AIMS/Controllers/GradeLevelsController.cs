using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Data;
using AIMS.Models;

namespace AIMS.Controllers
{
    public class GradeLevelsController : Controller
    {
        private readonly AIMSContext _context;
        public GradeLevelsController(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetGradeLevels()
        {
            var gradeLevels = _context.GradeLevels
                .Include(g => g.PreviousGradeLevel)
                .Where(x => x.IsDeleted == false)
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    PreviousGradeLevel = g.PreviousGradeLevel != null ? g.PreviousGradeLevel.Name : "",
                    g.IsActive
                })
                ;

            try
            {
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();
                var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();
                int pageSize = length != null ? Convert.ToInt32(length) : 0;
                int skip = start != null ? Convert.ToInt32(start) : 0;
                int recordsTotal = 0;
                var returnData = (from manudata in gradeLevels select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m => m.Name.Contains(searchValue));
                }
                recordsTotal = returnData.Count();
                var data = returnData.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { draw, recordsFiltered = recordsTotal, recordsTotal, data };
                return Ok(jsonData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: GradeLevels

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
            //var aIMSContext = _context.GradeLevels.Include(g => g.PreviousGradeLevel);
            //return View(await aIMSContext.ToListAsync());
        //}


        // GET: GradeLevels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.GradeLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var gradeLevel = await _context.GradeLevels
                .Include(g => g.PreviousGradeLevel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gradeLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(gradeLevel);
        }

        // GET: GradeLevels/Create
        public IActionResult Create()
        {
            ViewData["PreviousGradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,PreviousGradeLevelId,IsActive")] GradeLevel gradeLevel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gradeLevel);
                await _context.SaveChangesAsync();
                TempData["Success"] = "gradeLevel saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving gradeLevel. Please review your input.";
            ViewData["PreviousGradeLevelId"] = new SelectList(_context.GradeLevels .Where(x=>x.IsDeleted==false), "Id", "Name", gradeLevel.PreviousGradeLevelId);
            return View(gradeLevel);
        }

        // GET: GradeLevels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.GradeLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var gradeLevel = await _context.GradeLevels.FindAsync(id);
            if (gradeLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["PreviousGradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name", gradeLevel.PreviousGradeLevelId);
            return View(gradeLevel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,PreviousGradeLevelId,IsActive")] GradeLevel gradeLevel)
        {
            if (id != gradeLevel.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gradeLevel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GradeLevelExists(gradeLevel.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "gradeLevel saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving gradeLevel. Please review your input.";
            ViewData["PreviousGradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name", gradeLevel.PreviousGradeLevelId);
            return View(gradeLevel);
        }

        // GET: GradeLevels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.GradeLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var gradeLevel = await _context.GradeLevels
                .Include(g => g.PreviousGradeLevel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gradeLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(gradeLevel);
        }

        // POST: GradeLevels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.GradeLevels == null)
            {
                return Problem("Entity set 'AIMSContext.GradeLevels'  is null.");
            }
            var gradeLevel = await _context.GradeLevels.FindAsync(id);
            if (gradeLevel != null)
            {
                 gradeLevel.IsDeleted = true;
                _context.Update(gradeLevel);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GradeLevelExists(int id)
        {
          return _context.GradeLevels.Any(e => e.Id == id);
        }
    }
}
