//using AIMS.Models;
//using AIMS.Utilities;
//using ClosedXML.Excel;
//using DocumentFormat.OpenXml.Drawing.Diagrams;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using System.Data;

//namespace AIMS.Controllers
//{
//    public class AllocationsController(AIMSContext context, Configurations config, CurrentUser currentUser) : Controller
//    {
//        private readonly AIMSContext _context = context;
//        private readonly Configurations _config = config;
//        private readonly CurrentUser _currentUser = currentUser;
//        private int CurrentUserId => _currentUser.GetActionBy();


//        private IQueryable<InstructorAllocation> SearchAndSort(IQueryable<InstructorAllocation> query, string search, string sortOrder)
//        {
//            if (!string.IsNullOrEmpty(search))
//            {
//                search = search.ToUpper();
//                query = query.Where(a =>
//                    a.Batch.AcademicYear.Name.ToUpper().Contains(search) ||
//                    a.Subject.Name.ToUpper().Contains(search)

//                );
//            }

//            query = sortOrder switch
//            {
//                "AllocatedDate_desc" => query.OrderByDescending(a => a.AllocatedDate),
//                "Batch_desc" => query.OrderByDescending(a => a.BatchId),
//                "Subject_desc" => query.OrderByDescending(a => a.SubjectId),
//                _ => query.OrderBy(a => a.Id)
//            };

//            return query;
//        }

//        // ============================
//        // Helper: Pagination
//        // ============================
//        private async Task<(IQueryable<InstructorAllocation>, int)> PaginateAsync(IQueryable<InstructorAllocation> query, int page, int pageSize)
//        {
//            int totalCount = await query.CountAsync();
//            query = query.Skip((page - 1) * pageSize).Take(pageSize);
//            return (query, totalCount);
//        }

//        public async Task<IActionResult> Index()
//        {
//            return RedirectToAction("Active");
//        }

//        public async Task<IActionResult> Active(string sortOrder, string search, int? page, int? pageSize)
//        {

//            int currentPage = page ?? 1;
//            int limit = pageSize ?? 5;

//            var query = _context.InstructorAllocations
//                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
//                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
//                .Include(a => a.Batch).ThenInclude(b => b.AdmissionType)
//                .Include(a => a.Batch).ThenInclude(b => b.Branch)
//                .Include(a => a.Batch).ThenInclude(b => b.BatchSections)
//                .Include(a => a.User)
//                .Include(a => a.ActionByNavigation)
//                .Include(a => a.Section)
//                .Include(a => a.Subject)
//                .Include(a => a.Semester)
//                .Include(a => a.Assessments)
//                .Where(a => a.UserId == _currentUser.GetUserId() && a.IsActive && !a.IsDeleted)
//                .AsQueryable();

//            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
//            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

//            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
//            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

//            if (!string.IsNullOrWhiteSpace(search))
//            {
//                query = query.Where(a =>
//                    a.Subject.Name.Contains(search) ||
//                    a.Section.Section.Contains(search) ||
//                    a.Semester.Name.Contains(search));
//            }

//            query = sortOrder switch
//            {
//                "subject_desc" => query.OrderByDescending(a => a.Subject.Name),
//                "date" => query.OrderBy(a => a.AllocatedDate),
//                "date_desc" => query.OrderByDescending(a => a.AllocatedDate),
//                _ => query.OrderBy(a => a.Subject.Name)
//            };

//            var totalCount = await query.CountAsync();
//            var list = await query.Skip((currentPage - 1) * limit).Take(limit).ToListAsync();


//            ViewBag.Search = search;
//            ViewBag.SortOrder = sortOrder;
//            ViewBag.CurrentPage = currentPage;
//            ViewBag.PageSize = limit;
//            ViewBag.TotalCount = totalCount;

//            _config.changeMenuType((int)menuTypes.General);
//            return View(list);
//        }


//        // ============================
//        // Submitted Allocations
//        // ============================
//        public async Task<IActionResult> Submitted(string sortOrder, string search, int? page, int? pageSize)
//        {

//            int currentPage = page ?? 1;
//            int limit = pageSize ?? 10;

//            var baseQuery = _context.InstructorAllocations
//                .Where(a => a.UserId == _currentUser.GetActionBy() && !a.IsDeleted)
//                .Where(a => a.GradeSubmissions.Any(x => x.ApprovalStatusId == 1 && x.IsActive));

//            var query = baseQuery
//                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
//                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
//                .Include(a => a.Batch).ThenInclude(b => b.AdmissionType)
//                .Include(a => a.Batch).ThenInclude(b => b.Branch)
//                .Include(a => a.Batch).ThenInclude(b => b.BatchSections)
//                .Include(a => a.User)
//                .Include(a => a.ActionByNavigation)
//                .Include(a => a.Subject)
//                .AsQueryable();

//            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
//            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

//            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
//            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

//            query = SearchAndSort(query, search, sortOrder);

//            var (pagedQuery, totalCount) = await PaginateAsync(query, currentPage, limit);

//            ViewBag.Search = search;
//            ViewBag.SortOrder = sortOrder;
//            ViewBag.CurrentPage = currentPage;
//            ViewBag.PageSize = limit;
//            ViewBag.TotalCount = totalCount;

//            _config.changeMenuType((int)menuTypes.General);

//            return View(await pagedQuery.ToListAsync());
//        }

//        // ============================
//        // Approved Allocations
//        // ============================
//        public async Task<IActionResult> Approved(string sortOrder, string search, int? page, int? pageSize)
//        {
//            int currentPage = page ?? 1;
//            int limit = pageSize ?? 10;

//            var query = _context.InstructorAllocations
//                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
//                .Include(a => a.Batch)
//                        .ThenInclude(b => b.GradeLevel)
//                    .Include(a => a.Batch)
//                        .ThenInclude(b => b.AdmissionType)
//                    .Include(a => a.Batch)
//                        .ThenInclude(b => b.Branch)
//                .Include(a => a.GradeSubmissions)
//                .Include(a => a.Batch).ThenInclude(a => a.BatchSections)
//                .Include(a => a.User)

//                .Include(a => a.ActionByNavigation)
//                .Include(a => a.Subject)
//                .Where(a => a.UserId == _currentUser.GetActionBy() && a.GradeSubmissions.Any(x => x.ApprovalStatusId == 2 && !x.IsDeleted) && !a.IsDeleted)
//                .AsQueryable();

//            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
//            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

//            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
//            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

//            query = SearchAndSort(query, search, sortOrder);
//            var (pagedQuery, totalCount) = await PaginateAsync(query, currentPage, limit);

//            ViewBag.Search = search;
//            ViewBag.SortOrder = sortOrder;
//            ViewBag.CurrentPage = currentPage;
//            ViewBag.PageSize = limit;
//            ViewBag.TotalCount = totalCount;
//            _config.changeMenuType((int)menuTypes.General);
//            return View(await pagedQuery.ToListAsync());
//        }

//        // ============================
//        // Rejected Allocations
//        // ============================
//        public async Task<IActionResult> Rejected(string sortOrder, string search, int? page, int? pageSize)
//        {

//            int currentPage = page ?? 1;
//            int limit = pageSize ?? 10;

//            var query = _context.InstructorAllocations
//                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
//                .Include(a => a.Batch)
//                        .ThenInclude(b => b.GradeLevel)
//                    .Include(a => a.Batch)
//                        .ThenInclude(b => b.AdmissionType)
//                    .Include(a => a.Batch)
//                        .ThenInclude(b => b.Branch)
//                .Include(a => a.GradeSubmissions)
//                .Include(a => a.Batch).ThenInclude(a => a.BatchSections)
//                .Include(a => a.User)
//                .Include(a => a.ActionByNavigation)
//                .Include(a => a.Subject)
//                .Where(a => a.UserId == _currentUser.GetActionBy() && a.GradeSubmissions.Any(x => x.ApprovalStatusId == 3 && !x.IsDeleted) && !a.IsDeleted)
//                .AsQueryable();

//            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
//            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

//            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
//            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

//            query = SearchAndSort(query, search, sortOrder);
//            var (pagedQuery, totalCount) = await PaginateAsync(query, currentPage, limit);

//            ViewBag.Search = search;
//            ViewBag.SortOrder = sortOrder;
//            ViewBag.CurrentPage = currentPage;
//            ViewBag.PageSize = limit;
//            ViewBag.TotalCount = totalCount;
//            _config.changeMenuType((int)menuTypes.General);
//            return View(await pagedQuery.ToListAsync());
//        }

//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//                return BadRequest();

//            var instructorAllocation = await _context.InstructorAllocations
//                 .Include(a => a.Subject)
//                 .Include(a => a.Batch)
//                     .ThenInclude(b => b.BatchSections)
//                 .Include(a => a.Batch)
//                     .ThenInclude(b => b.AcademicYear)
//                 .Include(a => a.Batch)
//                     .ThenInclude(b => b.GradeLevel)
//                 .Include(a => a.Batch)
//                     .ThenInclude(b => b.AdmissionType)
//                 .Include(a => a.Batch)
//                     .ThenInclude(b => b.Branch)
//                 .Include(a => a.User)
//                 .Include(a => a.ActionByNavigation)
//                 .FirstOrDefaultAsync(a => a.Id == id);

//            if (instructorAllocation == null)
//                return NotFound();

//            HttpContext.Session.SetInt32("InstructorAllocationId", id.Value);

//            _config.changeMenuType((int)menuTypes.Allocation, id.ToString(), "Course Title", "", "Code");
//            return View(instructorAllocation);
//        }
//        public IActionResult Create()
//        {
//            PopulateDropdowns();
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,BatchId,SectionId,SubjectId,UserId,AllocatedDate,ActionBy,IsActive,IsDeleted")] InstructorAllocation model)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(model);
//                await _context.SaveChangesAsync();
//                TempData["Success"] = "Instructor allocation saved successfully.";
//                return RedirectToAction(nameof(Index));
//            }

//            TempData["Error"] = "An error occurred while saving. Please check your input.";
//            PopulateDropdowns(model);
//            return View(model);
//        }

//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                TempData["Error"] = "The information you're looking for was not found!";
//                return RedirectToAction(nameof(Index));
//            }

//            var model = await _context.InstructorAllocations.FindAsync(id);
//            if (model == null)
//            {
//                TempData["Error"] = "The information you're looking for was not found!";
//                return RedirectToAction(nameof(Index));
//            }

//            PopulateDropdowns(model);
//            return View(model);
//        }


//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,BatchId,SemesterId,SectionId,SubjectId,UserId,AllocatedDate,ActionBy,IsActive,IsDeleted")] InstructorAllocation model)
//        {
//            if (id != model.Id)
//            {
//                TempData["Error"] = "The information you're looking for was not found!";
//                return RedirectToAction(nameof(Index));
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    int actionBy = _currentUser.GetActionBy();

//                    model.ActionBy = actionBy;

//                    _context.Update(model);
//                    await _context.SaveChangesAsync();

//                    TempData["Success"] = "Instructor allocation updated successfully.";
//                    return RedirectToAction(nameof(Index));
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.InstructorAllocations.Any(e => e.Id == model.Id))
//                    {
//                        TempData["Error"] = "The information you're looking for was not found!";
//                        return RedirectToAction(nameof(Index));
//                    }
//                    throw;
//                }
//            }

//            TempData["Error"] = "An error occurred while saving.";
//            PopulateDropdowns(model);
//            return View(model);
//        }


//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                TempData["Error"] = "The information you're looking for was not found!";
//                return RedirectToAction(nameof(Index));
//            }

//            var model = await _context.InstructorAllocations
//                .Include(i => i.Subject)
//                .FirstOrDefaultAsync(m => m.Id == id);

//            if (model == null)
//            {
//                TempData["Error"] = "The information you're looking for was not found!";
//                return RedirectToAction(nameof(Index));
//            }

//            return View(model);
//        }

//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var model = await _context.InstructorAllocations.FindAsync(id);
//            if (model != null)
//            {
//                model.IsDeleted = true;
//                model.IsActive = false;
//                _context.Update(model);
//                await _context.SaveChangesAsync();
//                TempData["Success"] = "Instructor allocation deleted successfully.";
//            }
//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Export()
//        {
//            var table = new DataTable("InstructorAllocations");
//            table.Columns.AddRange(new[]
//            {
//                new DataColumn("BatchId"), new DataColumn("SectionId"), new DataColumn("SubjectId"),
//                new DataColumn("UserId"), new DataColumn("AllocatedDate"), new DataColumn("ActionBy"),
//                new DataColumn("IsActive"), new DataColumn("IsDeleted")
//            });

//            var allocations = await _context.InstructorAllocations
//                .Where(b => !b.IsDeleted)
//                .ToListAsync();

//            foreach (var a in allocations)
//            {
//                table.Rows.Add(a.BatchId, a.SectionId, a.SubjectId, a.UserId, a.AllocatedDate, a.ActionBy, a.IsActive, a.IsDeleted);
//            }

//            using var wb = new XLWorkbook();
//            wb.Worksheets.Add(table, "InstructorAllocations");
//            using var stream = new MemoryStream();
//            wb.SaveAs(stream);
//            var content = stream.ToArray();

//            return File(content,
//                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                "InstructorAllocations.xlsx");
//        }

//        private void PopulateDropdowns(InstructorAllocation model = null)
//        {
//            ViewBag.BatchId = new SelectList(_context.Batches.Where(b => !b.IsDeleted && b.IsActive), "Id", "Id", model?.BatchId);
//            ViewBag.SectionId = new SelectList(_context.BatchSections.Where(b => !b.IsDeleted && b.IsActive), "Id", "Section", model?.SectionId);
//            ViewBag.SubjectId = new SelectList(_context.Subjects.Where(s => !s.IsDeleted && s.IsActive), "Id", "Name", model?.SubjectId);
//            ViewBag.UserId = new SelectList(_context.Employees.Where(e => !e.IsDeleted && e.IsActive), "Id", "RecordNumber", model?.UserId);
//            ViewBag.ActionBy = new SelectList(_context.Employees.Where(e => !e.IsDeleted && e.IsActive), "Id", "RecordNumber", model?.ActionBy);
//        }

//        [HttpGet]
//        public async Task<IActionResult> Submission(int? id)
//        {
//            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;

//            if (allocationId == 0)
//                return RedirectToAction("Active");

//            var currentAllocation = await _context.InstructorAllocations
//                .Include(a => a.Batch).ThenInclude(b => b.StudentBatches).ThenInclude(sb => sb.Student)
//                .Include(a => a.Subject)
//                .Include(a => a.Section)
//                .Include(a => a.Semester)
//                .FirstOrDefaultAsync(a => a.Id == allocationId);

//            if (currentAllocation == null)
//            {
//                TempData["Error"] = "Allocation not found!";
//                return RedirectToAction("Active");
//            }

//            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

//            // Get all allocations for the same context (Batch, Section, Subject, Semester)
//            var allAllocationsInChain = await _context.InstructorAllocations
//                .Where(x => x.BatchId == currentAllocation.BatchId && 
//                            x.SectionId == currentAllocation.SectionId && 
//                            x.SubjectId == currentAllocation.SubjectId && 
//                            x.SemesterId == currentAllocation.SemesterId &&
//                            !x.IsDeleted)
//                .Select(x => x.Id)
//                .ToListAsync();

//            var assessments = await _context.Assessments
//                .Include(a => a.AssessmentResults)
//                .Include(a => a.Allocation).ThenInclude(al => al.User)
//                .Where(a => allAllocationsInChain.Contains(a.AllocationId) && !a.IsDeleted)
//                .OrderBy(a => a.AllocationId).ThenBy(a => a.Id)
//                .ToListAsync();

//            var studentIds = currentAllocation.Batch.StudentBatches
//                .Where(s => s.SectionId == currentAllocation.SectionId)
//                .Select(sb => sb.Id).ToList();

//            var assessmentIds = assessments.Select(a => a.Id).ToList();

//            var existingGrades = await _context.AssessmentResults
//                .Where(ar => studentIds.Contains(ar.StudentBatchId)
//                          && assessmentIds.Contains(ar.AssessmentId)
//                          && !ar.IsDeleted)
//                .ToListAsync();

//            var submission = await _context.GradeSubmissions
//                .FirstOrDefaultAsync(gs => gs.InstructionAllocationId == allocationId && !gs.IsDeleted);

//            bool isApproved = submission != null && submission.ApprovalStatusId == 2;

//            ViewBag.Assessment = assessments;
//            ViewBag.AssessmentTypes = new SelectList(_context.AssessmentTypes.Where(x => x.IsActive), "Id", "Name");
//            ViewBag.AssessmentTypeId = ViewBag.AssessmentTypes;
//            ViewBag.ExistingGrades = existingGrades;
//            ViewBag.IsApproved = isApproved;
//            ViewBag.CurrentAllocationId = allocationId;

//            return View(currentAllocation);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> ToggleAssessmentExclusion(int assessmentId, bool exclude)
//        {
//            var assessment = await _context.Assessments.FindAsync(assessmentId);
//            if (assessment == null) return Json(new { success = false, message = "Assessment not found." });

//            assessment.IsActive = !exclude;
//            _context.Update(assessment);
//            await _context.SaveChangesAsync();

//            return Json(new { success = true, message = exclude ? "Assessment excluded from final results." : "Assessment included in final results." });
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> AddResult(int allocationId, Dictionary<int, Dictionary<int, double?>> marks)
//        {
//            var submission = await _context.GradeSubmissions
//                .FirstOrDefaultAsync(x => x.InstructionAllocationId == allocationId && !x.IsDeleted);

//            if (submission != null && submission.ApprovalStatusId == 2)
//            {
//                TempData["Error"] = "Editing is not allowed. Grades are approved.";
//                return RedirectToAction(nameof(Submission), new { id = allocationId });
//            }

//            if (marks == null || !marks.Any())
//            {
//                TempData["Error"] = "No marks provided!";
//                return RedirectToAction(nameof(Submission), new { id = allocationId });
//            }

//            foreach (var studentEntry in marks)
//            {
//                int studentBatchId = studentEntry.Key;

//                foreach (var assessmentEntry in studentEntry.Value)
//                {
//                    int assessmentId = assessmentEntry.Key;
//                    double? score = assessmentEntry.Value;

//                    if (score == null) continue;

//                    var assessment = await _context.Assessments
//                        .AsNoTracking()
//                        .FirstOrDefaultAsync(a => a.Id == assessmentId && !a.IsDeleted);

//                    if (assessment == null) continue;

//                    if (score < 0) score = 0;
//                    if (score > assessment.Weight) score = assessment.Weight;

//                    var result = await _context.AssessmentResults
//                        .FirstOrDefaultAsync(r =>
//                            r.StudentBatchId == studentBatchId &&
//                            r.AssessmentId == assessmentId &&
//                            !r.IsDeleted);

//                    if (result != null)
//                    {
//                        result.Score = score;
//                        result.IsActive = true;
//                        _context.Update(result);
//                    }
//                    else
//                    {
//                        result = new AssessmentResult
//                        {
//                            StudentBatchId = studentBatchId,
//                            AssessmentId = assessmentId,
//                            Score = score,
//                            IsActive = true,
//                            IsDeleted = false
//                        };
//                        _context.Add(result);
//                    }
//                }
//            }

//            await _context.SaveChangesAsync();
//            TempData["Success"] = "Marks saved successfully!";
//            return RedirectToAction(nameof(Submission), new { id = allocationId });
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> SubmitGrade(int allocationId)
//        {

//            int actionBy = CurrentUserId;
//            var now = DateTime.Now;
//            var existing = await _context.GradeSubmissions
//       .FirstOrDefaultAsync(x => x.InstructionAllocationId == allocationId && !x.IsDeleted);

//            if (existing != null && existing.ApprovalStatusId == (int)approvalStatus.Accepted)//Approved
//            {
//                TempData["Error"] = "This grade submission is already approved.";
//                return RedirectToAction(nameof(Submission), new { id = allocationId });
//            }
//            var submission = new GradeSubmission
//            {
//                InstructionAllocationId = allocationId,
//                SubmittedBy = actionBy,
//                SubmissionDate = now,
//                ApprovalStatusId = (int)approvalStatus.Pending,
//                IsActive = true,
//                IsDeleted = false
//            };

//            _context.Add(submission);
//            await _context.SaveChangesAsync();

//            TempData["Success"] = "Grade submitted for approval!";
//            return Redirect(Request.Headers["Referer"].ToString());

//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CreateFromModal(int allocationId, string Name, int AssessmentTypeId, double Weight)
//        {
//            if (string.IsNullOrWhiteSpace(Name))
//                return Json(new { success = false, message = "Assessment Name is required!" });

//            var totalWeight = _context.Assessments
//                .Where(a => a.AllocationId == allocationId && !a.IsDeleted)
//                .Sum(a => a.Weight);

//            if (totalWeight + Weight > 100)
//                return Json(new { success = false, message = "Total weight cannot exceed 100!" });

//            var assessment = new Assessment
//            {
//                Name = Name,
//                AssessmentTypeId = AssessmentTypeId,
//                Weight = Weight,
//                AllocationId = allocationId,
//                IsActive = true,
//                IsDeleted = false
//            };

//            _context.Assessments.Add(assessment);
//            await _context.SaveChangesAsync();


//            var studentBatches = _context.InstructorAllocations
//                .Include(a => a.Batch).ThenInclude(b => b.StudentBatches)
//                .FirstOrDefault(a => a.Id == allocationId)?
//                .Batch.StudentBatches;

//            if (studentBatches != null)
//            {
//                foreach (var sb in studentBatches)
//                {
//                    _context.AssessmentResults.Add(new AssessmentResult
//                    {
//                        StudentBatchId = sb.Id,
//                        AssessmentId = assessment.Id,
//                        IsActive = true,
//                        IsDeleted = false
//                    });
//                }
//                await _context.SaveChangesAsync();
//            }

//            return Json(new { success = true, message = "Assessment created successfully!" });
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAssessmentById(int id)
//        {
//            var assessment = await _context.Assessments
//                .Include(a => a.AssessmentResults.Where(r => !r.IsDeleted))
//                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

//            if (assessment == null)
//                return Json(new { success = false, message = "Assessment not found." });


//            var otherWeights = await _context.Assessments
//                .Where(a => a.AllocationId == assessment.AllocationId && a.Id != id && !a.IsDeleted)
//                .SumAsync(a => (double?)a.Weight) ?? 0.0;

//            var result = new
//            {
//                id = assessment.Id,
//                name = assessment.Name,
//                assessmentTypeId = assessment.AssessmentTypeId,
//                weight = assessment.Weight,
//                allocationId = assessment.AllocationId,
//                otherWeights = Math.Round(otherWeights, 2)
//            };

//            return Json(new { success = true, data = result });
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> EditFromModal(int Id, string Name, int AssessmentTypeId, double Weight)
//        {

//            if (string.IsNullOrWhiteSpace(Name))
//                return Json(new { success = false, message = "Name is required." });

//            var assessment = await _context.Assessments
//                .Include(a => a.AssessmentResults)
//                .FirstOrDefaultAsync(a => a.Id == Id && !a.IsDeleted);

//            if (assessment == null)
//                return Json(new { success = false, message = "Assessment not found." });

//            var otherWeights = await _context.Assessments
//                .Where(a => a.AllocationId == assessment.AllocationId && a.Id != Id && !a.IsDeleted)
//                .SumAsync(a => (double?)a.Weight) ?? 0.0;

//            if (otherWeights + Weight > 100.0)
//                return Json(new { success = false, message = $"Total weight cannot exceed 100%. (other={otherWeights}%, new={Weight}%)" });

//            bool weightChanged = Math.Abs(assessment.Weight - Weight) > 0.0001;
//            double oldWeight = assessment.Weight;
//            double newWeight = Weight;
//            bool recalculated = false;

//            if (weightChanged && assessment.AssessmentResults != null && assessment.AssessmentResults.Any())
//            {

//                if (oldWeight > 0)
//                {
//                    foreach (var res in assessment.AssessmentResults)
//                    {
//                        if (res.Score.HasValue)
//                        {
//                            double oldScore = res.Score.Value;
//                            double scaled = (oldScore / oldWeight) * newWeight;

//                            res.Score = Math.Round(scaled, 2);
//                        }
//                    }
//                    recalculated = true;
//                }
//                else
//                {
//                    recalculated = false;
//                }
//            }


//            assessment.Name = Name;
//            assessment.AssessmentTypeId = AssessmentTypeId;
//            assessment.Weight = newWeight;

//            await _context.SaveChangesAsync();

//            return Json(new { success = true, message = "Assessment updated successfully.", recalculated });
//        }



//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> RemoveAssessment(int id)
//        {

//            var assessment = await _context.Assessments
//                .Include(a => a.AssessmentResults)
//                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

//            if (assessment == null)
//                return Json(new { success = false, message = "Assessment not found." });

//            assessment.IsActive = false;
//            assessment.IsDeleted = true;

//            if (assessment.AssessmentResults != null)
//            {
//                foreach (var result in assessment.AssessmentResults)
//                {
//                    result.IsDeleted = true;
//                }
//            }

//            await _context.SaveChangesAsync();

//            return Json(new { success = true, message = "Assessment removed successfully." });
//        }



//    }
//}




using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AIMS.Controllers
{
    public class AllocationsController(AIMSContext context, Configurations config, CurrentUser currentUser) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly Configurations _config = config;
        private readonly CurrentUser _currentUser = currentUser;
        private int CurrentUserId => _currentUser.GetActionBy();


        private IQueryable<InstructorAllocation> SearchAndSort(IQueryable<InstructorAllocation> query, string search, string sortOrder)
        {
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToUpper();
                query = query.Where(a =>
                    a.Batch.AcademicYear.Name.ToUpper().Contains(search) ||
                    a.Subject.Name.ToUpper().Contains(search)

                );
            }

            query = sortOrder switch
            {
                "AllocatedDate_desc" => query.OrderByDescending(a => a.AllocatedDate),
                "Batch_desc" => query.OrderByDescending(a => a.BatchId),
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

        public async Task<IActionResult> Index()
        {
            return RedirectToAction("Active");
        }

        public async Task<IActionResult> Active(string sortOrder, string search, int? page, int? pageSize)
        {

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
                .Where(a => a.UserId == _currentUser.GetUserId() && a.IsActive && !a.IsDeleted)
                .AsQueryable();

            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.Subject.Name.Contains(search) ||
                    a.Section.Section.Contains(search) ||
                    a.Semester.Name.Contains(search));
            }

            query = sortOrder switch
            {
                "subject_desc" => query.OrderByDescending(a => a.Subject.Name),
                "date" => query.OrderBy(a => a.AllocatedDate),
                "date_desc" => query.OrderByDescending(a => a.AllocatedDate),
                _ => query.OrderBy(a => a.Subject.Name)
            };

            var totalCount = await query.CountAsync();
            var list = await query.Skip((currentPage - 1) * limit).Take(limit).ToListAsync();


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

            int currentPage = page ?? 1;
            int limit = pageSize ?? 10;

            var baseQuery = _context.InstructorAllocations
                .Where(a => a.UserId == _currentUser.GetUserId() && !a.IsDeleted)
                .Where(a => a.GradeSubmissions.Any(x => x.ApprovalStatusId == 1 && x.IsActive));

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

            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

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
        // Approved Allocations
        // ============================
        public async Task<IActionResult> Approved(string sortOrder, string search, int? page, int? pageSize)
        {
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
                .Where(a => a.UserId == _currentUser.GetUserId() && a.GradeSubmissions.Any(x => x.ApprovalStatusId == 2 && !x.IsDeleted) && !a.IsDeleted)
                .AsQueryable();

            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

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
                .Where(a => a.UserId == _currentUser.GetUserId() && a.GradeSubmissions.Any(x => x.ApprovalStatusId == 3 && !x.IsDeleted) && !a.IsDeleted)
                .AsQueryable();

            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

            if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
            if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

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
                 .Include(a => a.Batch)
                     .ThenInclude(b => b.BatchSections)
                 .Include(a => a.Batch)
                     .ThenInclude(b => b.AcademicYear)
                 .Include(a => a.Batch)
                     .ThenInclude(b => b.GradeLevel)
                 .Include(a => a.Batch)
                     .ThenInclude(b => b.AdmissionType)
                 .Include(a => a.Batch)
                     .ThenInclude(b => b.Branch)
                 .Include(a => a.User)
                 .Include(a => a.ActionByNavigation)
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,BatchId,SemesterId,SectionId,SubjectId,UserId,AllocatedDate,ActionBy,IsActive,IsDeleted")] InstructorAllocation model)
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
                    int actionBy = _currentUser.GetActionBy();

                    model.ActionBy = actionBy;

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

        private void PopulateDropdowns(InstructorAllocation model = null)
        {
            ViewBag.BatchId = new SelectList(_context.Batches.Where(b => !b.IsDeleted && b.IsActive), "Id", "Id", model?.BatchId);
            ViewBag.SectionId = new SelectList(_context.BatchSections.Where(b => !b.IsDeleted && b.IsActive), "Id", "Section", model?.SectionId);
            ViewBag.SubjectId = new SelectList(_context.Subjects.Where(s => !s.IsDeleted && s.IsActive), "Id", "Name", model?.SubjectId);
            ViewBag.UserId = new SelectList(_context.Employees.Where(e => !e.IsDeleted && e.IsActive), "Id", "RecordNumber", model?.UserId);
            ViewBag.ActionBy = new SelectList(_context.Employees.Where(e => !e.IsDeleted && e.IsActive), "Id", "RecordNumber", model?.ActionBy);
        }

        [HttpGet]
        public async Task<IActionResult> Submission(int? id)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;

            if (allocationId == 0)
                return RedirectToAction("Active");

            var currentAllocation = await _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.StudentBatches).ThenInclude(sb => sb.Student)
                .Include(a => a.Subject)
                .Include(a => a.Section)
                .Include(a => a.Semester)
                .FirstOrDefaultAsync(a => a.Id == allocationId);

            if (currentAllocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            // Get all allocations for the same context (Batch, Section, Subject, Semester)
            var allAllocationsInChain = await _context.InstructorAllocations
                .Where(x => x.BatchId == currentAllocation.BatchId &&
                            x.SectionId == currentAllocation.SectionId &&
                            x.SubjectId == currentAllocation.SubjectId &&
                            x.SemesterId == currentAllocation.SemesterId &&
                            !x.IsDeleted)
                .Select(x => x.Id)
                .ToListAsync();

            var assessments = await _context.Assessments
                .Include(a => a.AssessmentResults)
                .Include(a => a.Allocation).ThenInclude(al => al.User)
                .Where(a => allAllocationsInChain.Contains(a.AllocationId) && !a.IsDeleted)
                .OrderBy(a => a.AllocationId).ThenBy(a => a.Id)
                .ToListAsync();

            var studentIds = currentAllocation.Batch.StudentBatches
                .Where(s => s.SectionId == currentAllocation.SectionId)
                .Select(sb => sb.Id).ToList();

            var assessmentIds = assessments.Select(a => a.Id).ToList();

            var existingGrades = await _context.AssessmentResults
                .Where(ar => studentIds.Contains(ar.StudentBatchId)
                          && assessmentIds.Contains(ar.AssessmentId)
                          && !ar.IsDeleted)
                .ToListAsync();

            var submission = await _context.GradeSubmissions
                .FirstOrDefaultAsync(gs => gs.InstructionAllocationId == allocationId && !gs.IsDeleted);

            bool isApproved = submission != null && submission.ApprovalStatusId == 2;

            ViewBag.Assessment = assessments;
            ViewBag.AssessmentTypes = new SelectList(_context.AssessmentTypes.Where(x => x.IsActive), "Id", "Name");
            ViewBag.AssessmentTypeId = ViewBag.AssessmentTypes;
            ViewBag.ExistingGrades = existingGrades;
            ViewBag.IsApproved = isApproved;
            ViewBag.CurrentAllocationId = allocationId;

            return View(currentAllocation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAssessmentExclusion(int assessmentId, bool exclude)
        {
            var assessment = await _context.Assessments.FindAsync(assessmentId);
            if (assessment == null) return Json(new { success = false, message = "Assessment not found." });

            assessment.IsActive = !exclude;
            _context.Update(assessment);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = exclude ? "Assessment excluded from final results." : "Assessment included in final results." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddResult(int allocationId, Dictionary<int, Dictionary<int, double?>> marks)
        {
            var submission = await _context.GradeSubmissions
                .FirstOrDefaultAsync(x => x.InstructionAllocationId == allocationId && !x.IsDeleted);

            if (submission != null && submission.ApprovalStatusId == 2)
            {
                TempData["Error"] = "Editing is not allowed. Grades are approved.";
                return RedirectToAction(nameof(Submission), new { id = allocationId });
            }

            if (marks == null || !marks.Any())
            {
                TempData["Error"] = "No marks provided!";
                return RedirectToAction(nameof(Submission), new { id = allocationId });
            }

            foreach (var studentEntry in marks)
            {
                int studentBatchId = studentEntry.Key;

                foreach (var assessmentEntry in studentEntry.Value)
                {
                    int assessmentId = assessmentEntry.Key;
                    double? score = assessmentEntry.Value;

                    if (score == null) continue;

                    var assessment = await _context.Assessments
                        .AsNoTracking()
                        .FirstOrDefaultAsync(a => a.Id == assessmentId && !a.IsDeleted);

                    if (assessment == null) continue;

                    if (score < 0) score = 0;
                    if (score > assessment.Weight) score = assessment.Weight;

                    var result = await _context.AssessmentResults
                        .FirstOrDefaultAsync(r =>
                            r.StudentBatchId == studentBatchId &&
                            r.AssessmentId == assessmentId &&
                            !r.IsDeleted);

                    if (result != null)
                    {
                        result.Score = score;
                        result.IsActive = true;
                        _context.Update(result);
                    }
                    else
                    {
                        result = new AssessmentResult
                        {
                            StudentBatchId = studentBatchId,
                            AssessmentId = assessmentId,
                            Score = score,
                            IsActive = true,
                            IsDeleted = false
                        };
                        _context.Add(result);
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Marks saved successfully!";
            return RedirectToAction(nameof(Submission), new { id = allocationId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitGrade(int allocationId)
        {

            int actionBy = CurrentUserId;
            var now = DateTime.Now;
            var existing = await _context.GradeSubmissions
       .FirstOrDefaultAsync(x => x.InstructionAllocationId == allocationId && !x.IsDeleted);

            if (existing != null && existing.ApprovalStatusId == (int)approvalStatus.Accepted)//Approved
            {
                TempData["Error"] = "This grade submission is already approved.";
                return RedirectToAction(nameof(Submission), new { id = allocationId });
            }
            var submission = new GradeSubmission
            {
                InstructionAllocationId = allocationId,
                SubmittedBy = actionBy,
                SubmissionDate = now,
                ApprovalStatusId = (int)approvalStatus.Pending,
                IsActive = true,
                IsDeleted = false
            };

            _context.Add(submission);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Grade submitted for approval!";
            return Redirect(Request.Headers["Referer"].ToString());

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromModal(int allocationId, string Name, int AssessmentTypeId, double Weight)
        {
            if (string.IsNullOrWhiteSpace(Name))
                return Json(new { success = false, message = "Assessment Name is required!" });

            var totalWeight = _context.Assessments
                .Where(a => a.AllocationId == allocationId && !a.IsDeleted)
                .Sum(a => a.Weight);

            if (totalWeight + Weight > 100)
                return Json(new { success = false, message = "Total weight cannot exceed 100!" });

            var assessment = new Assessment
            {
                Name = Name,
                AssessmentTypeId = AssessmentTypeId,
                Weight = Weight,
                AllocationId = allocationId,
                IsActive = true,
                IsDeleted = false
            };

            _context.Assessments.Add(assessment);
            await _context.SaveChangesAsync();


            var studentBatches = _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.StudentBatches)
                .FirstOrDefault(a => a.Id == allocationId)?
                .Batch.StudentBatches;

            if (studentBatches != null)
            {
                foreach (var sb in studentBatches)
                {
                    _context.AssessmentResults.Add(new AssessmentResult
                    {
                        StudentBatchId = sb.Id,
                        AssessmentId = assessment.Id,
                        IsActive = true,
                        IsDeleted = false
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Assessment created successfully!" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAssessmentById(int id)
        {
            var assessment = await _context.Assessments
                .Include(a => a.AssessmentResults.Where(r => !r.IsDeleted))
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (assessment == null)
                return Json(new { success = false, message = "Assessment not found." });


            var otherWeights = await _context.Assessments
                .Where(a => a.AllocationId == assessment.AllocationId && a.Id != id && !a.IsDeleted)
                .SumAsync(a => (double?)a.Weight) ?? 0.0;

            var result = new
            {
                id = assessment.Id,
                name = assessment.Name,
                assessmentTypeId = assessment.AssessmentTypeId,
                weight = assessment.Weight,
                allocationId = assessment.AllocationId,
                otherWeights = Math.Round(otherWeights, 2)
            };

            return Json(new { success = true, data = result });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFromModal(int Id, string Name, int AssessmentTypeId, double Weight)
        {

            if (string.IsNullOrWhiteSpace(Name))
                return Json(new { success = false, message = "Name is required." });

            var assessment = await _context.Assessments
                .Include(a => a.AssessmentResults)
                .FirstOrDefaultAsync(a => a.Id == Id && !a.IsDeleted);

            if (assessment == null)
                return Json(new { success = false, message = "Assessment not found." });

            var otherWeights = await _context.Assessments
                .Where(a => a.AllocationId == assessment.AllocationId && a.Id != Id && !a.IsDeleted)
                .SumAsync(a => (double?)a.Weight) ?? 0.0;

            if (otherWeights + Weight > 100.0)
                return Json(new { success = false, message = $"Total weight cannot exceed 100%. (other={otherWeights}%, new={Weight}%)" });

            bool weightChanged = Math.Abs(assessment.Weight - Weight) > 0.0001;
            double oldWeight = assessment.Weight;
            double newWeight = Weight;
            bool recalculated = false;

            if (weightChanged && assessment.AssessmentResults != null && assessment.AssessmentResults.Any())
            {

                if (oldWeight > 0)
                {
                    foreach (var res in assessment.AssessmentResults)
                    {
                        if (res.Score.HasValue)
                        {
                            double oldScore = res.Score.Value;
                            double scaled = (oldScore / oldWeight) * newWeight;

                            res.Score = Math.Round(scaled, 2);
                        }
                    }
                    recalculated = true;
                }
                else
                {
                    recalculated = false;
                }
            }


            assessment.Name = Name;
            assessment.AssessmentTypeId = AssessmentTypeId;
            assessment.Weight = newWeight;

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Assessment updated successfully.", recalculated });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveAssessment(int id)
        {

            var assessment = await _context.Assessments
                .Include(a => a.AssessmentResults)
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (assessment == null)
                return Json(new { success = false, message = "Assessment not found." });

            assessment.IsActive = false;
            assessment.IsDeleted = true;

            if (assessment.AssessmentResults != null)
            {
                foreach (var result in assessment.AssessmentResults)
                {
                    result.IsDeleted = true;
                }
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Assessment removed successfully." });
        }



    }
}

