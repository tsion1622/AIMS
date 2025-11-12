using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AIMS.Controllers
{
    public class AllocationsController(AIMSContext context, Configurations config) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly Configurations _config = config;

        private int? CurrentUserId => HttpContext.Session.GetInt32("ActionBy");

        private IActionResult SessionExpired()
        {
            TempData["Error"] = "Session expired. Please log in again.";
            return RedirectToAction("Login", "Account");
        }

        // ============================
        // Helper: Search & Sort
        // ============================
        private IQueryable<InstructorAllocation> SearchAndSort(IQueryable<InstructorAllocation> query, string search, string sortOrder)
        {
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToUpper();
                query = query.Where(a =>
                    a.Batch.AcademicYear.Name.ToUpper().Contains(search) ||
                    //a.BatchSection.Section.ToUpper().Contains(search) ||
                    a.Subject.Name.ToUpper().Contains(search) 
                    //a.Employee.FirstName.ToUpper().Contains(search) ||
                    //a.Employee.LastName.ToUpper().Contains(search) ||
                    //a.Employee.MiddleName.ToUpper().Contains(search)
                );
            }

            query = sortOrder switch
            {
                "AllocatedDate_desc" => query.OrderByDescending(a => a.AllocatedDate),
                "Batch_desc" => query.OrderByDescending(a => a.BatchId),
                //"BatchSection_desc" => query.OrderByDescending(a => a.BatchSectionId),
                "Subject_desc" => query.OrderByDescending(a => a.SubjectId),
                _ => query.OrderBy(a => a.Id)
            };

            return query;
        }

        // ============================
        // Helper: Pagination
        // ============================
        private async Task<(IQueryable<InstructorAllocation>, int)> PaginateAsync(IQueryable<InstructorAllocation> query, int page, int pageSize)
        {
            int totalCount = await query.CountAsync();
            query = query.Skip((page - 1) * pageSize).Take(pageSize);
            return (query, totalCount);
        }

        // ============================
        // Active Allocations
        // ============================
        public async Task<IActionResult> Active(string sortOrder, string search, int? page, int? pageSize)
        {
            if (CurrentUserId == null)
                return SessionExpired();

            int currentPage = page ?? 1;
            int limit = pageSize ?? 5;

            var query = _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Batch).ThenInclude(b => b.AdmissionType)
                .Include(a => a.Batch).ThenInclude(b => b.Branch)
                .Include(a => a.Batch).ThenInclude(b => b.BatchSections)
                .Include(a => a.User)
                .Include(a => a.ActionByNavigation)
                .Include(a => a.Section)
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .Include(a => a.Assessments)
                .Where(a => a.UserId == CurrentUserId && !a.IsDeleted)
                .AsQueryable();

            // 🔍 Search by subject name, section, or semester
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.Subject.Name.Contains(search) ||
                    a.Section.Section.Contains(search) ||
                    a.Semester.Name.Contains(search));
            }

            // 🔃 Sorting (optional)
            query = sortOrder switch
            {
                "subject_desc" => query.OrderByDescending(a => a.Subject.Name),
                "date" => query.OrderBy(a => a.AllocatedDate),
                "date_desc" => query.OrderByDescending(a => a.AllocatedDate),
                _ => query.OrderBy(a => a.Subject.Name)
            };

            // 📄 Pagination
            var totalCount = await query.CountAsync();
            var list = await query.Skip((currentPage - 1) * limit).Take(limit).ToListAsync();

            // 🔧 Pass data to ViewBag for UI
            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.CurrentPage = currentPage;
            ViewBag.PageSize = limit;
            ViewBag.TotalCount = totalCount;

            _config.changeMenuType((int)menuTypes.General);
            return View(list);
        }


        // ============================
        // Submitted Allocations
        // ============================
        public async Task<IActionResult> Submitted(string sortOrder, string search, int? page, int? pageSize)
        {
            if (CurrentUserId == null)
                return SessionExpired();

            int currentPage = page ?? 1;
            int limit = pageSize ?? 10;

            // Step 1: Base query with filtering first (no Include yet)
            var baseQuery = _context.InstructorAllocations
                .Where(a => a.UserId == CurrentUserId && !a.IsDeleted)
                .Where(a => a.GradeSubmissions.Any(x => x.ApprovalStatusId == 1 && !x.IsDeleted));

            // Step 2: Add Includes AFTER filtering
            var query = baseQuery
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Batch).ThenInclude(b => b.AdmissionType)
                .Include(a => a.Batch).ThenInclude(b => b.Branch)
                .Include(a => a.Batch).ThenInclude(b => b.BatchSections)
                .Include(a => a.User)
                .Include(a => a.ActionByNavigation)
                .Include(a => a.Subject)
                .AsQueryable();

            query = SearchAndSort(query, search, sortOrder);

            // Step 4: Apply pagination
            var (pagedQuery, totalCount) = await PaginateAsync(query, currentPage, limit);

            // Step 5: Prepare data for view
            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.CurrentPage = currentPage;
            ViewBag.PageSize = limit;
            ViewBag.TotalCount = totalCount;

            // Optional: Adjust your menu type
            _config.changeMenuType((int)menuTypes.General);

            // Step 6: Return paginated result
            return View(await pagedQuery.ToListAsync());
        }

        // ============================
        // Approved Allocations
        // ============================
        public async Task<IActionResult> Approved(string sortOrder, string search, int? page, int? pageSize)
        {
            if (CurrentUserId == null) return SessionExpired();

            int currentPage = page ?? 1;
            int limit = pageSize ?? 10;

            var query = _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch)
                        .ThenInclude(b => b.GradeLevel)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.AdmissionType)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.Branch)
                .Include(a=> a.GradeSubmissions)
                .Include(a => a.Batch).ThenInclude(a => a.BatchSections)
                .Include(a => a.User)
                .Include(a => a.ActionByNavigation)
                .Include(a => a.Subject)
                .Where(a => a.UserId == CurrentUserId && a.GradeSubmissions.Any(x => x.ApprovalStatusId == 2 && !x.IsDeleted) && !a.IsDeleted)
                .AsQueryable();

            query = SearchAndSort(query, search, sortOrder);
            var (pagedQuery, totalCount) = await PaginateAsync(query, currentPage, limit);

            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.CurrentPage = currentPage;
            ViewBag.PageSize = limit;
            ViewBag.TotalCount = totalCount;
            _config.changeMenuType((int)menuTypes.General);
            return View(await pagedQuery.ToListAsync());
        }

        // ============================
        // Rejected Allocations
        // ============================
        public async Task<IActionResult> Rejected(string sortOrder, string search, int? page, int? pageSize)
        {
            if (CurrentUserId == null) return SessionExpired();

            int currentPage = page ?? 1;
            int limit = pageSize ?? 10;

            var query = _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch)
                        .ThenInclude(b => b.GradeLevel)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.AdmissionType)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.Branch)
                .Include(a => a.GradeSubmissions)
                .Include(a => a.Batch).ThenInclude(a => a.BatchSections)
                .Include(a => a.User)
                .Include(a => a.ActionByNavigation)
                .Include(a => a.Subject)
                .Where(a => a.UserId == CurrentUserId && a.GradeSubmissions.Any(x => x.ApprovalStatusId == 3 && !x.IsDeleted) && !a.IsDeleted)
                .AsQueryable();

            query = SearchAndSort(query, search, sortOrder);
            var (pagedQuery, totalCount) = await PaginateAsync(query, currentPage, limit);

            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.CurrentPage = currentPage;
            ViewBag.PageSize = limit;
            ViewBag.TotalCount = totalCount;
            _config.changeMenuType((int)menuTypes.General);
            return View(await pagedQuery.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var instructorAllocation = await _context.InstructorAllocations
                .Include(a => a.Subject)
                .Include(a=>a.Batch).ThenInclude(a => a.BatchSections)
                .Include(a => a.Batch)
                        .ThenInclude(b => b.AcademicYear)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.GradeLevel)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.AdmissionType)
                    .Include(a => a.Batch)
                        .ThenInclude(b => b.Branch)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (instructorAllocation == null)
                return NotFound();

            HttpContext.Session.SetInt32("InstructorAllocationId", id.Value);

            _config.changeMenuType((int)menuTypes.Allocation, id.ToString(), "Course Title", "", "Code");
            return View(instructorAllocation);
        }


        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BatchId,SectionId,SubjectId,UserId,AllocatedDate,ActionBy,IsActive,IsDeleted")] InstructorAllocation model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Instructor allocation saved successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "An error occurred while saving. Please check your input.";
            PopulateDropdowns(model);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction(nameof(Index));
            }

            var model = await _context.InstructorAllocations.FindAsync(id);
            if (model == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(model);
            return View(model);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BatchId,SectionId,SubjectId,UserId,AllocatedDate,ActionBy,IsActive,IsDeleted")] InstructorAllocation model)
        {
            if (id != model.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Instructor allocation updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.InstructorAllocations.Any(e => e.Id == model.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction(nameof(Index));
                    }
                    throw;
                }
            }

            TempData["Error"] = "An error occurred while saving.";
            PopulateDropdowns(model);
            return View(model);
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction(nameof(Index));
            }

            var model = await _context.InstructorAllocations
                .Include(i => i.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (model == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.InstructorAllocations.FindAsync(id);
            if (model != null)
            {
                model.IsDeleted = true;
                model.IsActive = false;
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Instructor allocation deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Export()
        {
            var table = new DataTable("InstructorAllocations");
            table.Columns.AddRange(new[]
            {
                new DataColumn("BatchId"), new DataColumn("SectionId"), new DataColumn("SubjectId"),
                new DataColumn("UserId"), new DataColumn("AllocatedDate"), new DataColumn("ActionBy"),
                new DataColumn("IsActive"), new DataColumn("IsDeleted")
            });

            var allocations = await _context.InstructorAllocations
                .Where(b => !b.IsDeleted)
                .ToListAsync();

            foreach (var a in allocations)
            {
                table.Rows.Add(a.BatchId, a.SectionId, a.SubjectId, a.UserId, a.AllocatedDate, a.ActionBy, a.IsActive, a.IsDeleted);
            }

            using var wb = new XLWorkbook();
            wb.Worksheets.Add(table, "InstructorAllocations");
            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            var content = stream.ToArray();

            return File(content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "InstructorAllocations.xlsx");
        }

       
        private void PopulateDropdowns(InstructorAllocation? model = null)
        {
            ViewBag.BatchId = new SelectList(_context.Batches.Where(b => !b.IsDeleted && b.IsActive), "Id", "Id", model?.BatchId);
            ViewBag.SectionId = new SelectList(_context.BatchSections.Where(b => !b.IsDeleted && b.IsActive), "Id", "Section", model?.SectionId);
            ViewBag.SubjectId = new SelectList(_context.Subjects.Where(s => !s.IsDeleted && s.IsActive), "Id", "Name", model?.SubjectId);
            ViewBag.UserId = new SelectList(_context.Employees.Where(e => !e.IsDeleted && e.IsActive), "Id", "RecordNumber", model?.UserId);
            ViewBag.ActionBy = new SelectList(_context.Employees.Where(e => !e.IsDeleted && e.IsActive), "Id", "RecordNumber", model?.ActionBy);
        }

        public async Task<IActionResult> Submission(int? id)
        {
            int? instructorId = CurrentUserId;
            if (instructorId == null) return SessionExpired();

            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;

            if (allocationId == 0)
            {
                allocationId = await _context.InstructorAllocations
                    .Where(a => a.UserId == instructorId && a.IsActive && !a.IsDeleted)
                    .Select(a => a.Id)
                    .FirstOrDefaultAsync();
            }

            if (allocationId == 0)
            {
                TempData["Error"] = "No active allocation found.";
                return RedirectToAction("Active");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .Include(a => a.Batch)
                    .ThenInclude(b => b.StudentBatches)
                        .ThenInclude(sb => sb.Student)
                .FirstOrDefaultAsync(a => a.Id == allocationId);

            if (allocation == null) return NotFound();

           
            var assessmentTypes = await _context.Assessments
                .Where(a => a.AssessmentTypeId == allocationId && !a.IsDeleted)
                .OrderBy(a => a.Id)
                .ToListAsync();

          
            var existingGrades = await _context.StudentGrades
                .Where(g => g.SubjectId == allocation.SubjectId
                         && g.SemesterId == allocation.SemesterId
                         && g.StudentBatch.BatchId == allocation.BatchId
                         && !g.IsDeleted)
                .ToListAsync();

            ViewBag.AssessmentTypes = assessmentTypes;
            ViewBag.ExistingGrades = existingGrades;

            return View(allocation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submission(int allocationId, Dictionary<int, Dictionary<int, double>> marks)
        {
           
            if (marks == null || !marks.Any())
            {
                TempData["Error"] = "No grades provided!";
                return RedirectToAction(nameof(Submission), new { id = allocationId });
            }

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch)
                    .ThenInclude(b => b.StudentBatches)
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .FirstOrDefaultAsync(a => a.Id == allocationId);

            if (allocation == null) return NotFound();

            int actionBy = CurrentUserId ?? 0;
            var now = DateTime.Now;

            foreach (var studentEntry in marks)
            {
                int studentBatchId = studentEntry.Key;
                foreach (var assessmentEntry in studentEntry.Value)
                {
                    int assessmentId = assessmentEntry.Key; 
                    double mark = assessmentEntry.Value;

                   
                    var existingGrade = await _context.StudentGrades
                        .FirstOrDefaultAsync(g => g.StudentBatchId == studentBatchId
                                                  && g.SubjectId == allocation.SubjectId
                                                  && g.SemesterId == allocation.SemesterId
                                                  && !g.IsDeleted);

                    if (existingGrade != null)
                    {
                        existingGrade.Mark = mark; 
                        existingGrade.CreatedDate = now;
                        existingGrade.ActionBy = actionBy;
                        _context.Update(existingGrade);
                    }
                    else
                    {
                        _context.Add(new StudentGrade
                        {
                            StudentBatchId = studentBatchId,
                            SubjectId = allocation.SubjectId,
                            SemesterId = allocation.SemesterId,
                            Mark = mark,
                            CreatedDate = now,
                            ActionBy = actionBy,
                            IsActive = true,
                            IsDeleted = false
                        });
                    }
                }
            }

          _context.Add(new GradeSubmission
            {
                InstructionAllocationId = allocationId,
                SubmittedBy = actionBy,
                SubmissionDate = now,
                ApprovalStatusId = 1,
                IsActive = true,
                IsDeleted = false
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Grades submitted successfully!";
            return RedirectToAction(nameof(Submission), new { id = allocationId });
        }

    
    }
}


   
