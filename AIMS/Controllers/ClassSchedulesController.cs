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

public class ClassSchedulesController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly HttpContextAccessor _httpContext = httpContext;
    private readonly CurrentUser _currentUser = currentUser;

    private async Task<List<Semester>> GetActiveSemestersAsync()
        => await _context.Semesters
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.Id)
            .ToListAsync();

    private async Task<(bool Success, string Message)> ValidateScheduleBlockAsync(ClassSchedule model, int? excludeId = null)
    {
        if (model.StartTime >= model.EndTime)
            return (false, "End Time must be after Start Time.");

        bool sectionConflict = await _context.ClassSchedules.AnyAsync(x =>
            x.Id != excludeId &&
            x.BatchId == model.BatchId &&
            x.SectionId == model.SectionId &&
            x.SemesterId == model.SemesterId &&
            x.DayOfWeek == model.DayOfWeek &&
            !x.IsDeleted &&
            x.StartTime < model.EndTime && x.EndTime > model.StartTime);

        if (sectionConflict)
            return (false, $"Conflict in {await GetSemesterNameAsync(model.SemesterId)}: this section already has a class at this time.");

        var instructorAllocation = await _context.InstructorAllocations
            .FirstOrDefaultAsync(a => a.BatchId == model.BatchId &&
                                      a.SectionId == model.SectionId &&
                                      a.SemesterId == model.SemesterId &&
                                      a.SubjectId == model.SubjectId &&
                                      !a.IsDeleted);

        if (instructorAllocation == null)
            return (false, $"No instructor is allocated for this subject in {await GetSemesterNameAsync(model.SemesterId)}.");

        int instructorId = instructorAllocation.UserId;
        var instructorSectionSubjects = await _context.InstructorAllocations
            .Where(a => a.UserId == instructorId && a.SemesterId == model.SemesterId && !a.IsDeleted)
            .Select(a => new { a.SectionId, a.SubjectId })
            .ToListAsync();

        foreach (var iss in instructorSectionSubjects)
        {
            bool instructorConflict = await _context.ClassSchedules.AnyAsync(x =>
                x.Id != excludeId &&
                x.SectionId == iss.SectionId &&
                x.SubjectId == iss.SubjectId &&
                x.SemesterId == model.SemesterId &&
                x.DayOfWeek == model.DayOfWeek &&
                !x.IsDeleted &&
                x.StartTime < model.EndTime && x.EndTime > model.StartTime);

            if (instructorConflict)
            {
                var instructorName = await _context.Employees
                    .Where(e => e.Id == instructorId)
                    .Select(e => e.FirstName + " " + e.LastName)
                    .FirstOrDefaultAsync();

                return (false, $"Conflict in {await GetSemesterNameAsync(model.SemesterId)}: instructor ({instructorName}) is already teaching at this time.");
            }
        }

        if (!string.IsNullOrWhiteSpace(model.Room))
        {
            bool roomConflict = await _context.ClassSchedules.AnyAsync(x =>
                x.Id != excludeId &&
                x.SemesterId == model.SemesterId &&
                x.DayOfWeek == model.DayOfWeek &&
                x.Room.ToLower() == model.Room.ToLower() &&
                !x.IsDeleted &&
                x.StartTime < model.EndTime && x.EndTime > model.StartTime);

            if (roomConflict)
                return (false, $"Conflict in {await GetSemesterNameAsync(model.SemesterId)}: room '{model.Room}' is already booked at this time.");
        }

        return (true, "");
    }

    private async Task<string> GetSemesterNameAsync(int semesterId)
        => await _context.Semesters.Where(s => s.Id == semesterId).Select(s => s.Name).FirstOrDefaultAsync() ?? "semester";

    // ==========================================
    // Index — Timetable UI for selected Section
    // ==========================================
    public async Task<IActionResult> Index(int? semesterId)
    {
        HttpContext.Items["ShowBatchSelector"] = true;

        var session = _httpContext.HttpContext.Session;
        int batchId = session.GetInt32("BatchId") ?? 0;
        int sectionId = session.GetInt32("SectionId") ?? 0;

        var allSemesters = await GetActiveSemestersAsync();
        ViewBag.AllSemesters = allSemesters;

        if (!semesterId.HasValue && allSemesters.Any())
            semesterId = allSemesters.First().Id;

        ViewBag.ActiveSemesterId = semesterId;
        ViewBag.ActiveSemester = allSemesters.FirstOrDefault(s => s.Id == semesterId);

        if (batchId == 0 || sectionId == 0)
        {
            TempData["Info"] = "Please select a Batch and Section first.";
            return View(Enumerable.Empty<ClassSchedule>());
        }

        var batch = await _context.Batches
            .Include(b => b.AcademicYear)
            .Include(b => b.GradeLevel)
            .FirstOrDefaultAsync(b => b.Id == batchId);

        var section = await _context.BatchSections
            .FirstOrDefaultAsync(s => s.Id == sectionId);

        ViewBag.Batch = batch;
        ViewBag.Section = section;

        if (!semesterId.HasValue || semesterId == 0)
            return View(Enumerable.Empty<ClassSchedule>());

        var schedules = await _context.ClassSchedules
            .Include(x => x.Subject)
            .Include(x => x.Semester)
            .Include(x => x.ActionByNavigation)
            .Where(x => x.BatchId == batchId && x.SectionId == sectionId && x.SemesterId == semesterId && !x.IsDeleted)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync();

        var allocations = await _context.InstructorAllocations
            .Include(a => a.User)
            .Where(a => a.BatchId == batchId && a.SectionId == sectionId && a.SemesterId == semesterId && !a.IsDeleted)
            .ToListAsync();
        ViewBag.Allocations = allocations;

        var allocatedSubjects = allocations.Select(a => a.SubjectId).Distinct().ToList();
        var subjects = await _context.Subjects
            .Where(s => allocatedSubjects.Contains(s.Id) && !s.IsDeleted)
            .ToListAsync();

        ViewBag.Subjects = new SelectList(subjects, "Id", "Name");
        ViewBag.SemesterId = semesterId;
        ViewBag.BatchId = batchId;
        ViewBag.SectionId = sectionId;
        ViewBag.CanManage = true;

        return View(schedules);
    }

    // ==========================================
    // Create Class Schedule Block
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClassSchedule model, string semesterScope = "current")
    {
        model.ActionBy = _currentUser.GetActionBy();
        model.CreatedDate = DateTime.Now;
        model.IsActive = true;
        model.IsDeleted = false;

        ModelState.Remove(nameof(model.Batch));
        ModelState.Remove(nameof(model.Section));
        ModelState.Remove(nameof(model.Semester));
        ModelState.Remove(nameof(model.Subject));
        ModelState.Remove(nameof(model.ActionByNavigation));

        if (!ModelState.IsValid)
            return Json(new { success = false, message = "Invalid data provided." });

        var semesterIds = new List<int>();
        if (semesterScope == "both")
        {
            semesterIds = await _context.Semesters
                .Where(s => s.IsActive && !s.IsDeleted)
                .OrderBy(s => s.Id)
                .Select(s => s.Id)
                .ToListAsync();

            if (semesterIds.Count == 0)
                return Json(new { success = false, message = "No active semesters found." });
        }
        else
        {
            if (model.SemesterId <= 0)
                return Json(new { success = false, message = "Please select a semester." });

            semesterIds.Add(model.SemesterId);
        }

        foreach (var semId in semesterIds)
        {
            var checkModel = new ClassSchedule
            {
                BatchId = model.BatchId,
                SectionId = model.SectionId,
                SemesterId = semId,
                SubjectId = model.SubjectId,
                DayOfWeek = model.DayOfWeek,
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                Room = model.Room
            };

            var (success, message) = await ValidateScheduleBlockAsync(checkModel);
            if (!success)
                return Json(new { success = false, message });
        }

        try
        {
            foreach (var semId in semesterIds)
            {
                _context.ClassSchedules.Add(new ClassSchedule
                {
                    BatchId = model.BatchId,
                    SectionId = model.SectionId,
                    SemesterId = semId,
                    SubjectId = model.SubjectId,
                    DayOfWeek = model.DayOfWeek,
                    StartTime = model.StartTime,
                    EndTime = model.EndTime,
                    Room = model.Room,
                    ActionBy = model.ActionBy,
                    CreatedDate = model.CreatedDate,
                    IsActive = true,
                    IsDeleted = false
                });
            }

            await _context.SaveChangesAsync();

            var msg = semesterIds.Count > 1
                ? $"Class schedule added to {semesterIds.Count} semesters successfully."
                : "Class schedule added successfully.";

            return Json(new { success = true, message = msg });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // Delete Class Schedule Block
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var schedule = await _context.ClassSchedules.FindAsync(id);
        if (schedule == null)
            return Json(new { success = false, message = "Class block not found." });

        try
        {
            schedule.IsDeleted = true;
            _context.Update(schedule);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Class block removed." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // Swap Class Schedule Blocks
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Swap(int class1Id, int class2Id)
    {
        if (class1Id == class2Id)
            return Json(new { success = false, message = "Cannot swap a class with itself." });

        var class1 = await _context.ClassSchedules.FindAsync(class1Id);
        var class2 = await _context.ClassSchedules.FindAsync(class2Id);

        if (class1 == null || class2 == null || class1.IsDeleted || class2.IsDeleted)
            return Json(new { success = false, message = "One or both classes not found." });

        var tempDay = class1.DayOfWeek;
        var tempStart = class1.StartTime;
        var tempEnd = class1.EndTime;
        var tempRoom = class1.Room;

        var alloc1 = await _context.InstructorAllocations.FirstOrDefaultAsync(a => a.SectionId == class1.SectionId && a.SubjectId == class1.SubjectId && a.SemesterId == class1.SemesterId && !a.IsDeleted);
        var alloc2 = await _context.InstructorAllocations.FirstOrDefaultAsync(a => a.SectionId == class2.SectionId && a.SubjectId == class2.SubjectId && a.SemesterId == class2.SemesterId && !a.IsDeleted);

        int? instr1Id = alloc1?.UserId;
        int? instr2Id = alloc2?.UserId;

        if (instr1Id.HasValue && instr1Id != instr2Id)
        {
            var busySections = await _context.InstructorAllocations
                .Where(a => a.UserId == instr1Id.Value && a.SemesterId == class1.SemesterId && !a.IsDeleted)
                .Select(a => new { a.SectionId, a.SubjectId }).ToListAsync();

            foreach (var iss in busySections)
            {
                bool conflict = await _context.ClassSchedules.AnyAsync(x =>
                    x.Id != class1.Id && x.Id != class2.Id &&
                    x.SectionId == iss.SectionId && x.SubjectId == iss.SubjectId &&
                    x.SemesterId == class1.SemesterId && x.DayOfWeek == class2.DayOfWeek && !x.IsDeleted &&
                    x.StartTime < class2.EndTime && x.EndTime > class2.StartTime);

                if (conflict)
                    return Json(new { success = false, message = "Conflict: Instructor for Class 1 is already teaching at Class 2's time." });
            }
        }

        if (instr2Id.HasValue && instr1Id != instr2Id)
        {
            var busySections = await _context.InstructorAllocations
                .Where(a => a.UserId == instr2Id.Value && a.SemesterId == class2.SemesterId && !a.IsDeleted)
                .Select(a => new { a.SectionId, a.SubjectId }).ToListAsync();

            foreach (var iss in busySections)
            {
                bool conflict = await _context.ClassSchedules.AnyAsync(x =>
                    x.Id != class2.Id && x.Id != class1.Id &&
                    x.SectionId == iss.SectionId && x.SubjectId == iss.SubjectId &&
                    x.SemesterId == class2.SemesterId && x.DayOfWeek == class1.DayOfWeek && !x.IsDeleted &&
                    x.StartTime < class1.EndTime && x.EndTime > class1.StartTime);

                if (conflict)
                    return Json(new { success = false, message = "Conflict: Instructor for Class 2 is already teaching at Class 1's time." });
            }
        }

        if (class1.SectionId != class2.SectionId)
        {
            bool s1Conflict = await _context.ClassSchedules.AnyAsync(x => x.Id != class1.Id && x.Id != class2.Id && x.SectionId == class1.SectionId && x.SemesterId == class1.SemesterId && x.DayOfWeek == class2.DayOfWeek && !x.IsDeleted && x.StartTime < class2.EndTime && x.EndTime > class2.StartTime);
            if (s1Conflict) return Json(new { success = false, message = "Conflict: Section 1 already has a class at Class 2's time." });

            bool s2Conflict = await _context.ClassSchedules.AnyAsync(x => x.Id != class1.Id && x.Id != class2.Id && x.SectionId == class2.SectionId && x.SemesterId == class2.SemesterId && x.DayOfWeek == class1.DayOfWeek && !x.IsDeleted && x.StartTime < class1.EndTime && x.EndTime > class1.StartTime);
            if (s2Conflict) return Json(new { success = false, message = "Conflict: Section 2 already has a class at Class 1's time." });
        }

        try
        {
            class1.DayOfWeek = class2.DayOfWeek;
            class1.StartTime = class2.StartTime;
            class1.EndTime = class2.EndTime;
            class1.Room = class2.Room;

            class2.DayOfWeek = tempDay;
            class2.StartTime = tempStart;
            class2.EndTime = tempEnd;
            class2.Room = tempRoom;

            _context.Update(class1);
            _context.Update(class2);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Classes swapped successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // ==========================================
    // MySchedule — Timetable UI for Logged-In Instructor
    // ==========================================
    public async Task<IActionResult> MySchedule(int? semesterId)
    {
        HttpContext.Items["ShowBatchSelector"] = false;

        int instructorId = _currentUser.GetUserId();
        var allSemesters = await GetActiveSemestersAsync();
        ViewBag.AllSemesters = allSemesters;

        if (!semesterId.HasValue && allSemesters.Any())
            semesterId = allSemesters.First().Id;

        ViewBag.ActiveSemesterId = semesterId;
        ViewBag.ActiveSemester = allSemesters.FirstOrDefault(s => s.Id == semesterId);

        if (!semesterId.HasValue || semesterId == 0)
            return View(Enumerable.Empty<ClassSchedule>());

        var instructorAllocations = await _context.InstructorAllocations
            .Where(a => a.UserId == instructorId && a.SemesterId == semesterId && !a.IsDeleted)
            .Select(a => new { a.SectionId, a.SubjectId })
            .ToListAsync();

        var sectionIds = instructorAllocations.Select(a => a.SectionId).Distinct().ToList();
        var subjectIds = instructorAllocations.Select(a => a.SubjectId).Distinct().ToList();

        var schedules = await _context.ClassSchedules
            .Include(x => x.Subject)
            .Include(x => x.Section)
            .Include(x => x.Batch).ThenInclude(b => b.GradeLevel)
            .Where(x => sectionIds.Contains(x.SectionId) &&
                        subjectIds.Contains(x.SubjectId) &&
                        x.SemesterId == semesterId &&
                        !x.IsDeleted)
            .ToListAsync();

        var mySchedules = schedules
            .Where(s => instructorAllocations.Any(ia => ia.SectionId == s.SectionId && ia.SubjectId == s.SubjectId))
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToList();

        ViewBag.CanManage = false;
        return View(mySchedules);
    }
}
