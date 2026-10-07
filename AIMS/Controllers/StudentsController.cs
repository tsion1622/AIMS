using AIMS.Models;
using AIMS.Utilities;
using AIMS.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AIMS.Controllers
{
    public class StudentsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser, StudentManager sm, Configurations config) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext = httpContext;
        private readonly CurrentUser _currentUser = currentUser;
        private readonly StudentManager _sm = sm;
        private readonly Configurations _config = config;

        public IActionResult Index()
        {
            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            
            var query = _context.StudentBatches
                .Include(sb => sb.Student)
                .Where(sb => sb.BatchId == batchId && !sb.IsDeleted && !sb.Student.IsDeleted);

            ViewBag.TotalCount = query.Count();
            ViewBag.MaleCount = query.Count(x => x.Student.SexId == 1); // Assuming 1 is Male, 2 is Female
            ViewBag.FemaleCount = query.Count(x => x.Student.SexId == 2);

            ViewBag.Sexes = new SelectList(_context.Sexes.Where(x => !x.IsDeleted), "Id", "Name");
            ViewBag.Statuses = new SelectList(_context.StudentStatuses.Where(x => !x.IsDeleted), "Id", "Name");

            _config.changeMenuType((int)menuTypes.General);
            return View();
        }

        public async Task<IActionResult> Grade(int? id)
        {
            if (id == null)
            {
                id = HttpContext.Session.GetInt32("StudentId");
            }

            if (id == null) return RedirectToAction("Index");

            var student = await _context.Students
                .Include(s => s.StudentBatches.Where(sb => !sb.IsDeleted))
                    .ThenInclude(sb => sb.Batch)
                        .ThenInclude(b => b.GradeLevel)
                .Include(s => s.StudentBatches.Where(sb => !sb.IsDeleted))
                    .ThenInclude(sb => sb.Batch)
                        .ThenInclude(b => b.AcademicYear)
                .Include(s => s.StudentBatches.Where(sb => !sb.IsDeleted))
                    .ThenInclude(sb => sb.Batch)
                        .ThenInclude(b => b.Steam)
                .Include(s => s.StudentBatches.Where(sb => !sb.IsDeleted))
                    .ThenInclude(sb => sb.StudentGrades)
                .Include(s => s.StudentBatches.Where(sb => !sb.IsDeleted))
                    .ThenInclude(sb => sb.StudentSemesterMarks)
                .Include(s => s.StudentBatches.Where(sb => !sb.IsDeleted))
                    .ThenInclude(sb => sb.StudentYearMarks)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null || !student.StudentBatches.Any())
            {
                TempData["Error"] = "Student registration history not found!";
                return RedirectToAction("Details", new { id = id });
            }

            var semesters = _context.Semesters.Where(x => x.IsActive).OrderBy(x => x.Id).ToList();
            var gradeLevelIds = student.StudentBatches.Select(sb => sb.Batch.GradeLevelId).Distinct().ToList();
            var subjects = _context.Subjects
                .Where(s => gradeLevelIds.Contains(s.GradeLevelId) && !s.IsDeleted && s.IsActive)
                .ToList();

            var batchSummaries = BuildBatchSummaries(student.StudentBatches, subjects, semesters);
            ViewBag.Semesters = semesters;
            ViewBag.Subjects = subjects;
            ViewBag.BatchSummaries = batchSummaries;

            _config.changeMenuType((int)menuTypes.Student, student.Id.ToString(), student.FullName, "", "Code");

            return View(student);
        }

        private Dictionary<int, GradeCalculator.BatchGradeSummary> BuildBatchSummaries(
            IEnumerable<StudentBatch> batches,
            IEnumerable<Subject> subjects,
            IEnumerable<Semester> semesters)
        {
            var batchGroups = batches
                .Where(sb => !sb.IsDeleted && sb.Batch != null)
                .GroupBy(sb => sb.BatchId);

            var summaries = new Dictionary<int, GradeCalculator.BatchGradeSummary>();

            foreach (var group in batchGroups)
            {
                var gradeSubjects = subjects
                    .Where(s => s.GradeLevelId == group.First().Batch!.GradeLevelId)
                    .ToList();

                var groupRankings = GradeCalculator.CalculateBatchRankings(group, gradeSubjects, semesters);
                foreach (var pair in groupRankings)
                    summaries[pair.Key] = pair.Value;
            }

            return summaries;
        }

        private GradeCalculator.BatchGradeSummary? GetBatchGradeSummary(int studentBatchId, int? batchId = null)
        {
            var studentBatch = _context.StudentBatches
                .Include(sb => sb.Batch)
                .Include(sb => sb.StudentGrades.Where(g => !g.IsDeleted))
                .FirstOrDefault(sb => sb.Id == studentBatchId && !sb.IsDeleted);

            if (studentBatch?.Batch == null)
                return null;

            if (batchId.HasValue && studentBatch.BatchId != batchId.Value)
                return null;

            var semesters = _context.Semesters.Where(s => s.IsActive).OrderBy(s => s.Id).ToList();
            var subjects = _context.Subjects
                .Where(s => s.GradeLevelId == studentBatch.Batch.GradeLevelId && !s.IsDeleted && s.IsActive)
                .ToList();

            return GradeCalculator.CalculateBatchSummary(studentBatch, subjects, semesters);
        }

        [HttpPost]
        public IActionResult GetStudents(int? sexId, int? statusId)
        {
            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;

            string draw = Request.Form["draw"].FirstOrDefault();
            int start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            int length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            string searchValue = Request.Form["search[value]"].FirstOrDefault();

            if (batchId == 0)
            {
                return Ok(new { draw, recordsFiltered = 0, recordsTotal = 0, data = new List<object>() });
            }

            var query = _context.StudentBatches
                .Include(sb => sb.Student).ThenInclude(s => s.Sex)
                .Include(sb => sb.StudentStatuse)
                .Where(sb => sb.BatchId == batchId && !sb.IsDeleted && !sb.Student.IsDeleted);

            if (sectionId > 0) query = query.Where(sb => sb.SectionId == sectionId);
            else if (sectionId == -1) query = query.Where(sb => sb.SectionId == null);

            // Advanced Filtering
            if (sexId.HasValue && sexId > 0) query = query.Where(sb => sb.Student.SexId == sexId.Value);
            if (statusId.HasValue && statusId > 0) query = query.Where(sb => sb.StudentStatuseId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                query = query.Where(x =>
                    x.Student.FirstName.Contains(searchValue) ||
                    x.Student.MiddleName.Contains(searchValue) ||
                    x.Student.LastName.Contains(searchValue) ||
                    x.Student.IdNumber.Contains(searchValue));
            }

            int recordsFiltered = query.Count();

            int currentBatchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            var currentBatchInfo = _context.Batches.FirstOrDefault(b => b.Id == currentBatchId);
            int nextGradeId = 0;
            if (currentBatchInfo != null)
            {
                nextGradeId = _context.GradeLevels
                    .Where(g => g.PreviousGradeLevelId == currentBatchInfo.GradeLevelId && g.IsActive)
                    .Select(g => g.Id)
                    .FirstOrDefault();
            }

            var list = query
                .OrderBy(x => x.Student.FirstName)
                .Skip(start)
                .Take(length)
                .ToList();

            var semesters = _context.Semesters.Where(s => s.IsActive).OrderBy(s => s.Id).ToList();
            var gradeSubjects = currentBatchInfo != null
                ? _context.Subjects
                    .Where(s => s.GradeLevelId == currentBatchInfo.GradeLevelId && !s.IsDeleted && s.IsActive)
                    .ToList()
                : new List<Subject>();

            var data = list.Select(sb =>
            {
                var grades = _context.StudentGrades
                    .Where(g => g.StudentBatchId == sb.Id && !g.IsDeleted)
                    .ToList();

                var summary = GradeCalculator.CalculateBatchSummary(
                    new StudentBatch { Id = sb.Id, StudentGrades = grades },
                    gradeSubjects,
                    semesters);

                bool isFailed = summary.IsFailed;
                string statusName = summary.StatusName;
                double average = summary.YearAverage;
                bool canRegister = summary.IsComplete;

                int targetGradeId = !summary.IsComplete
                    ? 0
                    : isFailed ? (currentBatchInfo?.GradeLevelId ?? 0) : nextGradeId;

                bool isRegisteredNext = targetGradeId > 0 && _context.StudentBatches.Any(nextSb => 
                    nextSb.StudentId == sb.StudentId && 
                    nextSb.Id != sb.Id &&
                    _context.Batches.Any(b => b.Id == nextSb.BatchId && b.GradeLevelId == targetGradeId) && 
                    !nextSb.IsDeleted);

                return new
                {
                    sb.Student.Id,
                    sb.Student.IdNumber,
                    FullName = sb.Student.FirstName + " " + sb.Student.MiddleName + " " + sb.Student.LastName,
                    Sex = sb.Student.Sex != null ? sb.Student.Sex.Name : "N/A",
                    DateOfBirth = sb.Student.DateOfBirth,
                    Status = sb.StudentStatuse != null ? sb.StudentStatuse.Name : "N/A",
                    ImageUrl = _context.StudentImages.Where(i => i.StudentId == sb.StudentId && i.IsProfileImage && !i.IsDeleted).Select(i => i.ImageUrl).FirstOrDefault() ?? (sb.Student.Sex?.Name == "Female" ? "/content/img/female.png" : "/content/img/male.jpg"),
                    Average = Math.Round(average, 2),
                    AcademicStatus = statusName,
                    IsFailed = isFailed,
                    CanRegister = canRegister,
                    IsRegisteredNext = isRegisteredNext
                };
            }).ToList();

            return Ok(new
            {
                draw,
                recordsFiltered = recordsFiltered,
                recordsTotal = recordsFiltered,
                data = data
            });
        }
      
        public IActionResult Registration()
        {
            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;

            if (batchId == 0)
            {
                ViewBag.Message = "No batch selected.";
                return View();
            }

            var currentBatch = _context.Batches
                .Include(b => b.GradeLevel)
                .Include(b => b.AcademicYear)
                .Include(b => b.Steam)
                .Include(b => b.BatchSections)
                .FirstOrDefault(b => b.Id == batchId && !b.IsDeleted);

            if (currentBatch == null)
            {
                ViewBag.Message = "Batch not found.";
                return View();
            }

            var nextGrade = _context.GradeLevels
                .FirstOrDefault(g => g.PreviousGradeLevelId == currentBatch.GradeLevelId && g.IsActive);

            var nextBatches = new List<object>();
            var nextSections = new List<object>();

            if (nextGrade != null)
            {
                var batches = _context.Batches
                    .Where(b => b.GradeLevelId == nextGrade.Id && !b.IsDeleted /* && b.AcademicYearId >= currentBatch.AcademicYearId */)
                    .Include(b => b.Steam)
                    .Include(b => b.AcademicYear)
                    .Include(b => b.GradeLevel)
                    .Include(b => b.BatchSections)
                    .ToList();

                nextBatches = batches.Select(b => new
                {
                    b.Id,
                    GradeLevel = b.GradeLevel.Name,
                    Stream = b.Steam.Name,
                    AcademicYear = b.AcademicYear.Name
                }).ToList<object>();

                nextSections = batches
                    .SelectMany(b => b.BatchSections
                        .Where(s => !s.IsDeleted && s.IsActive)
                        .Select(s => new
                        {
                            s.Id,
                            s.Section,
                            BatchId = b.Id
                        }))
                    .ToList<object>();
            }

            ViewBag.CurrentBatch = new
            {
                currentBatch.Id,
                GradeLevel = currentBatch.GradeLevel.Name,
                Stream = currentBatch.Steam.Name,
                AcademicYear = currentBatch.AcademicYear.Name
            };

            ViewBag.NextGradeName = nextGrade?.Name ?? "";
            ViewBag.NextBatches = nextBatches;
            ViewBag.NextSections = nextSections;
            _config.changeMenuType((int)menuTypes.General);
            return View();
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var student = await _context.Students
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Nationality)
                .Include(s => s.Sex)
                .Include(s => s.StudentImages)
                .Include(s => s.StudentBatches)
                    .ThenInclude(sb => sb.Batch)
                        .ThenInclude(b => b.GradeLevel)
                .Include(s => s.StudentBatches)
                    .ThenInclude(sb => sb.Batch)
                        .ThenInclude(b => b.Steam)
                .Include(s => s.StudentBatches)
                    .ThenInclude(sb => sb.Batch)
                        .ThenInclude(b => b.AcademicYear)   
                .Include(s => s.StudentBatches)
                    .ThenInclude(sb => sb.Section)          
                .Include(s => s.StudentBatches)
                    .ThenInclude(sb => sb.ActionByNavigation)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            var _session = _httpContext.HttpContext.Session;
            _session.SetInt32("StudentId", student.Id);

            var activeBatches = student.StudentBatches
                .Where(sb => sb.IsActive)
                .OrderByDescending(sb => sb.Id)
                .ToList();
            var allRegistrations = student.StudentBatches
       .OrderByDescending(sb => sb.Id)
       .ToList();

            ViewBag.LatestId = allRegistrations.FirstOrDefault()?.Id;
            ViewBag.AllRegistrations = allRegistrations;
            ViewBag.ActiveImages = student.StudentImages
                .Where(img => img.IsActive && !img.IsDeleted)
                .ToList();
          

            int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;

            if (batchId == 0)
            {
                ViewBag.Message = "No batch selected.";
                return View();
            }

            var currentBatch = _context.Batches
               .Include(b => b.GradeLevel)
               .Include(b => b.AcademicYear)
               .Include(b => b.Steam)
               .Include(b => b.BatchSections)
               .FirstOrDefault(b => b.Id == batchId && !b.IsDeleted);

            if (currentBatch == null)
            {
                ViewBag.Message = "Batch not found.";
                return View();
            }


            var nextGrade = _context.GradeLevels
             .FirstOrDefault(g => g.PreviousGradeLevelId == currentBatch.GradeLevelId && g.IsActive);

            var nextBatches = new List<object>();
            var nextSections = new List<object>();

            if (nextGrade != null)
            {
                var batches = _context.Batches
                    .Where(b => b.GradeLevelId == nextGrade.Id && !b.IsDeleted /* && b.AcademicYearId >= currentBatch.AcademicYearId */)
                    .Include(b => b.Steam)
                    .Include(b => b.AcademicYear)
                    .Include(b => b.GradeLevel)
                    .Include(b => b.BatchSections)
                    .ToList();

                nextBatches = batches.Select(b => new
                {
                    b.Id,
                    GradeLevel = b.GradeLevel.Name,
                    Stream = b.Steam.Name,
                    AcademicYear = b.AcademicYear.Name
                }).ToList<object>();

                nextSections = batches
                    .SelectMany(b => b.BatchSections
                        .Where(s => !s.IsDeleted && s.IsActive)
                        .Select(s => new
                        {
                            s.Id,
                            s.Section,
                            BatchId = b.Id
                        }))
                    .ToList<object>();
            }

            ViewBag.CurrentBatch = new
            {
                currentBatch.Id,
                GradeLevel = currentBatch.GradeLevel.Name,
                Stream = currentBatch.Steam.Name,
                AcademicYear = currentBatch.AcademicYear.Name
            };

            ViewBag.NextGradeName = nextGrade?.Name ?? "";
            ViewBag.NextBatches = nextBatches;
            ViewBag.NextSections = nextSections;

            _config.changeMenuType((int)menuTypes.Student, id.ToString(), student.FullName, "", "Code");
            return View(student);
        }

        public IActionResult Create()
        {
            Student student = new Student();
            GetSelectLists(student);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdNumber,FirstName,MiddleName,LastName,SexId,DateOfBirth,NationalityId,ActionBy,CreatedDate,IsActive")] Student student)
        {
            var _session = _httpContext.HttpContext.Session;
            int? batchId = _session.GetInt32("BatchId");
            if (batchId == null)
                return RedirectToAction("Index");

            if (!string.IsNullOrEmpty(student.IdNumber) && _sm.IsStudentIdExist(student.IdNumber))
            {
                TempData["Error"] = $"Student with ID Number {student.IdNumber} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            if (_sm.IsStudentExist(student.FirstName, student.MiddleName, student.LastName))
            {
                TempData["Error"] = $"Student with Name {student.FirstName} {student.MiddleName} {student.LastName} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            student.CreatedDate = DateOnly.FromDateTime(DateTime.Now);
            student.ActionBy = _currentUser.GetActionBy();

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                int? sectionId = _session.GetInt32("SectionId") > 0 ? _session.GetInt32("SectionId") : null;
                _sm.AddBatch(student.Id, batchId.Value, sectionId);
                TempData["Success"] = "student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occurred while saving student. Please review your input.";
            GetSelectLists(student);
            return View(student);
        }
       
        private void GetSelectLists(Student model)
        {
            ViewData["NationalityId"] = new SelectList(_context.Countries.Where(x => x.IsDeleted == false), "Id", "Name", model.NationalityId);
            ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => x.IsDeleted == false), "Id", "Name",model.SexId);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            GetSelectLists(student); 
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdNumber,FirstName,MiddleName,LastName,SexId,DateOfBirth,NationalityId,ActionBy,CreatedDate,IsActive")] Student student)
        {
            if (id != student.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            if (_sm.IsStudentIdExist(id,student.IdNumber))
            {
                TempData["Error"] = $"Student with ID Number {student.IdNumber} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            if (_sm.IsStudentExist(id,student.FirstName, student.MiddleName, student.LastName))
            {
                TempData["Error"] = $"Student with Name {student.FirstName} {student.MiddleName} {student.LastName} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "Student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occurred while saving student. Please review your input.";
            GetSelectLists(student); 
            return View(student);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Students == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var student = await _context.Students
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Nationality)
                .Include(s => s.Sex)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Students == null)
            {
                return Problem("Entity set 'AIMSContext.Students'  is null.");
            }
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                 student.IsDeleted = true;
                _context.Update(student);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
          return _context.Students.Any(e => e.Id == id);
        }

        [HttpPost]
        public async Task<JsonResult> Import(IFormFile file)
        {
            var _session = _httpContext.HttpContext.Session;
            int? batchId = _session.GetInt32("BatchId");
            var importResults = new List<ImportErrorViewModel>();
            if (batchId == null)
            {
                importResults.Add(new ImportErrorViewModel
                {
                    Title = "Batch Not Selected",
                    Description = "Please select a batch before importing students.",
                    IsSuccess = false
                });
                return Json(importResults);
            }

            int? sectionId = _session.GetInt32("SectionId");
            if (sectionId == 0 || sectionId == -1)
                sectionId = null;

            if (file == null || file.Length == 0)
            {
                importResults.Add(new ImportErrorViewModel
                {
                    Title = "No File Selected",
                    Description = "Please select a valid file to import.",
                    IsSuccess=false
                });
                return Json(importResults);
            }

            string fileExtension = Path.GetExtension(file.FileName);
            if (fileExtension != ".xls" && fileExtension != ".xlsx")
            {
                importResults.Add(new ImportErrorViewModel
                {
                    Title = "Selected File is not Excel",
                    Description = "Please select a valid Excel file to import.",
                    IsSuccess = false
                });
                return Json(importResults);
            }

            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Imports", "Students", batchId.ToString());
            Directory.CreateDirectory(basePath);

            string filePath = Path.Combine(basePath, Path.GetFileName(file.FileName));

            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch
                {
                    throw;
                }
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var importResult = _sm.ImportStudents(filePath, batchId.Value, sectionId);
            importResults.AddRange(importResult);
            return Json(importResults);
        }
        [HttpPost]
        public JsonResult Search(string IdNumber, string FirstName, string MiddleName, string LastName)
        {
            var result = _context.Students
                .Where(x =>
                    (string.IsNullOrEmpty(IdNumber) || x.IdNumber == IdNumber) &&
                    (string.IsNullOrEmpty(FirstName) || x.FirstName.Contains(FirstName)) &&
                    (string.IsNullOrEmpty(MiddleName) || x.MiddleName.Contains(MiddleName)) &&
                    (string.IsNullOrEmpty(LastName) || x.LastName.Contains(LastName))
                )
                .Select(x => new
                {
                    StudentId = x.Id,   
                    IdNumber = x.IdNumber,
                    FirstName = x.FirstName,
                    MiddleName = x.MiddleName,
                    LastName = x.LastName,
                    Sex = x.Sex.Name,
                    IsActive = x.IsActive
                })
                .ToList();

            return Json(result);
        }

        [HttpPost]
        public JsonResult AddStudentToBatch(int studentId)
        {
            int? batchId = HttpContext.Session.GetInt32("BatchId");
            int? sectionId = HttpContext.Session.GetInt32("SectionId");

            if (batchId == null || batchId == 0)
                return Json(new { success = false, message = "Batch not selected" });

            var existing = _context.StudentBatches
                .FirstOrDefault(x =>
                    x.StudentId == studentId &&
                    x.BatchId == batchId &&
                    !x.IsDeleted
                );

            int activeStatusId = _context.StudentStatuses
                .Where(x => x.Name == "Active")
                .Select(x => x.Id)
                .FirstOrDefault();

            if (activeStatusId == 0)
                return Json(new { success = false, message = "Student status not configured" });

           
            if (existing != null)
            {
                existing.SectionId = sectionId > 0 ? sectionId : null;
                existing.StudentStatuseId = activeStatusId;
                existing.IsActive = true;
                existing.ActionBy = _currentUser.GetActionBy();

                _context.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Student section updated successfully"
                });
            }

           
            var studentBatch = new StudentBatch
            {
                StudentId = studentId,
                BatchId = batchId.Value,
                SectionId = sectionId > 0 ? sectionId : null,
                StudentStatuseId = activeStatusId,
                ActionBy = _currentUser.GetActionBy(),
                IsActive = true,
                IsDeleted = false
            };

            _context.StudentBatches.Add(studentBatch);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Student added to batch successfully"
            });
        }


        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return Json(new { success = false });

            student.IsActive = !student.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = student.IsActive });
        }

        [HttpPost]
        public async Task<IActionResult> UploadStudentImage(int studentId, string croppedImage)
        {
            if (string.IsNullOrEmpty(croppedImage))
                return Json(new { success = false, message = "No image data" });

            try
            {
                var student = await _context.Students
                    .Include(s => s.StudentImages)
                    .FirstOrDefaultAsync(s => s.Id == studentId);

                if (student == null) return Json(new { success = false, message = "Student not found" });

                // Deactivate old profile images
                var oldImages = student.StudentImages.Where(x => x.IsProfileImage && !x.IsDeleted).ToList();
                foreach (var img in oldImages)
                {
                    img.IsProfileImage = false;
                    img.IsActive = false;
                    img.IsDeleted = true;
                }

                // Process base64 image
                var base64Data = croppedImage.Split(',')[1];
                var binData = Convert.FromBase64String(base64Data);

                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/students");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}.jpg";
                var filePath = Path.Combine(uploads, fileName);
                
                await System.IO.File.WriteAllBytesAsync(filePath, binData);

                var studentImage = new StudentImage
                {
                    StudentId = studentId,
                    ImageUrl = "/uploads/students/" + fileName,
                    IsProfileImage = true,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.StudentImages.Add(studentImage);
                await _context.SaveChangesAsync();

                return RedirectToAction("Details", new { id = studentId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStudentImage(int imageId)
        {
            var image = await _context.StudentImages.FindAsync(imageId);
            if (image != null)
            {
                image.IsDeleted = true;
                image.IsActive = false;

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = image.StudentId });
        }

       
        [HttpPost]
        public JsonResult GetNextRegistrationInfo(int studentId)
        {
            var student = _context.Students.Find(studentId);
            if (student == null)
                return Json(new { success = false, message = "Student not found." });

            int sessionBatchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            var currentBatch = _context.StudentBatches
                .Include(sb => sb.Batch)
                    .ThenInclude(b => b.GradeLevel)
                .Include(sb => sb.Batch)
                    .ThenInclude(b => b.AcademicYear)
                .Include(sb => sb.Batch)
                    .ThenInclude(b => b.Steam)
                .FirstOrDefault(sb => sb.StudentId == studentId && sb.BatchId == sessionBatchId && !sb.IsDeleted)
                ?? _context.StudentBatches
                    .Include(sb => sb.Batch)
                        .ThenInclude(b => b.GradeLevel)
                    .Include(sb => sb.Batch)
                        .ThenInclude(b => b.AcademicYear)
                    .Include(sb => sb.Batch)
                        .ThenInclude(b => b.Steam)
                    .Where(sb => sb.StudentId == studentId && !sb.IsDeleted)
                    .OrderByDescending(sb => sb.Id)
                    .FirstOrDefault();

            if (currentBatch == null)
                return Json(new { success = false, message = "Student batch not found." });

            var summary = GetBatchGradeSummary(currentBatch.Id, currentBatch.BatchId);
            bool isFailed = summary?.IsFailed ?? false;
            bool canRegister = summary?.IsComplete ?? false;
            string statusName = summary?.StatusName ?? "Pending";
            double studentAverage = summary?.YearAverage ?? 0.0;

            if (!canRegister)
            {
                return Json(new
                {
                    success = false,
                    message = summary?.HasAnyGrades == true
                        ? "Student grades are incomplete. All subjects must be recorded for every semester before registration."
                        : "Student has no recorded grades yet. Registration is not allowed."
                });
            }

            var nextGrade = _context.GradeLevels
                .FirstOrDefault(g => g.PreviousGradeLevelId == currentBatch.Batch.GradeLevelId && g.IsActive);

            var targetGrade = isFailed ? currentBatch.Batch.GradeLevel : nextGrade;
            if (targetGrade == null)
                return Json(new { success = false, message = "Target grade level not found." });

            var targetBatches = _context.Batches
                .Where(b => b.GradeLevelId == targetGrade.Id && !b.IsDeleted)
                .Include(b => b.Steam)
                .Include(b => b.AcademicYear)
                .Include(b => b.GradeLevel)
                .Include(b => b.BatchSections)
                .ToList();

            var batches = targetBatches.Select(b => new
            {
                b.Id,
                GradeLevel = b.GradeLevel.Name,
                Stream = b.Steam.Name,
                AcademicYear = b.AcademicYear.Name
            }).ToList();

            var sections = targetBatches
                .SelectMany(b => b.BatchSections
                    .Where(s => !s.IsDeleted && s.IsActive)
                    .Select(s => new
                    {
                        s.Id,
                        s.Section,
                        BatchId = b.Id
                    }))
                .ToList();

            var alreadyRegistered = _context.StudentBatches
                .Any(sb => sb.StudentId == studentId &&
                           !sb.IsDeleted &&
                           sb.Id != currentBatch.Id &&
                           _context.Batches.Any(b => b.Id == sb.BatchId && b.GradeLevelId == targetGrade.Id));

            return Json(new
            {
                success = true,
                isFailed = isFailed,
                statusName = statusName,
                average = Math.Round(studentAverage, 2),
                gradeName = targetGrade.Name,
                batches = batches,
                sections = sections,
                alreadyRegistered = alreadyRegistered
            });
        }


        [HttpPost]
        public JsonResult RegisterToNextGrade(int studentId, int batchId, int sectionId)
        {
            var batch = _context.Batches
                .Include(b => b.BatchSections)
                .Include(b => b.GradeLevel)
                .FirstOrDefault(b => b.Id == batchId && !b.IsDeleted);

            if (batch == null)
                return Json(new { success = false, message = "Target batch not found." });

            int sessionBatchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
            var currentBatch = _context.StudentBatches
                .Include(sb => sb.Batch)
                .FirstOrDefault(sb => sb.StudentId == studentId && sb.BatchId == sessionBatchId && !sb.IsDeleted)
                ?? _context.StudentBatches
                    .Include(sb => sb.Batch)
                    .Where(sb => sb.StudentId == studentId && !sb.IsDeleted)
                    .OrderByDescending(sb => sb.Id)
                    .FirstOrDefault();

            if (currentBatch?.Batch == null)
                return Json(new { success = false, message = "Current student batch not found." });

            var summary = GetBatchGradeSummary(currentBatch.Id, currentBatch.BatchId);
            if (summary == null || !summary.HasAnyGrades)
                return Json(new { success = false, message = "Student has no recorded grades yet. Registration is not allowed." });

            if (!summary.IsComplete)
                return Json(new { success = false, message = "Student grades are incomplete. All subjects must be recorded for every semester before registration." });

            var nextGrade = _context.GradeLevels
                .FirstOrDefault(g => g.PreviousGradeLevelId == currentBatch.Batch.GradeLevelId && g.IsActive);

            if (summary.IsFailed)
            {
                if (batch.GradeLevelId != currentBatch.Batch.GradeLevelId)
                    return Json(new { success = false, message = "Student failed (average below 50) and must repeat the same grade. Promotion to the next class is not allowed." });
            }
            else if (nextGrade == null)
            {
                return Json(new { success = false, message = "No next grade level is configured for promotion." });
            }
            else if (batch.GradeLevelId != nextGrade.Id)
            {
                return Json(new { success = false, message = "Passed students can only be registered to the next grade level." });
            }

            var section = batch.BatchSections.FirstOrDefault(s => s.Id == sectionId && s.IsActive && !s.IsDeleted);
            if (section == null)
                return Json(new { success = false, message = "Section not found or inactive." });

            var activeStatus = _context.StudentStatuses.FirstOrDefault(s => s.Name == "Active");
            if (activeStatus == null)
                return Json(new { success = false, message = "Active student status not found." });

            var exists = _context.StudentBatches.Any(sb =>
                sb.StudentId == studentId &&
                sb.BatchId == batch.Id &&
                sb.SectionId == sectionId &&
                !sb.IsDeleted);

            if (exists)
                return Json(new { success = false, message = "Student already registered in this batch and section." });

            var alreadyInGradeLevel = _context.StudentBatches.Any(sb =>
                sb.StudentId == studentId &&
                !sb.IsDeleted &&
                sb.Id != currentBatch.Id &&
                _context.Batches.Any(b => b.Id == sb.BatchId && b.GradeLevelId == batch.GradeLevelId));

            if (alreadyInGradeLevel)
                return Json(new { success = false, message = "Student is already registered in this grade level. Duplicate registration is not allowed." });

            _context.StudentBatches.Add(new StudentBatch
            {
                StudentId = studentId,
                BatchId = batch.Id,
                SectionId = sectionId,
                StudentStatuseId = activeStatus.Id,
                IsActive = true,
                IsDeleted = false,
                ActionBy = _currentUser.GetActionBy()
            });

            _context.SaveChanges();
            TempData["RegisteredStudentId"] = studentId;

            return Json(new { success = true, message = "Student registered successfully." });
        }


    }
}
