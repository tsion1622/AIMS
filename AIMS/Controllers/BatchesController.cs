using AIMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class BatchesController(AIMSContext context) : Controller
    {
        private readonly AIMSContext _context = context;

        [HttpPost]
        public IActionResult GetBatches()
        {
            var batches = _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.AdmissionType)
                .Include(b => b.Branch)
                .Include(b => b.GradeLevel)
                .Include(b => b.Steam)
                  
                .Where(x => x.IsDeleted == false)
                .Select(s => new
                {
                    s.Id,
                    Branch = s.Branch.Name,
                    Steam = s.Steam.Name,
                    GradeLevel = s.GradeLevel.Name,
                    AcademicYear = s.AcademicYear.Name,
                    AdmissionType = s.AdmissionType.Name,
                    s.NumberOfSections,
                    IsActive = s.IsActive ? "Active" : "Inactive"
                });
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
                var returnData = (from manudata in batches select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m => m.AcademicYear.Contains(searchValue));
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

        // GET: Batches

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
            //var aIMSContext = _context.Batches.Include(b => b.AcademicYear).Include(b => b.AdmissionType).Include(b => b.Branch).Include(b => b.GradeLevel).Include(b => b.Steam);
            //return View(await aIMSContext.ToListAsync());
        //}


        // GET: Batches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Batches == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var batch = await _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.AdmissionType)
                .Include(b => b.Branch)
                .Include(b => b.GradeLevel)
                .Include(b => b.Steam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (batch == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(batch);
        }

        // GET: Batches/Create
        public IActionResult Create()
        {
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["BranchId"] = new SelectList(_context.Branches  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["SteamId"] = new SelectList(_context.Streams  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BranchId,SteamId,GradeLevelId,AcademicYearId,AdmissionTypeId,NumberOfSections,IsActive")] Batch batch)
        {
            if (ModelState.IsValid)
            {
                _context.Add(batch);
                await _context.SaveChangesAsync();
                TempData["Success"] = "batch saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving batch. Please review your input.";
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears .Where(x=>x.IsDeleted==false), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes .Where(x=>x.IsDeleted==false), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches .Where(x=>x.IsDeleted==false), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels .Where(x=>x.IsDeleted==false), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams .Where(x=>x.IsDeleted==false), "Id", "Name", batch.SteamId);
            return View(batch);
        }

        // GET: Batches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Batches == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var batch = await _context.Batches.FindAsync(id);
            if (batch == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.SteamId);
            return View(batch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BranchId,SteamId,GradeLevelId,AcademicYearId,AdmissionTypeId,NumberOfSections,IsActive")] Batch batch)
        {
            if (id != batch.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(batch);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BatchExists(batch.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "batch saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving batch. Please review your input.";
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams  .Where(x=>x.IsDeleted==false), "Id", "Name", batch.SteamId);
            return View(batch);
        }

        // GET: Batches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Batches == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var batch = await _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.AdmissionType)
                .Include(b => b.Branch)
                .Include(b => b.GradeLevel)
                .Include(b => b.Steam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (batch == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(batch);
        }

        // POST: Batches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Batches == null)
            {
                return Problem("Entity set 'AIMSContext.Batches'  is null.");
            }
            var batch = await _context.Batches.FindAsync(id);
            if (batch != null)
            {
                 batch.IsDeleted = true;
                _context.Update(batch);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BatchExists(int id)
        {
          return _context.Batches.Any(e => e.Id == id);
        }
    }
}
