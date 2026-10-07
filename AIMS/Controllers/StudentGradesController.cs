using AIMS.Models;
using AIMS.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers  
{
    public class StudentGradesController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly HttpContextAccessor _httpContext = httpContext;
    private readonly CurrentUser _currentUser = currentUser;
    
        
        [HttpPost]
        public IActionResult GetStudentGrades()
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
                var returnData = (from manudata in _context.StudentGrades.Where(x=>x.IsDeleted==false) select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
               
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

  
        public IActionResult Index(int? semesterId)
        {
            var session = _httpContext.HttpContext.Session;
            int batchId = session.GetInt32("BatchId") ?? 0;
            int sectionId = session.GetInt32("SectionId") ?? 0;

            var semesters = _context.Semesters.Where(x => x.IsActive).ToList();

            if (semesterId == null && semesters.Any()) semesterId = semesters.First().Id;

            if (batchId == 0)
            {
                TempData["Error"] = "Please select a Batch first to view student grades.";
                ViewBag.Subjects = new List<Subject>();
                ViewBag.Semesters = semesters;
                ViewBag.SemesterId = semesterId;
                return View(new List<StudentBatch>());
            }

            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
            var subjects = batch != null
                ? _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && !x.IsDeleted && x.IsActive).ToList()
                : new List<Subject>();

            var allStudentBatches = _context.StudentBatches
                .Include(x => x.StudentGrades.Where(g => !g.IsDeleted))
                .Include(x => x.Student).ThenInclude(x => x.Sex)
                .Where(x => x.BatchId == batchId && !x.IsDeleted && x.IsActive)
                .ToList();

            var rankings = GradeCalculator.CalculateBatchRankings(allStudentBatches, subjects, semesters);

            var studentBatches = allStudentBatches.AsEnumerable();
            if (sectionId != 0)
                studentBatches = studentBatches.Where(x => x.SectionId == sectionId);

            ViewBag.Subjects = subjects;
            ViewBag.Semesters = semesters;
            ViewBag.SemesterId = semesterId;
            ViewBag.Rankings = rankings;
            ViewBag.ShowClassRank = sectionId != 0;

            return View(studentBatches.OrderByDescending(sb =>
            {
                var sem = rankings[sb.Id].SemesterSummaries.FirstOrDefault(s => s.SemesterId == semesterId);
                return sem?.Average ?? 0;
            }).ToList());
        }

        public IActionResult StudentDetails(int studentBatchId)
        {
            var studentBatch = _context.StudentBatches
                .Include(x => x.Student)
                .Include(x => x.StudentGrades.Where(g => !g.IsDeleted))
                .FirstOrDefault(x => x.Id == studentBatchId);

            if (studentBatch == null)
                return NotFound();

            var semesters = _context.Semesters.Where(x => x.IsActive).OrderBy(x => x.Id).ToList();
            var batch = _context.Batches.FirstOrDefault(x => x.Id == studentBatch.BatchId);
            var subjects = batch != null
                ? _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && !x.IsDeleted && x.IsActive).ToList()
                : new List<Subject>();

            var peers = _context.StudentBatches
                .Include(sb => sb.StudentGrades.Where(g => !g.IsDeleted))
                .Where(sb => sb.BatchId == studentBatch.BatchId && !sb.IsDeleted && sb.IsActive)
                .ToList();

            var rankings = GradeCalculator.CalculateBatchRankings(peers, subjects, semesters);

            ViewBag.Subjects = subjects;
            ViewBag.Semesters = semesters;
            ViewBag.Summary = rankings.GetValueOrDefault(studentBatchId);

            return PartialView("_StudentDetailsModal", studentBatch);
        }
        public IActionResult ProcessGrade(int? semesterId)
        {
            var session = _httpContext.HttpContext.Session;

            int batchId = session.GetInt32("BatchId") ?? 0;
            int actionBy = _currentUser.GetActionBy();

            if (semesterId == null || semesterId == 0)
            {
                TempData["Error"] = "Invalid Semester!";
                return RedirectToAction("Index");
            }

            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
            if (batch == null)
            {
                TempData["Error"] = "Batch not found!";
                return RedirectToAction("Index");
            }

            var semesters = _context.Semesters.Where(x => x.IsActive).OrderBy(x => x.Id).ToList();
            var subjects = _context.Subjects
                .Where(x => x.GradeLevelId == batch.GradeLevelId && !x.IsDeleted && x.IsActive)
                .ToList();

            var studentBatches = _context.StudentBatches
                .Include(x => x.StudentGrades.Where(g => !g.IsDeleted))
                .Where(x => x.BatchId == batchId && x.IsActive && !x.IsDeleted)
                .ToList();

            var rankings = GradeCalculator.CalculateBatchRankings(studentBatches, subjects, semesters);
            var passStatus = _context.AcademicStatuses.FirstOrDefault(s => s.IsPass && !s.IsDeleted);
            var failStatus = _context.AcademicStatuses.FirstOrDefault(s => s.IsFail && !s.IsDeleted);

            foreach (var sb in studentBatches)
            {
                var summary = rankings[sb.Id];
                var semSummary = summary.SemesterSummaries.First(s => s.SemesterId == semesterId);

                SaveSemMark(
                    studentBatchId: sb.Id,
                    semesterId: semesterId.Value,
                    total: semSummary.TotalMark,
                    average: semSummary.Average,
                    rankOfClass: semSummary.RankOfClass,
                    rankOfBatch: semSummary.RankOfBatch,
                    academicStatusId: semSummary.Average >= GradeCalculator.PassingAverage
                        ? passStatus?.Id ?? 1
                        : failStatus?.Id ?? 1,
                    actionBy: actionBy);

                SaveYearMark(
                    studentBatchId: sb.Id,
                    summary: summary,
                    academicStatusId: summary.IsComplete
                        ? (summary.IsFailed ? failStatus?.Id ?? 1 : passStatus?.Id ?? 1)
                        : passStatus?.Id ?? 1,
                    actionBy: actionBy);
            }

            TempData["Success"] = "Semester marks and ranks processed successfully!";
            return RedirectToAction("Index", new { semesterId });
        }

        private void SaveSemMark(
            int studentBatchId,
            int semesterId,
            double total,
            double average,
            int rankOfClass,
            int rankOfBatch,
            int academicStatusId,
            int actionBy)
        {
            var semMark = _context.StudentSemesterMarks
                .FirstOrDefault(x => x.StudentBatchId == studentBatchId && x.SemesterId == semesterId && !x.IsDeleted);

            if (semMark == null)
            {
                semMark = new StudentSemesterMark
                {
                    StudentBatchId = studentBatchId,
                    SemesterId = semesterId,
                    TotalMark = total,
                    Average = average,
                    RankOfClass = rankOfClass,
                    RankOfBatch = rankOfBatch,
                    AcademicStatusId = academicStatusId,
                    ActionBy = actionBy,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.StudentSemesterMarks.Add(semMark);
            }
            else
            {
                semMark.TotalMark = total;
                semMark.Average = average;
                semMark.RankOfClass = rankOfClass;
                semMark.RankOfBatch = rankOfBatch;
                semMark.AcademicStatusId = academicStatusId;
                semMark.ActionBy = actionBy;
                semMark.IsActive = true;
                semMark.IsDeleted = false;
            }

            _context.SaveChanges();
        }

        private void SaveYearMark(
            int studentBatchId,
            GradeCalculator.BatchGradeSummary summary,
            int academicStatusId,
            int actionBy)
        {
            var yearMark = _context.StudentYearMarks
                .FirstOrDefault(x => x.StudentBatchId == studentBatchId && !x.IsDeleted);

            if (yearMark == null)
            {
                yearMark = new StudentYearMark
                {
                    StudentBatchId = studentBatchId,
                    TotalMark = summary.YearTotalMark,
                    Average = summary.YearAverage,
                    RankOfClass = summary.YearRankOfClass,
                    RankOfBatch = summary.YearRankOfBatch,
                    AcademicStatusId = academicStatusId,
                    ActionBy = actionBy,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.StudentYearMarks.Add(yearMark);
            }
            else
            {
                yearMark.TotalMark = summary.YearTotalMark;
                yearMark.Average = summary.YearAverage;
                yearMark.RankOfClass = summary.YearRankOfClass;
                yearMark.RankOfBatch = summary.YearRankOfBatch;
                yearMark.AcademicStatusId = academicStatusId;
                yearMark.ActionBy = actionBy;
            }

            _context.SaveChanges();
        }

        public IActionResult StudentMatrixList()
        {
            var session = _httpContext.HttpContext.Session;
            int batchId = session.GetInt32("BatchId") ?? 0;
            int sectionId = session.GetInt32("SectionId") ?? 0;

            var studentBatches = _context.StudentBatches
                .Include(x=>x.StudentGrades)
                .Include(x=>x.Student).ThenInclude(x=>x.Sex)
                .Where(x => x.BatchId == batchId);
            if (sectionId!=0)
            {
                studentBatches = studentBatches.Where(x => x.SectionId == sectionId);
            }
            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
            var subjects = _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId);


            ViewBag.Subjects = subjects;
            return View(studentBatches); 
        }

        public IActionResult StudentMatrix(int sectionId)
        {
            if (sectionId == 0)
            {
                TempData["Error"] = "Please select a section first!";
                return RedirectToAction("StudentMatrixList");
            }

            ViewBag.SectionId = sectionId;
            return View();
        }
         
        [HttpPost]
        public IActionResult GetStudentsMatrixForSection(int sectionId)
        {
            int batchId = _httpContext.HttpContext.Session.GetInt32("BatchId") ?? 0;
            if (batchId == 0 || sectionId == 0)
                return Json(new { Subjects = new List<string>(), Matrix = new List<object>() });

            
            var students = _context.Students
                .Where(s => s.StudentBatches.Any(sb => sb.BatchId == batchId && sb.SectionId == sectionId && !sb.IsDeleted) && !s.IsDeleted)
                .Select(s => new { s.Id, FullName = s.FirstName + " " + s.MiddleName + " " + s.LastName })
                .ToList();

           
            var subjectIds = _context.InstructorAllocations
                .Where(a => a.BatchId == batchId && a.SectionId == sectionId && !a.IsDeleted)
                .Select(a => a.SubjectId)
                .Distinct()
                .ToList();

            var subjects = _context.Subjects
                .Where(sub => subjectIds.Contains(sub.Id))
                .OrderBy(s => s.Name)
                .ToList();

            var grades = _context.StudentGrades
                .Where(g => students.Select(s => s.Id).Contains(g.StudentBatchId)
                            && subjectIds.Contains(g.SubjectId))
                .ToList();

           
            var matrix = students.Select(s => new
            {
                s.Id,
                s.FullName,
                Marks = subjects.Select(sub => grades.FirstOrDefault(g => g.StudentBatchId == s.Id && g.SubjectId == sub.Id)?.Mark ?? 0).ToList(),
                Total = subjects.Sum(sub => grades.FirstOrDefault(g => g.StudentBatchId == s.Id && g.SubjectId == sub.Id)?.Mark ?? 0)
            }).ToList();

            return Json(new { Subjects = subjects.Select(s => s.Name).ToList(), Matrix = matrix });
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.StudentGrades == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var studentGrade = await _context.StudentGrades
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Semester)
                .Include(s => s.StudentBatch)
                .Include(s => s.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (studentGrade == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(studentGrade);
        }

        
        public IActionResult Create()
        {
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["StudentBatchId"] = new SelectList(_context.StudentBatches  .Where(x=>x.IsDeleted==false), "Id", "Id");
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StudentBatchId,SubjectId,SemesterId,Mark,CreatedDate,ActionBy,IsActive")] StudentGrade studentGrade)
        {
            if (ModelState.IsValid)
            {
                _context.Add(studentGrade);
                await _context.SaveChangesAsync();
                TempData["Success"] = "studentGrade saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving studentGrade. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", studentGrade.ActionBy);
            ViewData["SemesterId"] = new SelectList(_context.Semesters .Where(x=>x.IsDeleted==false), "Id", "Name", studentGrade.SemesterId);
            ViewData["StudentBatchId"] = new SelectList(_context.StudentBatches .Where(x=>x.IsDeleted==false), "Id", "Id", studentGrade.StudentBatchId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects .Where(x=>x.IsDeleted==false), "Id", "Name", studentGrade.SubjectId);
            return View(studentGrade);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.StudentGrades == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var studentGrade = await _context.StudentGrades.FindAsync(id);
            if (studentGrade == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", studentGrade.ActionBy);
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name", studentGrade.SemesterId);
            ViewData["StudentBatchId"] = new SelectList(_context.StudentBatches  .Where(x=>x.IsDeleted==false), "Id", "Id", studentGrade.StudentBatchId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.IsDeleted==false), "Id", "Name", studentGrade.SubjectId);
            return View(studentGrade);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentBatchId,SubjectId,SemesterId,Mark,CreatedDate,ActionBy,IsActive")] StudentGrade studentGrade)
        {
            if (id != studentGrade.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(studentGrade);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentGradeExists(studentGrade.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "studentGrade saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving studentGrade. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", studentGrade.ActionBy);
            ViewData["SemesterId"] = new SelectList(_context.Semesters  .Where(x=>x.IsDeleted==false), "Id", "Name", studentGrade.SemesterId);
            ViewData["StudentBatchId"] = new SelectList(_context.StudentBatches  .Where(x=>x.IsDeleted==false), "Id", "Id", studentGrade.StudentBatchId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects  .Where(x=>x.IsDeleted==false), "Id", "Name", studentGrade.SubjectId);
            return View(studentGrade);
        }

      
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.StudentGrades == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var studentGrade = await _context.StudentGrades
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Semester)
                .Include(s => s.StudentBatch)
                .Include(s => s.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (studentGrade == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(studentGrade);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.StudentGrades == null)
            {
                return Problem("Entity set 'AIMSContext.StudentGrades'  is null.");
            }
            var studentGrade = await _context.StudentGrades.FindAsync(id);
            if (studentGrade != null)
            {
                 studentGrade.IsDeleted = true;
                _context.Update(studentGrade);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentGradeExists(int id)
        {
          return _context.StudentGrades.Any(e => e.Id == id);
        }
    }
}
