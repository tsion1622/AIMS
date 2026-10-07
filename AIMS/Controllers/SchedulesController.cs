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

public class SchedulesController(AIMSContext context, CurrentUser currentUser, Configurations config) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly CurrentUser _currentUser = currentUser;
    private readonly Configurations _config = config;

    // ==========================================
    // Department Head View
    // ==========================================
    public async Task<IActionResult> DepartmentHead(int? batchId, int? sectionId, int? semesterId)
    {
        // Check session context if parameter is null
        var session = HttpContext.Session;
        int activeBatchId = batchId ?? session.GetInt32("BatchId") ?? 0;
        int activeSectionId = sectionId ?? session.GetInt32("SectionId") ?? 0;
        int activeSemesterId = semesterId ?? session.GetInt32("SemesterId") ?? 0;

        // Save back to session to preserve context
        if (activeBatchId > 0) session.SetInt32("BatchId", activeBatchId);
        if (activeSectionId > 0) session.SetInt32("SectionId", activeSectionId);
        if (activeSemesterId > 0) session.SetInt32("SemesterId", activeSemesterId);

        // Fetch Dropdowns
        ViewBag.Batches = new SelectList(await _context.Batches
            .Where(b => !b.IsDeleted && b.IsActive)
            .Include(b => b.AcademicYear)
            .Include(b => b.GradeLevel)
            .Select(b => new {
                Id = b.Id,
                Name = $"{b.GradeLevel.Name} - {b.AcademicYear.Name} ({b.AdmissionType.Name})"
            }).ToListAsync(), "Id", "Name", activeBatchId);

        if (activeBatchId > 0)
        {
            ViewBag.Sections = new SelectList(await _context.BatchSections
                .Where(s => s.BatchId == activeBatchId && !s.IsDeleted && s.IsActive)
                .ToListAsync(), "Id", "Section", activeSectionId);

            var activeBatch = await _context.Batches.FindAsync(activeBatchId);
            if (activeBatch != null)
            {
                ViewBag.Subjects = new SelectList(await _context.Subjects
                    .Where(s => s.GradeLevelId == activeBatch.GradeLevelId && !s.IsDeleted && s.IsActive)
                    .ToListAsync(), "Id", "Name");
            }
        }
        else
        {
            ViewBag.Sections = new SelectList(Enumerable.Empty<SelectListItem>());
            ViewBag.Subjects = new SelectList(Enumerable.Empty<SelectListItem>());
        }

        ViewBag.Semesters = new SelectList(await _context.Semesters
            .Where(s => !s.IsDeleted && s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync(), "Id", "Name", activeSemesterId);

        ViewBag.Instructors = new SelectList(await _context.Employees
            .Where(e => !e.IsDeleted && e.IsActive)
            .Select(e => new {
                Id = e.Id,
                FullName = $"{e.FirstName} {e.MiddleName} {e.LastName}"
            }).ToListAsync(), "Id", "FullName");

        // Query Schedules
        var query = _context.Schedules
            .Include(s => s.Batch).ThenInclude(b => b.AcademicYear)
            .Include(s => s.Batch).ThenInclude(b => b.GradeLevel)
            .Include(s => s.Section)
            .Include(s => s.Subject)
            .Include(s => s.Semester)
            .Include(s => s.Instructor)
            .Where(s => !s.IsDeleted);

        if (activeBatchId > 0) query = query.Where(s => s.BatchId == activeBatchId);
        if (activeSectionId > 0) query = query.Where(s => s.SectionId == activeSectionId);
        if (activeSemesterId > 0) query = query.Where(s => s.SemesterId == activeSemesterId);

        var list = await query.OrderBy(s => s.ScheduleDate).ThenBy(s => s.StartTime).ToListAsync();

        // Extra details for UI Context
        ViewBag.ActiveBatchId = activeBatchId;
        ViewBag.ActiveSectionId = activeSectionId;
        ViewBag.ActiveSemesterId = activeSemesterId;

        _config.changeMenuType((int)menuTypes.General);
        return View(list);
    }

    // ==========================================
    // Create Schedule Action (AJAX Modal)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Schedule model)
    {
        model.ActionBy = _currentUser.GetActionBy();
        model.CreatedDate = DateTime.Now;
        model.IsActive = true;
        model.IsDeleted = false;

        // Clean model state validation for navigation properties
        ModelState.Remove(nameof(model.Batch));
        ModelState.Remove(nameof(model.Section));
        ModelState.Remove(nameof(model.Subject));
        ModelState.Remove(nameof(model.Semester));
        ModelState.Remove(nameof(model.Instructor));
        ModelState.Remove(nameof(model.ActionByNavigation));

        if (!ModelState.IsValid)
        {
            var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Json(new { success = false, message = "Validation failed: " + errors });
        }

        // Check for time collision for the same room
        bool roomCollision = await _context.Schedules.AnyAsync(s => 
            !s.IsDeleted && s.IsActive &&
            s.ScheduleDate == model.ScheduleDate &&
            s.Room.ToLower() == model.Room.ToLower() &&
            ((model.StartTime >= s.StartTime && model.StartTime < s.EndTime) || 
             (model.EndTime > s.StartTime && model.EndTime <= s.EndTime) ||
             (s.StartTime >= model.StartTime && s.StartTime < model.EndTime)));

        if (roomCollision)
        {
            return Json(new { success = false, message = "Time collision detected! Room is already booked for this time slot." });
        }

        // Check for instructor scheduling collision
        bool instructorCollision = await _context.Schedules.AnyAsync(s =>
            !s.IsDeleted && s.IsActive &&
            s.ScheduleDate == model.ScheduleDate &&
            s.InstructorId == model.InstructorId &&
            ((model.StartTime >= s.StartTime && model.StartTime < s.EndTime) || 
             (model.EndTime > s.StartTime && model.EndTime <= s.EndTime) ||
             (s.StartTime >= model.StartTime && s.StartTime < model.EndTime)));

        if (instructorCollision)
        {
            return Json(new { success = false, message = "Instructor collision detected! The instructor is already scheduled for another session at this time." });
        }

        try
        {
            _context.Schedules.Add(model);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Schedule created successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error saving schedule: " + ex.Message });
        }
    }

    // ==========================================
    // Edit Schedule Action (AJAX Modal)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Schedule model)
    {
        var existing = await _context.Schedules.FindAsync(model.Id);
        if (existing == null)
        {
            return Json(new { success = false, message = "Schedule not found." });
        }

        existing.SubjectId = model.SubjectId;
        existing.InstructorId = model.InstructorId;
        existing.ScheduleType = model.ScheduleType;
        existing.ScheduleDate = model.ScheduleDate;
        existing.StartTime = model.StartTime;
        existing.EndTime = model.EndTime;
        existing.Room = model.Room;
        existing.Remarks = model.Remarks;
        existing.ActionBy = _currentUser.GetActionBy();

        ModelState.Remove(nameof(model.Batch));
        ModelState.Remove(nameof(model.Section));
        ModelState.Remove(nameof(model.Subject));
        ModelState.Remove(nameof(model.Semester));
        ModelState.Remove(nameof(model.Instructor));
        ModelState.Remove(nameof(model.ActionByNavigation));

        if (!ModelState.IsValid)
        {
            var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Json(new { success = false, message = "Validation failed: " + errors });
        }

        // Room collision (excluding current ID)
        bool roomCollision = await _context.Schedules.AnyAsync(s => 
            s.Id != model.Id && !s.IsDeleted && s.IsActive &&
            s.ScheduleDate == model.ScheduleDate &&
            s.Room.ToLower() == model.Room.ToLower() &&
            ((model.StartTime >= s.StartTime && model.StartTime < s.EndTime) || 
             (model.EndTime > s.StartTime && model.EndTime <= s.EndTime) ||
             (s.StartTime >= model.StartTime && s.StartTime < model.EndTime)));

        if (roomCollision)
        {
            return Json(new { success = false, message = "Time collision detected! Room is already booked for this time slot." });
        }

        // Instructor collision (excluding current ID)
        bool instructorCollision = await _context.Schedules.AnyAsync(s =>
            s.Id != model.Id && !s.IsDeleted && s.IsActive &&
            s.ScheduleDate == model.ScheduleDate &&
            s.InstructorId == model.InstructorId &&
            ((model.StartTime >= s.StartTime && model.StartTime < s.EndTime) || 
             (model.EndTime > s.StartTime && model.EndTime <= s.EndTime) ||
             (s.StartTime >= model.StartTime && s.StartTime < model.EndTime)));

        if (instructorCollision)
        {
            return Json(new { success = false, message = "Instructor collision detected! The instructor is already scheduled for another session at this time." });
        }

        try
        {
            _context.Update(existing);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Schedule updated successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error updating schedule: " + ex.Message });
        }
    }

    // ==========================================
    // Delete Schedule Action (AJAX Post)
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var schedule = await _context.Schedules.FindAsync(id);
        if (schedule == null)
        {
            return Json(new { success = false, message = "Schedule not found." });
        }

        try
        {
            schedule.IsDeleted = true;
            _context.Update(schedule);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Schedule deleted successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error deleting schedule: " + ex.Message });
        }
    }

    // ==========================================
    // Get Schedule Details JSON (For Edit Modal)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> GetSchedule(int id)
    {
        var s = await _context.Schedules.FindAsync(id);
        if (s == null)
        {
            return Json(new { success = false, message = "Not found" });
        }
        return Json(new {
            success = true,
            id = s.Id,
            batchId = s.BatchId,
            sectionId = s.SectionId,
            subjectId = s.SubjectId,
            semesterId = s.SemesterId,
            instructorId = s.InstructorId,
            scheduleType = s.ScheduleType,
            scheduleDate = s.ScheduleDate.ToString("yyyy-MM-dd"),
            startTime = s.StartTime.ToString(@"hh\:mm"),
            endTime = s.EndTime.ToString(@"hh\:mm"),
            room = s.Room,
            remarks = s.Remarks
        });
    }

    // ==========================================
    // Instructor Schedule View
    // ==========================================
    public async Task<IActionResult> Instructor(int? semesterId)
    {
        int instructorId = _currentUser.GetUserId(); // Retrieve mapped Employee ID

        var query = _context.Schedules
            .Include(s => s.Batch).ThenInclude(b => b.AcademicYear)
            .Include(s => s.Batch).ThenInclude(b => b.GradeLevel)
            .Include(s => s.Section)
            .Include(s => s.Subject)
            .Include(s => s.Semester)
            .Where(s => s.InstructorId == instructorId && !s.IsDeleted && s.IsActive);

        if (semesterId.HasValue && semesterId.Value > 0)
        {
            query = query.Where(s => s.SemesterId == semesterId.Value);
        }

        var list = await query.OrderBy(s => s.ScheduleDate).ThenBy(s => s.StartTime).ToListAsync();

        ViewBag.Semesters = new SelectList(await _context.Semesters
            .Where(s => !s.IsDeleted && s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync(), "Id", "Name", semesterId);

        _config.changeMenuType((int)menuTypes.General);
        return View(list);
    }
}
