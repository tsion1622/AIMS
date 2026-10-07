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

public class ExamSessionsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly HttpContextAccessor _httpContext = httpContext;
    private readonly CurrentUser _currentUser = currentUser;

    // ==========================================
    // Index — List Exam Sessions for Current Batch
    // ==========================================
    public IActionResult Index(int? semesterId)
    {
        HttpContext.Items["ShowBatchSelector"] = true;
        var session = _httpContext.HttpContext.Session;
        int batchId = session.GetInt32("BatchId") ?? 0;


        if (batchId == 0)
        {
            TempData["Info"] = "Please select a batch first.";
        }

        // All semesters for filter tabs
        var allSemesters = _context.Semesters.Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();
        ViewBag.AllSemesters = allSemesters;

        if (!semesterId.HasValue && allSemesters.Any())
        {
            semesterId = allSemesters.First().Id;
        }
        ViewBag.ActiveSemesterId = semesterId == 0 ? (int?)null : semesterId;

        // Query exam sessions
        var query = _context.ExamSessions
            .Where(x => x.BatchId == batchId && !x.IsDeleted);

        if (semesterId.HasValue && semesterId.Value != 0)
        {
            query = query.Where(x => x.SemesterId == semesterId.Value);
        }

        var examSessions = query
            .Include(x => x.Semester)
            .Include(x => x.Batch).ThenInclude(b => b.AcademicYear)
            .Include(x => x.Batch).ThenInclude(b => b.GradeLevel)
            .Include(x => x.ActionByNavigation)
            .Include(x => x.ExaminerAllocations.Where(a => !a.IsDeleted))
            .OrderByDescending(x => x.CreatedDate)
            .ToList();

        // Dropdown data for Create modal
        ViewBag.Semesters = new SelectList(allSemesters, "Id", "Name");
        ViewBag.BatchId = batchId;

        return View(examSessions);
    }

    // ==========================================
    // Create Exam Session (AJAX Modal)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExamSession model)
    {
        var session = _httpContext.HttpContext.Session;
        int batchId = session.GetInt32("BatchId") ?? 0;

        if (batchId == 0)
            return Json(new { success = false, message = "No batch selected. Please select a batch first." });

        model.BatchId = batchId;
        model.ActionBy = _currentUser.GetActionBy();
        model.CreatedDate = DateTime.Now;
        model.IsActive = true;
        model.IsDeleted = false;

        ModelState.Remove(nameof(model.Batch));
        ModelState.Remove(nameof(model.Semester));
        ModelState.Remove(nameof(model.ActionByNavigation));
        ModelState.Remove(nameof(model.ExaminerAllocations));

        if (!ModelState.IsValid)
        {
            var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Json(new { success = false, message = "Validation failed: " + errors });
        }

        // Check for duplicate name in same batch + semester
        bool exists = await _context.ExamSessions.AnyAsync(x =>
            x.BatchId == batchId &&
            x.SemesterId == model.SemesterId &&
            x.Name.ToLower() == model.Name.ToLower() &&
            !x.IsDeleted);

        if (exists)
        {
            return Json(new { success = false, message = "An exam session with this name already exists for this batch and semester!" });
        }

        try
        {
            _context.ExamSessions.Add(model);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Exam session created successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // Get Exam Session JSON (For Edit Modal)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> GetExamSession(int id)
    {
        var s = await _context.ExamSessions.FindAsync(id);
        if (s == null)
            return Json(new { success = false, message = "Not found" });

        return Json(new
        {
            success = true,
            id = s.Id,
            name = s.Name,
            semesterId = s.SemesterId,
            startDate = s.StartDate?.ToString("yyyy-MM-dd"),
            endDate = s.EndDate?.ToString("yyyy-MM-dd"),
            description = s.Description
        });
    }

    // ==========================================
    // Edit Exam Session (AJAX Modal)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ExamSession model)
    {
        var existing = await _context.ExamSessions.FindAsync(model.Id);
        if (existing == null)
            return Json(new { success = false, message = "Exam session not found." });

        existing.Name = model.Name;
        existing.SemesterId = model.SemesterId;
        existing.StartDate = model.StartDate;
        existing.EndDate = model.EndDate;
        existing.Description = model.Description;

        ModelState.Remove(nameof(model.Batch));
        ModelState.Remove(nameof(model.Semester));
        ModelState.Remove(nameof(model.ActionByNavigation));
        ModelState.Remove(nameof(model.ExaminerAllocations));

        if (!ModelState.IsValid)
        {
            var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Json(new { success = false, message = "Validation failed: " + errors });
        }

        try
        {
            _context.Update(existing);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Exam session updated successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // Delete Exam Session (Soft Delete)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var examSession = await _context.ExamSessions
            .Include(x => x.ExaminerAllocations.Where(a => !a.IsDeleted))
            .FirstOrDefaultAsync(x => x.Id == id);

        if (examSession == null)
            return Json(new { success = false, message = "Exam session not found." });

        if (examSession.ExaminerAllocations.Any())
            return Json(new { success = false, message = "Cannot delete: this session has examiner allocations. Remove them first." });

        try
        {
            examSession.IsDeleted = true;
            _context.Update(examSession);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Exam session deleted successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }
}
