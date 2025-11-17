using AIMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class InstructorAllocationsController(AIMSContext context) : Controller
    {
        private readonly AIMSContext _context = context;

        public IActionResult Index()
        {
            var allocations = _context.InstructorAllocations
                   .Include(x => x.Batch).ThenInclude(b => b.AcademicYear)
                   .Include(x => x.Batch).ThenInclude(b => b.AdmissionType)
                   .Include(x => x.Section)
                   .Include(x => x.Semester)
                   .Include(x => x.Subject)
                   .Include(x => x.User)
                   .Include(x => x.ActionByNavigation)
                   .Where(x => x.IsDeleted == false);
            return View(allocations);
        }

        [HttpPost]
        public IActionResult GetInstructorAllocations()
        {
            try
            {
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();
                var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();
                int pageSize = !string.IsNullOrEmpty(length) ? Convert.ToInt32(length) : 10;
                int skip = !string.IsNullOrEmpty(start) ? Convert.ToInt32(start) : 0;

                var query = context.InstructorAllocations
                    .Include(x => x.Batch).ThenInclude(b => b.AcademicYear)
                    .Include(x => x.Batch).ThenInclude(b => b.AdmissionType)
                    .Include(x => x.Section)
                    .Include(x => x.Semester)
                    .Include(x => x.Subject)
                    .Include(x => x.User)
                    .Include(x => x.ActionByNavigation)
                    .Where(x => x.IsDeleted == false)
                    .ToList();

                var dataList = query.Select(s => new
                {
                    s.Id,
                    AllocatedDate = s.AllocatedDate.ToString("yyyy-MM-dd"),
                    s.IsActive,
                    Batch = (s.Batch?.AcademicYear?.Name ?? "") + " " + (s.Batch?.AdmissionType?.Name ?? ""),
                    Section = s.Section?.Section ?? "",
                    Semester = s.Semester?.Name ?? "",
                    Subject = s.Subject?.Name ?? "",
                    User = (s.User?.FirstName ?? "") + " " + (s.User?.LastName ?? ""),
                    ActionByNavigation = (s.ActionByNavigation?.FirstName ?? "") + " " + (s.ActionByNavigation?.LastName ?? "")
                }).AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchValue))
                {
                    dataList = dataList.Where(s =>
                        s.User.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        s.Subject.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        s.Semester.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        s.Section.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        s.Batch.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                        s.ActionByNavigation.Contains(searchValue, StringComparison.OrdinalIgnoreCase)
                    );
                }

                var recordsTotal = dataList.Count();
                var data = dataList.Skip(skip).Take(pageSize).ToList();

                return Ok(new { draw, recordsFiltered = recordsTotal, recordsTotal, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var allocations = context.InstructorAllocations
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .Include(a => a.Batch).ThenInclude(b => b.BatchSections)
                .Include(a => a.User)
                .Where(a => !a.IsDeleted)
                .AsEnumerable() 
                .OrderBy(a => a.Subject?.Name ?? string.Empty)
                .ThenBy(a => a.Semester?.Name ?? string.Empty)
                .ThenBy(a => a.Batch?.BatchSections.FirstOrDefault()?.Section ?? string.Empty)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = context.InstructorAllocations.Count(a => !a.IsDeleted);

            return View(allocations);
        }

        //public async Task<IActionResult> Index()
        //{
        //var aIMSContext = _context.InstructorAllocations.Include(i => i.ActionByNavigation).Include(i => i.Batch).Include(i => i.Section).Include(i => i.Semester).Include(i => i.Subject).Include(i => i.User);
        //return View(await aIMSContext.ToListAsync());
        //}


        // GET: InstructorAllocations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var instructorAllocation = await _context.InstructorAllocations
                .Include(i => i.ActionByNavigation)
                .Include(i => i.Batch)
                .Include(i => i.Section)
                .Include(i => i.Semester)
                .Include(i => i.Subject)
                .Include(i => i.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (instructorAllocation == null)
            {
                TempData["Error"] = "The information you're looking for was not found!"; return RedirectToAction("Index");
            }

            return View(instructorAllocation);
        }

        public IActionResult Create()
        {
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            ViewData["BatchId"] = new SelectList(_context.Batches  .Where(x=>x.IsDeleted==false), "Id", "Id");
            ViewData["SectionId"] = new SelectList(_context.BatchSections  .Where(x=>x.IsDeleted==false), "Id", "Section");
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["UserId"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BatchId,SectionId,SubjectId,UserId,SemesterId,AllocatedDate,ActionBy,IsActive")] InstructorAllocation instructorAllocation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(instructorAllocation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "instructorAllocation saved successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "An error occurred while saving instructorAllocation. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", instructorAllocation.ActionBy);
            ViewData["BatchId"] = new SelectList(_context.Batches .Where(x=>x.IsDeleted==false), "Id", "Id", instructorAllocation.BatchId);
            ViewData["SectionId"] = new SelectList(_context.BatchSections .Where(x=>x.IsDeleted==false), "Id", "Section", instructorAllocation.SectionId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters .Where(x=>x.IsDeleted==false), "Id", "Name", instructorAllocation.SemesterId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects .Where(x=>x.IsDeleted==false), "Id", "Name", instructorAllocation.SubjectId);
            ViewData["UserId"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", instructorAllocation.UserId);
            return View(instructorAllocation);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.InstructorAllocations == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var instructorAllocation = await _context.InstructorAllocations.FindAsync(id);
            if (instructorAllocation == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", instructorAllocation.ActionBy);
            ViewData["BatchId"] = new SelectList(_context.Batches  .Where(x=>x.IsDeleted==false), "Id", "Id", instructorAllocation.BatchId);
            ViewData["SectionId"] = new SelectList(_context.BatchSections  .Where(x=>x.IsDeleted==false), "Id", "Section", instructorAllocation.SectionId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name", instructorAllocation.SemesterId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.IsDeleted==false), "Id", "Name", instructorAllocation.SubjectId);
            ViewData["UserId"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", instructorAllocation.UserId);
            return View(instructorAllocation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BatchId,SectionId,SubjectId,UserId,SemesterId,AllocatedDate,ActionBy,IsActive")] InstructorAllocation instructorAllocation)
        {
            if (id != instructorAllocation.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(instructorAllocation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InstructorAllocationExists(instructorAllocation.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "instructorAllocation saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occurred while saving instructorAllocation. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", instructorAllocation.ActionBy);
            ViewData["BatchId"] = new SelectList(_context.Batches  .Where(x=>x.IsDeleted==false), "Id", "Id", instructorAllocation.BatchId);
            ViewData["SectionId"] = new SelectList(_context.BatchSections  .Where(x=>x.IsDeleted==false), "Id", "Section", instructorAllocation.SectionId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name", instructorAllocation.SemesterId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.IsDeleted==false), "Id", "Name", instructorAllocation.SubjectId);
            ViewData["UserId"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", instructorAllocation.UserId);
            return View(instructorAllocation);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.InstructorAllocations == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var instructorAllocation = await _context.InstructorAllocations
                .Include(i => i.ActionByNavigation)
                .Include(i => i.Batch)
                .Include(i => i.Section)
                .Include(i => i.Semester)
                .Include(i => i.Subject)
                .Include(i => i.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (instructorAllocation == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(instructorAllocation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.InstructorAllocations == null)
            {
                return Problem("Entity set 'AIMS_context.InstructorAllocations'  is null.");
            }
            var instructorAllocation = await _context.InstructorAllocations.FindAsync(id);
            if (instructorAllocation != null)
            {
                 instructorAllocation.IsDeleted = true;
                _context.Update(instructorAllocation);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InstructorAllocationExists(int id)
        {
          return _context.InstructorAllocations.Any(e => e.Id == id);
        }
    }
}
