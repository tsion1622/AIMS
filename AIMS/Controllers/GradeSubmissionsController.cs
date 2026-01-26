using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AIMS.Controllers
{
    public class GradeSubmissionsController : Controller
    {
        private readonly AIMSContext _context;
        private readonly Configurations _config;
        private readonly CurrentUser _currentUser;

        public GradeSubmissionsController(AIMSContext context, Configurations config, CurrentUser currentUser)
        {
            _context = context;
            _config = config;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult GetGradeSubmissions()
        {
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
                var returnData = (from manudata in _context.GradeSubmissions.Where(x=>x.IsDeleted==false) select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                //if (!string.IsNullOrEmpty(searchValue))
                //{
                //    returnData = returnData.Where(m => m.Name.Contains(searchValue));
                //}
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

        // GET: GradeSubmissions

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
            //var aIMSContext = _context.GradeSubmissions.Include(g => g.ApprovalStatus).Include(g => g.ApprovedByNavigation).Include(g => g.InstructionAllocation).Include(g => g.SubmittedByNavigation);
            //return View(await aIMSContext.ToListAsync());
        //}


        // GET: GradeSubmissions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.GradeSubmissions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var gradeSubmission = await _context.GradeSubmissions
                .Include(g => g.ApprovalStatus)
                .Include(g => g.ApprovedByNavigation)
                .Include(g => g.InstructionAllocation)
                .Include(g => g.SubmittedByNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gradeSubmission == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(gradeSubmission);
        }

        // GET: GradeSubmissions/Create
        public IActionResult Create()
        {
            ViewData["ApprovalStatusId"] = new SelectList(_context.ApprovalStatuses  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["ApprovedBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            ViewData["InstructionAllocationId"] = new SelectList(_context.InstructorAllocations  .Where(x=>x.IsDeleted==false), "Id", "Id");
            ViewData["SubmittedBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,InstructionAllocationId,SubmittedBy,SubmissionDate,ApprovalStatusId,ApprovedBy,ApprovedDate,ApproverMemo,IsActive")] GradeSubmission gradeSubmission)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gradeSubmission);
                await _context.SaveChangesAsync();
                TempData["Success"] = "gradeSubmission saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving gradeSubmission. Please review your input.";
            ViewData["ApprovalStatusId"] = new SelectList(_context.ApprovalStatuses .Where(x=>x.IsDeleted==false), "Id", "Name", gradeSubmission.ApprovalStatusId);
            ViewData["ApprovedBy"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", gradeSubmission.ApprovedBy);
            ViewData["InstructionAllocationId"] = new SelectList(_context.InstructorAllocations .Where(x=>x.IsDeleted==false), "Id", "Id", gradeSubmission.InstructionAllocationId);
            ViewData["SubmittedBy"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", gradeSubmission.SubmittedBy);
            return View(gradeSubmission);
        }

        // GET: GradeSubmissions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.GradeSubmissions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var gradeSubmission = await _context.GradeSubmissions.FindAsync(id);
            if (gradeSubmission == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["ApprovalStatusId"] = new SelectList(_context.ApprovalStatuses  .Where(x=>x.IsDeleted==false), "Id", "Name", gradeSubmission.ApprovalStatusId);
            ViewData["ApprovedBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", gradeSubmission.ApprovedBy);
            ViewData["InstructionAllocationId"] = new SelectList(_context.InstructorAllocations  .Where(x=>x.IsDeleted==false), "Id", "Id", gradeSubmission.InstructionAllocationId);
            ViewData["SubmittedBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", gradeSubmission.SubmittedBy);
            return View(gradeSubmission);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,InstructionAllocationId,SubmittedBy,SubmissionDate,ApprovalStatusId,ApprovedBy,ApprovedDate,ApproverMemo,IsActive")] GradeSubmission gradeSubmission)
        {
            if (id != gradeSubmission.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gradeSubmission);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GradeSubmissionExists(gradeSubmission.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "gradeSubmission saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving gradeSubmission. Please review your input.";
            ViewData["ApprovalStatusId"] = new SelectList(_context.ApprovalStatuses  .Where(x=>x.IsDeleted==false), "Id", "Name", gradeSubmission.ApprovalStatusId);
            ViewData["ApprovedBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", gradeSubmission.ApprovedBy);
            ViewData["InstructionAllocationId"] = new SelectList(_context.InstructorAllocations  .Where(x=>x.IsDeleted==false), "Id", "Id", gradeSubmission.InstructionAllocationId);
            ViewData["SubmittedBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", gradeSubmission.SubmittedBy);
            return View(gradeSubmission);
        }

        // GET: GradeSubmissions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.GradeSubmissions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var gradeSubmission = await _context.GradeSubmissions
                .Include(g => g.ApprovalStatus)
                .Include(g => g.ApprovedByNavigation)
                .Include(g => g.InstructionAllocation)
                .Include(g => g.SubmittedByNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gradeSubmission == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(gradeSubmission);
        }

        // POST: GradeSubmissions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.GradeSubmissions == null)
            {
                return Problem("Entity set 'AIMSContext.GradeSubmissions'  is null.");
            }
            var gradeSubmission = await _context.GradeSubmissions.FindAsync(id);
            if (gradeSubmission != null)
            {
                 gradeSubmission.IsDeleted = true;
                _context.Update(gradeSubmission);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GradeSubmissionExists(int id)
        {
          return _context.GradeSubmissions.Any(e => e.Id == id);
        }

        //private bool IsDepartmentHead()
        //{
        //    int? roleId = HttpContext.Session.GetInt32("RoleId");
        //    return roleId.HasValue && roleId.Value == 1;
        //}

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

       
        private async Task<(IQueryable<InstructorAllocation>, int)> PaginateAsync(IQueryable<InstructorAllocation> query, int page, int pageSize)
        {
            int totalCount = await query.CountAsync();
            query = query.Skip((page - 1) * pageSize).Take(pageSize);
            return (query, totalCount);
        }

        public IActionResult ApprovalListx()
        {
           

            var submissions = _context.GradeSubmissions
                .Include(g => g.InstructionAllocation)
                .Include(g => g.SubmittedByNavigation)
                .Include(g => g.ApprovalStatus)
                .Where(g => g.IsActive && !g.IsDeleted)
                .OrderByDescending(g => g.SubmissionDate)
                .ToList();

            return View(submissions);
        }

        public async Task<IActionResult> ApprovalList(string sortOrder, string search, int? page, int? pageSize)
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
               
                .Where(a => a.IsActive && !a.IsDeleted)
                .AsQueryable();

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

        public async Task<IActionResult> ApprovalDetailsx(int id)
        {
            var submission = await _context.GradeSubmissions
                .Include(gs => gs.InstructionAllocation)
                    .ThenInclude(a => a.Batch)
                        .ThenInclude(b => b.StudentBatches)
                            .ThenInclude(sb => sb.Student)
                .Include(gs => gs.InstructionAllocation.Assessments.Where(a => !a.IsDeleted && a.IsActive))
                    .ThenInclude(a => a.AssessmentResults)
                .FirstOrDefaultAsync(gs => gs.Id == id && !gs.IsDeleted);

            if (submission == null)
                return NotFound();

            var assessments = submission.InstructionAllocation?.Assessments?.ToList() ?? new List<Assessment>();
            var studentIds = submission.InstructionAllocation?.Batch?.StudentBatches.Select(sb => sb.Id).ToList() ?? new List<int>();
            var assessmentIds = assessments.Select(a => a.Id).ToList();

            var results = await _context.AssessmentResults
                .Where(ar => studentIds.Contains(ar.StudentBatchId) && assessmentIds.Contains(ar.Id) && !ar.IsDeleted)
                .ToListAsync();

            ViewBag.Assessments = assessments;
            ViewBag.Results = results;

            return View(submission);
        }

        [HttpGet]
        public async Task<IActionResult> ApprovalDetails(int? id)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;

            if (allocationId == 0)
                return RedirectToAction("Active");

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.StudentBatches)
                    .ThenInclude(sb => sb.Student)
                .Include(a => a.Subject)
                .Include(a => a.Assessments.Where(a => !a.IsDeleted && a.IsActive))
                    .ThenInclude(a => a.AssessmentResults)
                .FirstOrDefaultAsync(a => a.Id == allocationId);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            var assessments = allocation.Assessments
                                    .Where(a => !a.IsDeleted && a.IsActive)
                                    .OrderBy(a => a.Id)
                                    .ToList();

            var studentIds = allocation.Batch.StudentBatches.Select(sb => sb.Id).ToList();
            var assessmentIds = assessments.Select(a => a.Id).ToList();
            var existingGrades = await _context.AssessmentResults
                .Where(ar => studentIds.Contains(ar.StudentBatchId)
                          && assessmentIds.Contains(ar.AssessmentId)
                          && !ar.IsDeleted)
                .ToListAsync();

            var submission = await _context.GradeSubmissions
                .FirstOrDefaultAsync(gs => gs.InstructionAllocationId == allocationId && !gs.IsDeleted);

            
            int approvalStatus = submission?.ApprovalStatusId ?? 1; 

            ViewBag.Assessment = assessments;
            ViewBag.ExistingGrades = existingGrades;
            ViewBag.ApprovalStatus = approvalStatus; 

            ViewBag.AssessmentTypeId = new SelectList(_context.AssessmentTypes.Where(x => x.IsActive), "Id", "Name");
            ViewBag.AssessmentTypes = new SelectList(
                _context.AssessmentTypes.Where(a => !a.IsDeleted && a.IsActive),
                "Id",
                "Name"
            );

            return View(allocation);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id, string memo)
        {
            var submission = await _context.GradeSubmissions
                .FirstOrDefaultAsync(x => x.InstructionAllocationId == id && !x.IsDeleted);

            if (submission == null)
            {
                TempData["Error"] = "Submission not found!";
                return RedirectToAction("ApprovalList");
            }

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Assessments)
                    .ThenInclude(a => a.AssessmentResults)
                .Include(a => a.Batch)
                    .ThenInclude(b => b.StudentBatches)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("ApprovalList");
            }

            var students = allocation.Batch.StudentBatches.ToList();
            var assessments = allocation.Assessments.Where(a => !a.IsDeleted).ToList();

           
            if (submission.ApprovalStatusId == 3) 
            {
                var gradesToActivate = await _context.StudentGrades
                    .Where(g => g.SubjectId == allocation.SubjectId &&
                                g.SemesterId == allocation.SemesterId &&
                                students.Select(s => s.Id).Contains(g.StudentBatchId))
                    .ToListAsync();

                foreach (var g in gradesToActivate)
                {
                    g.IsActive = true;
                }
            }

            foreach (var sb in students)
            {
                decimal totalMark = (decimal)assessments.Sum(a =>
                    a.AssessmentResults.FirstOrDefault(r => r.StudentBatchId == sb.Id)?.Score ?? 0
                );

                var grade = await _context.StudentGrades.FirstOrDefaultAsync(g =>
                    g.StudentBatchId == sb.Id &&
                    g.SubjectId == allocation.SubjectId &&
                    g.SemesterId == allocation.SemesterId
                );

                if (grade == null)
                {
                    _context.StudentGrades.Add(new StudentGrade
                    {
                        StudentBatchId = sb.Id,
                        SubjectId = allocation.SubjectId,
                        SemesterId = allocation.SemesterId,
                        Mark = (double)totalMark,
                        CreatedDate = DateTime.Now,
                        ActionBy = _currentUser.GetActionBy(),
                        IsActive = true,
                        IsDeleted = false
                    });
                }
                else
                {
                    grade.Mark = (double)totalMark;
                    grade.CreatedDate = DateTime.Now;
                    grade.IsActive = true; 
                    grade.ActionBy = _currentUser.GetActionBy();
                }
            }

           
            submission.ApprovalStatusId = 2;
            submission.ApprovedBy = _currentUser.GetActionBy();
            submission.ApprovedDate = DateTime.Now;
            submission.ApproverMemo = memo;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Submission Approved Successfully!";
            return RedirectToAction("ApprovalDetails", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string memo)
        {
            if (string.IsNullOrWhiteSpace(memo))
            {
                TempData["Error"] = "Rejection memo is required.";
                return RedirectToAction("ApprovalDetails", new { id });
            }

            var submission = await _context.GradeSubmissions
                .FirstOrDefaultAsync(x => x.InstructionAllocationId == id && !x.IsDeleted);

            if (submission == null)
            {
                TempData["Error"] = "Submission not found!";
                return RedirectToAction("ApprovalList");
            }

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch)
                    .ThenInclude(b => b.StudentBatches)
                .FirstOrDefaultAsync(a => a.Id == id);

            var students = allocation.Batch.StudentBatches.ToList();

           
            var grades = await _context.StudentGrades
                .Where(g => g.SubjectId == allocation.SubjectId &&
                            g.SemesterId == allocation.SemesterId &&
                            students.Select(s => s.Id).Contains(g.StudentBatchId))
                .ToListAsync();

            foreach (var g in grades)
            {
                g.IsActive = false;
            }

           
            submission.ApprovalStatusId = 3;
            submission.ApprovedBy = _currentUser.GetActionBy();
            submission.ApprovedDate = DateTime.Now;
            submission.ApproverMemo = memo;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Submission Rejected Successfully!";
            return RedirectToAction("ApprovalDetails", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var submission = _context.GradeSubmissions.Find(id);
            if (submission == null) return NotFound();

            submission.IsActive = false;
            submission.IsDeleted = true;

            _context.SaveChanges();

            return RedirectToAction("ApprovalList");
        }


    }
}
