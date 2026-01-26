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
                //{
                //    returnData = returnData.Where(m => m..Contains(searchValue));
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

        // GET: StudentGrades


        //public IActionResult Index(int? semesterId)
        //{
        //    var session = _httpContext.HttpContext.Session;
        //    int batchId = session.GetInt32("BatchId") ?? 0;
        //    int sectionId = session.GetInt32("SectionId") ?? 0;

        //    var studentBatches = _context.StudentBatches
        //        .Include(x => x.StudentGrades.Where(x=>x.SemesterId== semesterId && x.IsActive))
        //        .Include(x => x.Student).ThenInclude(x => x.Sex)
        //        .Where(x => x.BatchId == batchId);
        //    if (sectionId != 0)
        //    {
        //        studentBatches = studentBatches.Where(x => x.SectionId == sectionId);
        //    }
        //    var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
        //    var subjects = _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId);


        //    ViewBag.Subjects = subjects;
        //    return View(studentBatches);
        //}

        public IActionResult Index(int? semesterId)
        {
            var session = _httpContext.HttpContext.Session;
            int batchId = session.GetInt32("BatchId") ?? 0;
            int sectionId = session.GetInt32("SectionId") ?? 0;

            var semesters = _context.Semesters.Where(x => x.IsActive).ToList();

            if (semesterId == null && semesters.Any()) semesterId = semesters.First().Id;

            var studentBatches = _context.StudentBatches
                .Include(x => x.StudentGrades.Where(s => s.SemesterId == semesterId))
                .Include(x => x.StudentSemesterMarks.Where(s => s.SemesterId == semesterId))
                .Include(x => x.Student).ThenInclude(x => x.Sex)
                .Where(x => x.BatchId == batchId);

            if (sectionId != 0)
            {
                studentBatches = studentBatches.Where(x => x.SectionId == sectionId);
            }

            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
            var subjects = _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId).ToList();

            ViewBag.Subjects = subjects;
            ViewBag.Semesters = semesters; 
            ViewBag.SemesterId = semesterId;

            return View(studentBatches.ToList());
        }

        public IActionResult StudentDetails(int studentBatchId)
        {
            var studentBatch = _context.StudentBatches
                .Include(x => x.Student)
                .Include(x => x.StudentGrades)
                .Include(x => x.StudentSemesterMarks)
                .Include(x => x.StudentYearMarks)
                .FirstOrDefault(x => x.Id == studentBatchId);

           
            var semesters = _context.Semesters.Where(x => x.IsActive).ToList();

            var batch = _context.Batches.FirstOrDefault(x => x.Id == studentBatch.BatchId);
            ViewBag.Subjects = _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId).ToList();
            ViewBag.Semesters = semesters; 

            return PartialView("_StudentDetailsModal", studentBatch);
        }
        public IActionResult ProcessGrade(int? semesterId)
        {
            var session = _httpContext.HttpContext.Session;

            int batchId = session.GetInt32("BatchId") ?? 0;
            int sectionId = session.GetInt32("SectionId") ?? 0;
            int actionBy = _currentUser.GetActionBy();

            if (semesterId == null || semesterId == 0)
            {
                TempData["Error"] = "Invalid Semester!";
                return RedirectToAction("Index");
            }

           
            var batch = _context.Batches.FirstOrDefault(x => x.Id == batchId);
            var subjects = _context.Subjects
                .Where(x => x.GradeLevelId == batch.GradeLevelId)
                .ToList();
            int subjectCount = subjects.Count;

            var studentBatches = _context.StudentBatches
                .Include(x => x.StudentGrades)
                .Include(x => x.Student)
                .Where(x => x.BatchId == batchId && x.IsActive && !x.IsDeleted)
                .ToList();

            if (sectionId != 0)
                studentBatches = studentBatches.Where(x => x.SectionId == sectionId).ToList();

            var processed = studentBatches
                .Select(sb => new
                {
                    SB = sb.Id,
                    Total = sb.StudentGrades.Where(g =>g.SemesterId==semesterId && !g.IsDeleted ).Sum(g => g.Mark),
                    Average = subjectCount == 0
                             ? 0
                             : sb.StudentGrades.Where(g =>g.SemesterId == semesterId && !g.IsDeleted).Sum(g => g.Mark) / subjectCount
                })
                .OrderByDescending(x => x.Average)
                .ToList();

            int rankCounter = 1;
            double prevAvg = -1;
            int displayRank = 1;

            foreach (var item in processed)
            {
                if (item.Average != prevAvg)
                    displayRank = rankCounter;

                prevAvg = item.Average;

                SaveSemMark(
                    studentBatchId: item.SB,
                    semesterId: semesterId.Value,
                    total: item.Total,
                    average: item.Average,
                    rank: displayRank,
                    actionBy: actionBy
                );

                rankCounter++;
            }

            TempData["Success"] = "Semester marks processed successfully!";
            return RedirectToAction("Index");
        }

        private void SaveSemMark(int studentBatchId, int semesterId, double total, double average, int rank, int actionBy)
        {
            var semMark = _context.StudentSemesterMarks
                .FirstOrDefault(x => x.StudentBatchId == studentBatchId && x.SemesterId == semesterId);

            if (semMark == null)
            {
                semMark = new StudentSemesterMark
                {
                    StudentBatchId = studentBatchId,
                    SemesterId = semesterId,
                    TotalMark = total,
                    Average = average,
                    RankOfClass = rank,
                    RankOfBatch = rank,
                    AcademicStatusId = 1,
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
                semMark.RankOfClass = rank;
                semMark.RankOfBatch = rank;
                semMark.ActionBy = actionBy;
                semMark.IsActive = true;
                semMark.IsDeleted = false;
            }

            _context.SaveChanges();


            var allSemesters = _context.StudentSemesterMarks
                .Where(x => x.StudentBatchId == studentBatchId && !x.IsDeleted)
                .ToList();

            double yearTotal = allSemesters.Sum(x => x.TotalMark);
            double yearAvg = allSemesters.Count == 0
                            ? 0
                            : allSemesters.Sum(x => x.Average) / allSemesters.Count;

            var yearMark = _context.StudentYearMarks
                .FirstOrDefault(x => x.StudentBatchId == studentBatchId);

            if (yearMark == null)
            {
                yearMark = new StudentYearMark
                {
                    StudentBatchId = studentBatchId,
                    TotalMark = yearTotal,
                    Average = yearAvg,
                    AcademicStatusId = 1,
                    ActionBy = actionBy,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.StudentYearMarks.Add(yearMark);
            }
            else
            {
                yearMark.TotalMark = yearTotal;
                yearMark.Average = yearAvg;
                yearMark.ActionBy = actionBy;
                
            }

            _context.SaveChanges();
        }


        //private void SavesemMark(StudentBatch sb, int semesterId, double total, double average, int displayRank, int actionBy)
        //{
        //    var semesterMark = _context.StudentSemesterMarks
        //        .FirstOrDefault(s => s.StudentBatchId == sb.Id && s.SemesterId == semesterId);

        //    if (semesterMark != null)
        //    {
        //        semesterMark.TotalMark = total;
        //        semesterMark.Average = average;
        //        semesterMark.RankOfClass = displayRank;
        //        semesterMark.RankOfBatch = displayRank;
        //        semesterMark.ActionBy = actionBy;
        //    }
        //    else
        //    {
        //        _context.StudentSemesterMarks.Add(new StudentSemesterMark
        //        {
        //            StudentBatchId = sb.Id,
        //            SemesterId = semesterId,
        //            TotalMark = total,
        //            Average = average,
        //            RankOfClass = displayRank,
        //            RankOfBatch = displayRank,
        //            AcademicStatusId = 1,
        //            ActionBy = actionBy,
        //            IsActive = true,
        //            IsDeleted = false
        //        });
        //    }


        //    var semesterMarks = _context.StudentSemesterMarks
        //        .Where(s => s.StudentBatchId == sb.Id)
        //        .ToList();

        //    double yearTotal = semesterMarks.Sum(s => s.TotalMark);
        //    double yearAverage = semesterMarks.Count > 0 ? semesterMarks.Sum(s => s.Average) / semesterMarks.Count : 0;

        //    var yearMark = _context.StudentYearMarks.FirstOrDefault(y => y.StudentBatchId == sb.Id);
        //    if (yearMark != null)
        //    {
        //        yearMark.TotalMark = yearTotal;
        //        yearMark.Average = yearAverage;
        //        yearMark.ActionBy = actionBy;
        //    }
        //    else
        //    {
        //        _context.StudentYearMarks.Add(new StudentYearMark
        //        {
        //            StudentBatchId = sb.Id,
        //            TotalMark = yearTotal,
        //            Average = yearAverage,
        //            AcademicStatusId = 1,
        //            ActionBy = actionBy,
        //            IsActive = true,
        //            IsDeleted = false
        //        });
        //    }

        //    _context.SaveChanges();
        //}



        //if (batchId == 0)
        //{
        //    TempData["Error"] = "No batch selected.";
        //    return RedirectToAction("Index", "Batches");
        //}

        //var batch = _context.Batches.FirstOrDefault(b => b.Id == batchId);

        //ViewBag.BatchName = batch != null && batch.AcademicYear != null
        //    ? batch.AcademicYear.Name
        //    : "Unknown Batch";

        //var sections = _context.BatchSections
        //    .Where(s => s.BatchId == batchId && !s.IsDeleted)
        //    .OrderBy(s => s.Section) 
        //    .ToList();

        //var subjects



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



        // GET: StudentGrades/Details/5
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

        // GET: StudentGrades/Create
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

        // GET: StudentGrades/Edit/5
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

        // GET: StudentGrades/Delete/5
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

        // POST: StudentGrades/Delete/5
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
