using AIMS.Models;
using AIMS.Utilities;
using AIMS.ViewModels;
using LoginViewModel = AIMS.LoginViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Controllers;

public class StudentPortalController(AIMSContext context, IHttpContextAccessor httpContext, IWebHostEnvironment environment) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly IHttpContextAccessor _httpContext = httpContext;
    private readonly IWebHostEnvironment _environment = environment;

    private int? GetLoggedInStudentId() => _httpContext.HttpContext?.Session.GetInt32("StudentId");

    private async Task<StudentAccount> GetLoggedInAccountAsync()
    {
        var studentId = GetLoggedInStudentId();
        if (studentId == null) return null;

        return await _context.StudentAccounts
            .Include(sa => sa.Student).ThenInclude(s => s.Sex)
            .AsNoTracking()
            .FirstOrDefaultAsync(sa => sa.StudentId == studentId && !sa.IsDeleted);
    }

    [SkipThisTask]
    public IActionResult LogIn()
    {
        if (GetLoggedInStudentId() != null)
            return RedirectToAction(nameof(Index));

        return View(new LoginViewModel());
    }

    [HttpPost]
    [SkipThisTask]
    public async Task<IActionResult> LogIn(LoginViewModel login)
    {
        if (!ModelState.IsValid)
            return View(login);

        var account = await _context.StudentAccounts
            .Include(sa => sa.Student)
            .FirstOrDefaultAsync(sa => sa.UserName == login.UserName && !sa.IsDeleted);

        if (account == null)
        {
            TempData["Error"] = "Invalid username or password.";
            return View(login);
        }

        if (account.BlockEndDate > DateTime.Now)
        {
            TempData["Error"] = $"Your account is temporarily blocked until {account.BlockEndDate:dd MMM yyyy, hh:mm tt}.";
            return View(login);
        }

        if (account.Password != hu_utils.Password._one_way_encrypt(login.Password, account.Id))
        {
            account.FailureCount = (account.FailureCount ?? 0) + 1;
            const int maxAllowedFailures = 5;
            if (account.FailureCount >= maxAllowedFailures)
                account.BlockEndDate = DateTime.Now.AddMinutes(15);

            _context.Update(account);
            await _context.SaveChangesAsync();
            TempData["Error"] = "Invalid username or password.";
            return View(login);
        }

        if (!account.IsActive)
        {
            TempData["Error"] = account.LastLogon == null
                ? "Your account is not activated yet. Please contact the school office."
                : "Your account has been blocked. Please contact the school office.";
            return View(login);
        }

        account.FailureCount = 0;
        account.LastLogon = DateTime.Now;
        _context.Update(account);
        await _context.SaveChangesAsync();

        var session = _httpContext.HttpContext.Session;
        session.SetInt32("StudentId", account.StudentId);
        session.SetInt32("StudentAccountId", account.Id);
        session.SetString("StudentName", $"{account.Student.FirstName} {account.Student.MiddleName} {account.Student.LastName}".Trim());

        return RedirectToAction(nameof(Index));
    }

    [SkipThisTask]
    public IActionResult Logout()
    {
        var session = _httpContext.HttpContext.Session;
        session.Remove("StudentId");
        session.Remove("StudentAccountId");
        session.Remove("StudentName");
        return RedirectToAction(nameof(LogIn));
    }

    public async Task<IActionResult> Index()
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var studentId = account.StudentId;

        var batches = await _context.StudentBatches
            .Include(sb => sb.Batch).ThenInclude(b => b.GradeLevel)
            .Include(sb => sb.Batch).ThenInclude(b => b.AcademicYear)
            .Include(sb => sb.Section)
            .Include(sb => sb.StudentStatuse)
            .Include(sb => sb.StudentGrades.Where(g => !g.IsDeleted))
            .Where(sb => sb.StudentId == studentId && !sb.IsDeleted)
            .OrderByDescending(sb => sb.Id)
            .ToListAsync();

        var latestBatch = batches.FirstOrDefault();
        GradeCalculator.BatchGradeSummary? latestSummary = null;
        if (latestBatch?.Batch != null)
        {
            var semesters = await _context.Semesters.Where(s => s.IsActive).OrderBy(s => s.Id).ToListAsync();
            var subjects = await _context.Subjects
                .Where(s => s.GradeLevelId == latestBatch.Batch.GradeLevelId && !s.IsDeleted && s.IsActive)
                .ToListAsync();
            latestSummary = GradeCalculator.CalculateBatchSummary(latestBatch, subjects, semesters);
        }

        ViewBag.Batches = batches;
        ViewBag.LatestGradeSummary = latestSummary;
        ViewBag.Account = account;

        return View(account.Student);
    }

    public async Task<IActionResult> Grades()
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var semesters = await _context.Semesters.Where(s => s.IsActive).OrderBy(s => s.Id).ToListAsync();
        var studentBatches = await _context.StudentBatches
            .Include(sb => sb.Batch).ThenInclude(b => b.GradeLevel)
            .Include(sb => sb.Batch).ThenInclude(b => b.AcademicYear)
            .Include(sb => sb.Batch).ThenInclude(b => b.Steam)
            .Include(sb => sb.Section)
            .Include(sb => sb.StudentGrades.Where(g => !g.IsDeleted))
                .ThenInclude(g => g.Subject)
            .Where(sb => sb.StudentId == account.StudentId && !sb.IsDeleted)
            .OrderByDescending(sb => sb.Batch.AcademicYear.Name)
            .ThenByDescending(sb => sb.Id)
            .ToListAsync();

        var gradeLevelIds = studentBatches.Select(sb => sb.Batch.GradeLevelId).Distinct().ToList();
        var subjects = await _context.Subjects
            .Where(s => gradeLevelIds.Contains(s.GradeLevelId) && !s.IsDeleted && s.IsActive)
            .ToListAsync();

        var batchIds = studentBatches.Select(sb => sb.BatchId).Distinct().ToList();
        var peers = await _context.StudentBatches
            .Include(sb => sb.StudentGrades.Where(g => !g.IsDeleted))
            .Where(sb => batchIds.Contains(sb.BatchId) && !sb.IsDeleted && sb.IsActive)
            .ToListAsync();

        var batchSummaries = new Dictionary<int, GradeCalculator.BatchGradeSummary>();
        foreach (var peerGroup in peers.GroupBy(sb => sb.BatchId))
        {
            var gradeLevelId = studentBatches.FirstOrDefault(sb => sb.BatchId == peerGroup.Key)?.Batch?.GradeLevelId;
            if (!gradeLevelId.HasValue)
                continue;

            var gradeSubjects = subjects.Where(s => s.GradeLevelId == gradeLevelId.Value).ToList();
            var groupRankings = GradeCalculator.CalculateBatchRankings(peerGroup, gradeSubjects, semesters);
            foreach (var pair in groupRankings)
                batchSummaries[pair.Key] = pair.Value;
        }

        var model = new StudentTranscriptViewModel
        {
            Student = account.Student,
            Semesters = semesters,
            Subjects = subjects,
            StudentBatches = studentBatches,
            BatchSummaries = batchSummaries
        };

        return View(model);
    }

    public async Task<IActionResult> MySchedule(int? semesterId)
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var semesters = await _context.Semesters
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.Id)
            .ToListAsync();

        if (!semesterId.HasValue && semesters.Any())
            semesterId = semesters.First().Id;

        var studentBatch = await _context.StudentBatches
            .Include(sb => sb.Batch).ThenInclude(b => b.GradeLevel)
            .Include(sb => sb.Batch).ThenInclude(b => b.AcademicYear)
            .Include(sb => sb.Section)
            .Where(sb => sb.StudentId == account.StudentId && !sb.IsDeleted && sb.IsActive)
            .OrderByDescending(sb => sb.Id)
            .FirstOrDefaultAsync();

        ViewBag.Student = account.Student;
        ViewBag.StudentBatch = studentBatch;
        ViewBag.AllSemesters = semesters;
        ViewBag.ActiveSemesterId = semesterId;
        ViewBag.ActiveSemester = semesters.FirstOrDefault(s => s.Id == semesterId);
        ViewBag.CanManage = false;

        if (studentBatch?.SectionId == null || !semesterId.HasValue)
            return View(new List<ClassSchedule>());

        var schedules = await _context.ClassSchedules
            .Include(x => x.Subject)
            .Include(x => x.Semester)
            .Where(x => x.BatchId == studentBatch.BatchId &&
                        x.SectionId == studentBatch.SectionId &&
                        x.SemesterId == semesterId &&
                        !x.IsDeleted)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync();

        var allocations = await _context.InstructorAllocations
            .Include(a => a.User)
            .Where(a => a.BatchId == studentBatch.BatchId &&
                        a.SectionId == studentBatch.SectionId &&
                        a.SemesterId == semesterId &&
                        !a.IsDeleted)
            .ToListAsync();

        ViewBag.Allocations = allocations;
        return View(schedules);
    }

    public async Task<IActionResult> ChangePassword()
    {
        if (await GetLoggedInAccountAsync() == null)
            return RedirectToAction(nameof(LogIn));

        return View(new StudentChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(StudentChangePasswordViewModel model)
    {
        var studentId = GetLoggedInStudentId();
        if (studentId == null)
            return RedirectToAction(nameof(LogIn));

        var account = await _context.StudentAccounts
            .FirstOrDefaultAsync(sa => sa.StudentId == studentId && !sa.IsDeleted);
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        if (!ModelState.IsValid)
            return View(model);

        if (account.Password != hu_utils.Password._one_way_encrypt(model.CurrentPassword, account.Id))
        {
            ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
            return View(model);
        }

        account.Password = hu_utils.Password._one_way_encrypt(model.NewPassword, account.Id);
        account.FailureCount = 0;
        account.BlockEndDate = null;
        _context.Update(account);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your password has been changed successfully.";
        return RedirectToAction(nameof(ChangePassword));
    }

    public async Task<IActionResult> Materials(int? subjectId)
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var subjectIds = await GetStudentSubjectIdsAsync(account.StudentId);
        var subjects = await _context.Subjects
            .Include(s => s.GradeLevel)
            .Where(s => subjectIds.Contains(s.Id) && !s.IsDeleted)
            .OrderBy(s => s.Name)
            .ToListAsync();

        var materialsQuery = _context.Materials
            .Include(m => m.MaterialType)
            .Include(m => m.MaterialsFiles.Where(f => !f.IsDeleted && f.IsActive))
                .ThenInclude(f => f.FileType)
            .Where(m => !m.IsDeleted && m.IsActive && subjectIds.Contains(m.SubjectId));

        if (subjectId.HasValue && subjectId > 0)
            materialsQuery = materialsQuery.Where(m => m.SubjectId == subjectId);

        var materials = await materialsQuery
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync();

        ViewBag.Subjects = subjects;
        ViewBag.SubjectId = subjectId;
        ViewBag.Student = account.Student;

        return View(materials);
    }

    public async Task<IActionResult> DownloadMaterial(int id)
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var subjectIds = await GetStudentSubjectIdsAsync(account.StudentId);

        var file = await _context.MaterialsFiles
            .Include(f => f.Material)
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted && f.IsActive
                && f.Material != null && !f.Material.IsDeleted && f.Material.IsActive);

        if (file == null || !subjectIds.Contains(file.Material.SubjectId))
            return NotFound();

        string relative = file.Url.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
        string path = Path.Combine(_environment.WebRootPath, relative);
        if (!System.IO.File.Exists(path))
            return NotFound();

        return PhysicalFile(path, "application/octet-stream", file.Name);
    }

    private async Task<List<int>> GetStudentSubjectIdsAsync(int studentId)
    {
        var fromAllocations = await _context.AllocationStudents
            .Include(a => a.Allocation)
            .Include(a => a.StudentBatch)
            .Where(a => a.StudentBatch.StudentId == studentId
                && !a.IsDeleted && a.IsActive
                && !a.StudentBatch.IsDeleted)
            .Select(a => a.Allocation.SubjectId)
            .Distinct()
            .ToListAsync();

        var fromGrades = await _context.StudentGrades
            .Include(g => g.StudentBatch)
            .Where(g => g.StudentBatch.StudentId == studentId
                && !g.IsDeleted && !g.StudentBatch.IsDeleted)
            .Select(g => g.SubjectId)
            .Distinct()
            .ToListAsync();

        var subjectIds = fromAllocations.Union(fromGrades).Distinct().ToList();

        if (subjectIds.Any())
            return subjectIds;

        var gradeLevelIds = await _context.StudentBatches
            .Include(sb => sb.Batch)
            .Where(sb => sb.StudentId == studentId && !sb.IsDeleted && sb.IsActive)
            .Select(sb => sb.Batch.GradeLevelId)
            .Distinct()
            .ToListAsync();

        return await _context.Subjects
            .Where(s => gradeLevelIds.Contains(s.GradeLevelId) && !s.IsDeleted && s.IsActive)
            .Select(s => s.Id)
            .ToListAsync();
    }
    public async Task<IActionResult> Trainings()
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var trainings = await _context.Trainings
            .Where(t => t.IsActive && !t.IsDeleted)
            .OrderBy(t => t.Name)
            .ToListAsync();

        var enrolledTrainingIds = await _context.StudentTrainings
            .Where(st => st.StudentId == account.StudentId && !st.IsDeleted && st.IsActive)
            .Select(st => st.TrainingId)
            .ToListAsync();

        ViewBag.Student = account.Student;
        ViewBag.EnrolledTrainingIds = enrolledTrainingIds;

        return View(trainings);
    }

    [HttpPost]
    public async Task<IActionResult> EnrollTraining(int trainingId)
    {
        var account = await GetLoggedInAccountAsync();
        if (account == null)
            return RedirectToAction(nameof(LogIn));

        var training = await _context.Trainings.FindAsync(trainingId);
        if (training == null || !training.IsActive || training.IsDeleted)
        {
            TempData["Error"] = "The selected training is no longer available.";
            return RedirectToAction(nameof(Trainings));
        }

        var alreadyEnrolled = await _context.StudentTrainings
            .AnyAsync(st => st.StudentId == account.StudentId && st.TrainingId == trainingId && !st.IsDeleted && st.IsActive);

        if (!alreadyEnrolled)
        {
            var studentBatch = await _context.StudentBatches
                .Include(sb => sb.Batch)
                .Where(sb => sb.StudentId == account.StudentId && !sb.IsDeleted && sb.IsActive)
                .OrderByDescending(sb => sb.Id)
                .FirstOrDefaultAsync();
                
            var studentTraining = new StudentTraining
            {
                StudentId = account.StudentId,
                TrainingId = trainingId,
                RegisteredDate = DateTime.Now,
                IsActive = true,
                AcademicYearId = studentBatch?.Batch?.AcademicYearId ?? 0 // Note: Should probably get current active AcademicYear instead if student doesn't have an active batch
            };

            // If AcademicYearId is 0, we should fallback to the active academic year
            if (studentTraining.AcademicYearId == 0)
            {
                var activeYear = await _context.AcademicYears.FirstOrDefaultAsync(y => y.IsActive && !y.IsDeleted);
                if (activeYear != null)
                    studentTraining.AcademicYearId = activeYear.Id;
            }

            _context.StudentTrainings.Add(studentTraining);
            await _context.SaveChangesAsync();
            TempData["Success"] = "You have successfully enrolled in the training.";
        }

        if (!string.IsNullOrEmpty(training.ExternalLink))
        {
            return Redirect(training.ExternalLink);
        }

        return RedirectToAction(nameof(Trainings));
    }
}
