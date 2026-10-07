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

        public IActionResult Index(int? semesterId)
        {
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;

            if (batchId == 0)
            {
                TempData["Info"] = "Please select a batch first.";
            }

            // All semesters for tabs and modals
            var allSemesters = _context.Semesters.Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();
            ViewBag.AllSemesters = allSemesters;

            if (!semesterId.HasValue && allSemesters.Any())
            {
                semesterId = allSemesters.First().Id; // Default to first semester on initial load
            }
            
            ViewBag.ActiveSemesterId = semesterId == 0 ? (int?)null : semesterId;

            var allocationsQuery = _context.InstructorAllocations
                .Where(x => x.BatchId == batchId && !x.IsDeleted);

            if (semesterId != 0 && semesterId.HasValue)
            {
                allocationsQuery = allocationsQuery.Where(x => x.SemesterId == semesterId.Value);
            }

            var allocations = allocationsQuery
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .Include(a => a.Section)
                .Include(a => a.User)
                .OrderBy(a => a.Subject != null ? a.Subject.Name : "")
                .ToList();

            // Data for Create Modal
            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
            ViewBag.Semesters = new SelectList(allSemesters, "Id", "Name");
            
            var employees = _context.Employees
                .Where(x => !x.IsDeleted)
                .Select(s => new
                {
                    s.Id,
                    FullName = s.FirstName + " " + (s.MiddleName ?? "") + " " + (s.LastName ?? "")
                }).ToList();
            ViewBag.Instructors = new SelectList(employees, "Id", "FullName");
            
            if (batch != null)
            {
                ViewBag.Sections = new SelectList(_context.BatchSections.Where(x => x.BatchId == batchId && !x.IsDeleted), "Id", "Section");
                ViewBag.Subjects = new SelectList(_context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && !x.IsDeleted), "Id", "Name");
            }
            else
            {
                ViewBag.Sections = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.Subjects = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            return View(allocations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromModal(InstructorAllocation model)
        {
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;

            if (batchId == 0) return Json(new { success = false, message = "No batch selected. Please refresh the page." });

            model.BatchId = batchId;
            model.ActionBy = _currentUser.GetActionBy();
            model.AllocatedDate = DateTime.Now;
            model.IsActive = true;
            model.IsDeleted = false;

            // Remove Batch and User from validation as they are navigation properties
            ModelState.Remove("Batch");
            ModelState.Remove("User");
            ModelState.Remove("Section");
            ModelState.Remove("Semester");
            ModelState.Remove("Subject");
            ModelState.Remove("ActionByNavigation");

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return Json(new { success = false, message = "Validation failed: " + errors });
            }

            if (IsAllocationExist(batchId, model.SectionId, model.SubjectId, model.SemesterId))
            {
                return Json(new { success = false, message = "This instructor is already allocated for this subject, section, and semester!" });
            }

            try
            {
                _context.InstructorAllocations.Add(model);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Instructor allocated successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Database error: " + ex.Message });
            }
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
            && x.IsActive
            && !x.IsDeleted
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
            && x.IsActive
            && !x.IsDeleted
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplaceInstructor(int allocationId, int newInstructorId, string reason)
        {
            var oldAllocation = await _context.InstructorAllocations.FindAsync(allocationId);
            if (oldAllocation == null) return Json(new { success = false, message = "Original allocation not found." });

            if (!oldAllocation.IsActive) return Json(new { success = false, message = "Allocation is already inactive." });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Deactivate old allocation
                oldAllocation.IsActive = false;
                _context.Update(oldAllocation);

                // 2. Create new allocation
                var newAllocation = new InstructorAllocation
                {
                    BatchId = oldAllocation.BatchId,
                    SectionId = oldAllocation.SectionId,
                    SubjectId = oldAllocation.SubjectId,
                    SemesterId = oldAllocation.SemesterId,
                    UserId = newInstructorId,
                    AllocatedDate = DateTime.Now,
                    ActionBy = _currentUser.GetActionBy(),
                    IsActive = true,
                    IsDeleted = false
                };

                _context.InstructorAllocations.Add(newAllocation);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Instructor replaced successfully. History preserved via active/inactive status." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public ActionResult ToggleStatus(int id, bool setActive)
        {
            var allocation = _context.InstructorAllocations.Find(id);
            if (allocation == null) return RedirectToAction(nameof(Index));

            allocation.IsActive = setActive;
            _context.SaveChanges();

            TempData["Success"] = "Status updated.";
            return RedirectToAction("Index", new { semesterId = allocation.SemesterId });
        }



        [HttpPost]
        public async Task<IActionResult> DuplicateToSemester(int id, int targetSemesterId)
        {
            var original = await _context.InstructorAllocations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (original == null) return Json(new { success = false, message = "Allocation not found." });

            if (IsAllocationExist(original.BatchId, original.SectionId, original.SubjectId, targetSemesterId))
            {
                return Json(new { success = false, message = "This allocation already exists in the target semester!" });
            }

            var duplicate = new InstructorAllocation
            {
                BatchId = original.BatchId,
                SectionId = original.SectionId,
                SubjectId = original.SubjectId,
                UserId = original.UserId,
                SemesterId = targetSemesterId,
                AllocatedDate = DateTime.Now,
                ActionBy = _currentUser.GetActionBy(),
                IsActive = true,
                IsDeleted = false
            };

            try
            {
                _context.InstructorAllocations.Add(duplicate);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Allocation successfully copied to the target semester." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Database error: " + ex.Message });
            }
        }



    }
}
