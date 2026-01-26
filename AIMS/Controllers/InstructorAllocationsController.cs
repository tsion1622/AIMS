using AIMS.Models;
using AIMS.Utilities;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class InstructorAllocationsController(AIMSContext context , HttpContextAccessor httpContext,CurrentUser currentUser) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext = httpContext;
        private readonly CurrentUser _currentUser = currentUser;
        //public IActionResult Index()
        //{
        //    var allocations = _context.InstructorAllocations
        //           .Include(x => x.Batch).ThenInclude(b => b.AcademicYear)
        //           .Include(x => x.Batch).ThenInclude(b => b.AdmissionType)
        //           .Include(x => x.Section)
        //           .Include(x => x.Semester)
        //           .Include(x => x.Subject)
        //           .Include(x => x.User)
        //           .Include(x => x.ActionByNavigation)
        //           .Where(x => x.IsDeleted == false);

        //    return View(allocations);
        //}

        //[HttpPost]
        //public IActionResult GetInstructorAllocations()
        //{
        //    try
        //    {
        //        var draw = Request.Form["draw"].FirstOrDefault();
        //        var start = Request.Form["start"].FirstOrDefault();
        //        var length = Request.Form["length"].FirstOrDefault();
        //        var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
        //        var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
        //        var searchValue = Request.Form["search[value]"].FirstOrDefault();
        //        int pageSize = !string.IsNullOrEmpty(length) ? Convert.ToInt32(length) : 10;
        //        int skip = !string.IsNullOrEmpty(start) ? Convert.ToInt32(start) : 0;

        //        var query = context.InstructorAllocations
        //            .Include(x => x.Batch).ThenInclude(b => b.AcademicYear)
        //            .Include(x => x.Batch).ThenInclude(b => b.AdmissionType)
        //            .Include(x => x.Section)
        //            .Include(x => x.Semester)
        //            .Include(x => x.Subject)
        //            .Include(x => x.User)
        //            .Include(x => x.ActionByNavigation)
        //            .Where(x => x.IsDeleted == false)
        //            .ToList();

        //        var dataList = query.Select(s => new
        //        {
        //            s.Id,
        //            AllocatedDate = s.AllocatedDate.ToString("yyyy-MM-dd"),
        //            s.IsActive,
        //            Batch = (s.Batch?.AcademicYear?.Name ?? "") + " " + (s.Batch?.AdmissionType?.Name ?? ""),
        //            Section = s.Section?.Section ?? "",
        //            Semester = s.Semester?.Name ?? "",
        //            Subject = s.Subject?.Name ?? "",
        //            User = (s.User?.FirstName ?? "") + " " + (s.User?.LastName ?? ""),
        //            ActionByNavigation = (s.ActionByNavigation?.FirstName ?? "") + " " + (s.ActionByNavigation?.LastName ?? "")
        //        }).AsQueryable();

        //        if (!string.IsNullOrWhiteSpace(searchValue))
        //        {
        //            dataList = dataList.Where(s =>
        //                s.User.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
        //                s.Subject.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
        //                s.Semester.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
        //                s.Section.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
        //                s.Batch.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
        //                s.ActionByNavigation.Contains(searchValue, StringComparison.OrdinalIgnoreCase)
        //            );
        //        }

        //        var recordsTotal = dataList.Count();
        //        var data = dataList.Skip(skip).Take(pageSize).ToList();

        //        return Ok(new { draw, recordsFiltered = recordsTotal, recordsTotal, data });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, ex.ToString());
        //    }
        //}

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;

            var allocations = _context.InstructorAllocations
               
                .Where(x=>x.BatchId==batchId)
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
            ViewBag.TotalRecords = _context.InstructorAllocations.Count(a => !a.IsDeleted);

            return View(allocations);
        }
        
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
            var _session = _httpContext.HttpContext.Session;
            int? batchId = _session.GetInt32("BatchId") ;
            if (batchId == null)
            {
                TempData["Error"] = "Allocation Already exist!";
                return RedirectToAction(nameof(Index));
            }
            var batch = _context.Batches.FirstOrDefault(x=>x.Id==batchId);
           
            ViewData["SectionId"] = new SelectList(_context.BatchSections  .Where(x=> x.BatchId== batchId && x.IsDeleted==false ), "Id", "Section");
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.GradeLevelId== batch.GradeLevelId && x.IsDeleted==false), "Id", "Name");
            ViewData["UserId"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BatchId,SectionId,SubjectId,UserId,SemesterId,AllocatedDate,ActionBy,IsActive")] InstructorAllocation instructorAllocation)
        {
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;
            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);

            instructorAllocation.BatchId = batchId;
            instructorAllocation.ActionBy= _currentUser.GetActionBy();
            instructorAllocation.AllocatedDate= DateTime.Now;
            if (ModelState.IsValid)
            {
                if(!IsAllocationExist(
                    batchId,
                    instructorAllocation.SectionId,
                    instructorAllocation.SubjectId,
                    instructorAllocation.SemesterId
                    ))
                {
                    _context.Add(instructorAllocation);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "instructorAllocation saved successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Allocation Already exist!";
                    return RedirectToAction(nameof(Index));
                }
              
            }

            TempData["Error"] = "An error occurred while saving instructorAllocation. Please review your input.";

            var employees = _context.Employees
                .Where(x => x.IsDeleted == false)
                .Select(s => new
                {
                    s.Id,
                    FullName = $"{s.FirstName} {s.MiddleName} {s.LastName}"
                });
            ViewData["UserId"] = new SelectList(employees, "Id", "FullName", instructorAllocation.UserId);
            ViewData["SectionId"] = new SelectList(_context.BatchSections.Where(x => x.BatchId == batchId && x.IsDeleted == false), "Id", "Section", instructorAllocation.SectionId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters.Where(x => x.IsDeleted == false), "Id", "Name", instructorAllocation.SemesterId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && x.IsDeleted == false), "Id", "Name", instructorAllocation.SubjectId);
           
           
            return View(instructorAllocation);
        }

        public async Task<IActionResult> Edit(int? id)

        {
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;
            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);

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
            var employees = _context.Employees
                 .Where(x => x.IsDeleted == false)
                 .Select(s => new
                 {
                     s.Id,
                     FullName = $"{s.FirstName} {s.MiddleName} {s.LastName}"
                 });
            ViewData["UserId"] = new SelectList(employees, "Id", "FullName", instructorAllocation.UserId);
            ViewData["SectionId"] = new SelectList(_context.BatchSections.Where(x => x.BatchId == batchId && x.IsDeleted == false), "Id", "Section", instructorAllocation.SectionId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters.Where(x => x.IsDeleted == false), "Id", "Name", instructorAllocation.SemesterId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && x.IsDeleted == false), "Id", "Name", instructorAllocation.SubjectId);

            return View(instructorAllocation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BatchId,SectionId,SubjectId,UserId,SemesterId,AllocatedDate,ActionBy,IsActive")] InstructorAllocation instructorAllocation)
        {
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;
            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);

            if (id != instructorAllocation.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (!IsAllocationExist(
                        instructorAllocation.Id,
                   batchId,
                   instructorAllocation.SectionId,
                   instructorAllocation.SubjectId,
                   instructorAllocation.SemesterId
                   ))
                    {
                        _context.Update(instructorAllocation);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        TempData["Error"] = "Allocation Already exist!";
                        return RedirectToAction(nameof(Index));
                    }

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
            var employees = _context.Employees
                 .Where(x => x.IsDeleted == false)
                 .Select(s => new
                 {
                     s.Id,
                     FullName = $"{s.FirstName} {s.MiddleName} {s.LastName}"
                 });
            ViewData["UserId"] = new SelectList(employees, "Id", "FullName", instructorAllocation.UserId);
            ViewData["SectionId"] = new SelectList(_context.BatchSections.Where(x => x.BatchId == batchId && x.IsDeleted == false), "Id", "Section", instructorAllocation.SectionId);
            ViewData["SemesterId"] = new SelectList(_context.Semesters.Where(x => x.IsDeleted == false), "Id", "Name", instructorAllocation.SemesterId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && x.IsDeleted == false), "Id", "Name", instructorAllocation.SubjectId);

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

        private bool IsAllocationExist(int BatchId, int SectionId, int SubjectId, int SemesterId)
        {
            return _context.InstructorAllocations.Any(x =>
            x.BatchId == BatchId 
            && x.SectionId == SectionId
            && x.SubjectId == SubjectId
            && x.SemesterId==SemesterId
            );
        }
        private bool IsAllocationExist(int Id,int BatchId, int SectionId, int SubjectId, int SemesterId)
        {
            return _context.InstructorAllocations.Any(x =>
            x.Id != Id
            && x.BatchId == BatchId
            && x.SectionId == SectionId
            && x.SubjectId == SubjectId
            && x.SemesterId == SemesterId
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleStatus(int id, bool setActive)
        {
            var allocation = _context.InstructorAllocations.Find(id);
            if (allocation == null) return RedirectToAction(nameof(Index));

            allocation.IsActive = setActive;
            _context.SaveChanges();

            TempData["Success"] = "Status updated.";
            return RedirectToAction("Index");
        }



    }
}
