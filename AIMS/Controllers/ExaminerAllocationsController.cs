using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AIMS.Models;
using AIMS.Utilities;

namespace AIMS.Controllers;

public class ExaminerAllocationsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly HttpContextAccessor _httpContext = httpContext;
    private readonly CurrentUser _currentUser = currentUser;

    // ==========================================
    // Index — Dept Head view: allocations for a given exam session
    // ==========================================
    public async Task<IActionResult> Index(int? examSessionId)
    {
        HttpContext.Items["ShowBatchSelector"] = true;

        var session = _httpContext.HttpContext.Session;
        int batchId = session.GetInt32("BatchId") ?? 0;

        // If no examSessionId provided, redirect to the exam sessions list
        if (!examSessionId.HasValue || examSessionId.Value == 0)
        {
            TempData["Info"] = "Please select an Exam Session to manage its examiners.";
            return RedirectToAction("Index", "ExamSessions");
        }

        var examSession = await _context.ExamSessions
            .Include(x => x.Semester)
            .Include(x => x.Batch).ThenInclude(b => b.AcademicYear)
            .Include(x => x.Batch).ThenInclude(b => b.GradeLevel)
            .FirstOrDefaultAsync(x => x.Id == examSessionId.Value && !x.IsDeleted);

        if (examSession == null)
        {
            TempData["Error"] = "Exam session not found.";
            return RedirectToAction("Index", "ExamSessions");
        }

        var allocations = await _context.ExaminerAllocations
            .Where(x => x.ExamSessionId == examSessionId && !x.IsDeleted)
            .Include(x => x.Subject)
            .Include(x => x.Section)
            .Include(x => x.Examiner)
            .Include(x => x.ActionByNavigation)
            .OrderBy(x => x.Subject != null ? x.Subject.Name : "")
            .ToListAsync();

        // Dropdown data for Create modal
        var batch = await _context.Batches.FindAsync(examSession.BatchId);
        if (batch != null)
        {
            ViewBag.Sections = new SelectList(
                _context.BatchSections.Where(x => x.BatchId == batch.Id && !x.IsDeleted),
                "Id", "Section");
            ViewBag.Subjects = new SelectList(
                _context.Subjects.Where(x => x.GradeLevelId == batch.GradeLevelId && !x.IsDeleted),
                "Id", "Name");
        }
        else
        {
            ViewBag.Sections = new SelectList(Enumerable.Empty<SelectListItem>());
            ViewBag.Subjects = new SelectList(Enumerable.Empty<SelectListItem>());
        }

        var employees = _context.Employees
            .Where(x => !x.IsDeleted)
            .Select(s => new
            {
                s.Id,
                FullName = s.FirstName + " " + (s.MiddleName ?? "") + " " + (s.LastName ?? "")
            }).ToList();
        ViewBag.Examiners = new SelectList(employees, "Id", "FullName");

        ViewBag.ExamSession = examSession;

        return View(allocations);
    }

    // ==========================================
    // Create Examiner Allocation (AJAX Modal)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExaminerAllocation model)
    {
        model.ActionBy = _currentUser.GetActionBy();
        model.AllocatedDate = DateTime.Now;
        model.IsActive = true;
        model.IsDeleted = false;

        ModelState.Remove(nameof(model.ExamSession));
        ModelState.Remove(nameof(model.Subject));
        ModelState.Remove(nameof(model.Section));
        ModelState.Remove(nameof(model.Examiner));
        ModelState.Remove(nameof(model.ActionByNavigation));

        if (!ModelState.IsValid)
        {
            var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Json(new { success = false, message = "Validation failed: " + errors });
        }

        // Check for duplicate: same exam session + subject + section
        bool exists = await _context.ExaminerAllocations.AnyAsync(x =>
            x.ExamSessionId == model.ExamSessionId &&
            x.SubjectId == model.SubjectId &&
            x.SectionId == model.SectionId &&
            !x.IsDeleted && x.IsActive);

        if (exists)
        {
            return Json(new { success = false, message = "An examiner is already allocated for this subject and section in this exam session!" });
        }

        try
        {
            _context.ExaminerAllocations.Add(model);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Examiner allocated successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // Delete Allocation (Soft Delete)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var allocation = await _context.ExaminerAllocations.FindAsync(id);
        if (allocation == null)
            return Json(new { success = false, message = "Allocation not found." });

        try
        {
            allocation.IsDeleted = true;
            _context.Update(allocation);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Allocation removed successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // MyAllocations — Examiner/Instructor View
    // ==========================================
    public async Task<IActionResult> MyAllocations(int? semesterId)
    {
        int examinerId = _currentUser.GetUserId();

        // Get all semesters for filter
        var allSemesters = await _context.Semesters
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Name)
            .ToListAsync();
        ViewBag.AllSemesters = allSemesters;

        if (!semesterId.HasValue && allSemesters.Any())
        {
            semesterId = allSemesters.First().Id;
        }
        ViewBag.ActiveSemesterId = semesterId == 0 ? (int?)null : semesterId;

        // Query examiner allocations for this user
        // Use IQueryable to allow conditional Where without problematic casts
        IQueryable<ExaminerAllocation> query = _context.ExaminerAllocations
            .Where(x => x.ExaminerId == examinerId && !x.IsDeleted && x.IsActive);

        if (semesterId.HasValue && semesterId.Value != 0)
        {
            query = query.Where(x => x.ExamSession.SemesterId == semesterId.Value);
        }

        var allocations = await query
            .Include(x => x.ExamSession).ThenInclude(es => es.Semester)
            .Include(x => x.ExamSession).ThenInclude(es => es.Batch).ThenInclude(b => b.AcademicYear)
            .Include(x => x.ExamSession).ThenInclude(es => es.Batch).ThenInclude(b => b.GradeLevel)
            .Include(x => x.Subject)
            .Include(x => x.Section)
            .OrderBy(x => x.ExamDate)
            .ThenBy(x => x.StartTime)
            .ToListAsync();

        return View(allocations);
    }

    // ==========================================
    // Create External Examiner (AJAX)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateExternalExaminer(string firstName, string middleName, string lastName, string mobileNumber, string email, string password)
    {
        try
        {
            // Set some defaults if not provided from the UI
            var title = await _context.Titles.FirstOrDefaultAsync(x => !x.IsDeleted) ?? new Title { Name = "Mr" };
            var sex = await _context.Sexes.FirstOrDefaultAsync(x => !x.IsDeleted) ?? new Sex { Name = "Unknown" };
            var status = await _context.EmployeeStatuses.FirstOrDefaultAsync(x => !x.IsDeleted) ?? new EmployeeStatus { Name = "Active" };

            // Create Employee
            var employee = new Employee
            {
                FirstName = firstName,
                MiddleName = middleName ?? "",
                LastName = lastName ?? "",
                TitleId = title.Id > 0 ? title.Id : 1, // fallback
                SexId = sex.Id > 0 ? sex.Id : 1,
                StatusId = status.Id > 0 ? status.Id : 1,
                CreatedDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                ActionBy = _currentUser.GetActionBy()
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Create User account for the examiner to login
            var user = new User
            {
                EmployeeId = employee.Id,
                UserName = !string.IsNullOrEmpty(email) ? email : $"{firstName.ToLower()}{employee.Id}",
                Email = email,
                MobileNumber = mobileNumber ?? "",
                Password = "temp", // will encrypt below
                CreatedDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                Use2Fa = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Encrypt password
            user.Password = hu_utils.Password._one_way_encrypt(password, user.Id);
            _context.Update(user);
            await _context.SaveChangesAsync();

            string fullName = $"{employee.FirstName} {employee.MiddleName} {employee.LastName}".Trim();
            return Json(new { success = true, employeeId = employee.Id, fullName = fullName, message = "External Examiner created successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }
}
