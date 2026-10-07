using AIMS.Models;
using AIMS.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Controllers
{
    public class AttendanceController(AIMSContext context, Configurations config, CurrentUser currentUser) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly Configurations _config = config;
        private readonly CurrentUser _currentUser = currentUser;

        // ─────────────────────────────────────────────────────────────────
        // Index – date picker + recent attendance sessions for the allocation
        // ─────────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(int? id)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;
            if (allocationId == 0)
                return RedirectToAction("Active", "Allocations");

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch).ThenInclude(b => b.AdmissionType)
                .Include(a => a.Batch).ThenInclude(b => b.Branch)
                .Include(a => a.Section)
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .FirstOrDefaultAsync(a => a.Id == allocationId && !a.IsDeleted);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active", "Allocations");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            // Students in this section
            var studentBatchIds = await _context.StudentBatches
                .Where(sb => sb.BatchId == allocation.BatchId
                          && sb.SectionId == allocation.SectionId
                          && !sb.IsDeleted)
                .Select(sb => sb.Id)
                .ToListAsync();

            // Single grouped query: one DB round-trip for all date summaries
            var grouped = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id && !sa.IsDeleted)
                .GroupBy(sa => sa.Date)
                .Select(g => new
                {
                    Date         = g.Key,
                    PresentCount = g.Count(r => r.IsActive),
                    AbsentCount  = g.Count(r => !r.IsActive)
                })
                .OrderByDescending(x => x.Date)
                .Take(60)
                .ToListAsync();

            var dateSummaries = grouped
                .Select(g => new AttendanceDateSummary
                {
                    Date         = g.Date,
                    PresentCount = g.PresentCount,
                    AbsentCount  = g.AbsentCount,
                    TotalCount   = studentBatchIds.Count
                }).ToList();

            ViewBag.AllocationId = allocationId;
            ViewBag.StudentCount = studentBatchIds.Count;
            ViewBag.Today = DateOnly.FromDateTime(DateTime.Today);
            ViewBag.DateSummaries = dateSummaries;

            _config.changeMenuType((int)menuTypes.Allocation, allocationId.ToString(),
                allocation.Subject?.Name ?? "", "", "Attendance");

            return View(allocation);
        }

        // ─────────────────────────────────────────────────────────────────
        // TakeAttendance – display students with present/absent toggle
        // ─────────────────────────────────────────────────────────────────
        public async Task<IActionResult> TakeAttendance(int? id, string date)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;
            if (allocationId == 0)
                return RedirectToAction("Active", "Allocations");

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch).ThenInclude(b => b.Branch)
                .Include(a => a.Section)
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .FirstOrDefaultAsync(a => a.Id == allocationId && !a.IsDeleted);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active", "Allocations");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            // Parse date, default to today
            DateOnly attendanceDate = DateOnly.TryParse(date, out var parsed)
                ? parsed : DateOnly.FromDateTime(DateTime.Today);

            // Get students in this batch/section ordered by class number then name
            var studentBatches = await _context.StudentBatches
                .Include(sb => sb.Student)
                .Where(sb => sb.BatchId == allocation.BatchId
                          && sb.SectionId == allocation.SectionId
                          && !sb.IsDeleted
                          && sb.IsActive)
                .OrderBy(sb => sb.ClassNumber)
                .ThenBy(sb => sb.Student.FirstName)
                .ToListAsync();

            var studentBatchIds = studentBatches.Select(sb => sb.Id).ToList();

            // Existing attendance records for this date
            var existingRecords = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id
                          && sa.Date == attendanceDate
                          && !sa.IsDeleted)
                .ToDictionaryAsync(sa => sa.StudentBatchId, sa => sa);

            bool isEditMode = existingRecords.Any();

            // Build view model list
            var items = studentBatches.Select((sb, idx) => new StudentAttendanceItemViewModel
            {
                RowNumber = idx + 1,
                StudentBatchId = sb.Id,
                StudentName = $"{sb.Student.FirstName} {sb.Student.MiddleName}".Trim(),
                IdNumber = sb.Student.IdNumber,
                ClassNumber = sb.ClassNumber,
                IsPresent = existingRecords.TryGetValue(sb.Id, out var rec) ? rec.IsActive : true,
                HasRecord = existingRecords.ContainsKey(sb.Id)
            }).ToList();

            ViewBag.AllocationId = allocationId;
            ViewBag.Allocation = allocation;
            ViewBag.AttendanceDate = attendanceDate;
            ViewBag.IsEditMode = isEditMode;

            _config.changeMenuType((int)menuTypes.Allocation, allocationId.ToString(),
                allocation.Subject?.Name ?? "", "", "Attendance");

            return View(items);
        }

        // ─────────────────────────────────────────────────────────────────
        // SaveAttendance – upsert attendance records for a date
        // ─────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAttendance(
            int allocationId,
            string attendanceDate,
            List<int> presentStudentBatchIds)
        {
            if (allocationId == 0)
                return RedirectToAction("Active", "Allocations");

            var allocation = await _context.InstructorAllocations
                .FirstOrDefaultAsync(a => a.Id == allocationId && !a.IsDeleted);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active", "Allocations");
            }

            if (!DateOnly.TryParse(attendanceDate, out var date))
            {
                TempData["Error"] = "Invalid date provided.";
                return RedirectToAction("TakeAttendance", new { id = allocationId });
            }

            int actionBy = _currentUser.GetActionBy();
            presentStudentBatchIds ??= new List<int>();

            // All students in this section
            var allStudentBatchIds = await _context.StudentBatches
                .Where(sb => sb.BatchId == allocation.BatchId
                          && sb.SectionId == allocation.SectionId
                          && !sb.IsDeleted
                          && sb.IsActive)
                .Select(sb => sb.Id)
                .ToListAsync();

            // Existing records for this date
            var existingRecords = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id
                          && sa.Date == date
                          && !sa.IsDeleted)
                .ToListAsync();

            foreach (var sbId in allStudentBatchIds)
            {
                bool isPresent = presentStudentBatchIds.Contains(sbId);
                var existing = existingRecords.FirstOrDefault(r => r.StudentBatchId == sbId);

                if (existing != null)
                {
                    existing.IsActive = isPresent;
                    _context.Update(existing);
                }
                else
                {
                    _context.StudentAttendances.Add(new StudentAttendance
                    {
                        StudentBatchId = sbId,
                        SemesterId = allocation.SemesterId,
                        InstructorAllocationId = allocation.Id,
                        Date = date,
                        ActionBy = actionBy,
                        IsActive = isPresent,
                        IsDeleted = false
                    });
                }
            }

            await _context.SaveChangesAsync();

            int presentCount = presentStudentBatchIds.Count(id => allStudentBatchIds.Contains(id));
            int absentCount = allStudentBatchIds.Count - presentCount;

            TempData["Success"] = $"Attendance for {date.ToString("MMMM dd, yyyy")} saved successfully. " +
                                  $"Present: {presentCount} | Absent: {absentCount}";

            return RedirectToAction("Index", new { id = allocationId });
        }

        // ─────────────────────────────────────────────────────────────────
        // History – per-student attendance summary for the semester
        // ─────────────────────────────────────────────────────────────────
        public async Task<IActionResult> History(int? id)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;
            if (allocationId == 0)
                return RedirectToAction("Active", "Allocations");

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch).ThenInclude(b => b.Branch)
                .Include(a => a.Section)
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .FirstOrDefaultAsync(a => a.Id == allocationId && !a.IsDeleted);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active", "Allocations");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            // Students in this section
            var studentBatches = await _context.StudentBatches
                .Include(sb => sb.Student)
                .Include(sb => sb.StudentAttendances
                    .Where(sa => sa.InstructorAllocationId == allocation.Id && !sa.IsDeleted))
                .Where(sb => sb.BatchId == allocation.BatchId
                          && sb.SectionId == allocation.SectionId
                          && !sb.IsDeleted)
                .OrderBy(sb => sb.ClassNumber)
                .ThenBy(sb => sb.Student.FirstName)
                .ToListAsync();

            var studentBatchIds = studentBatches.Select(sb => sb.Id).ToList();

            // All distinct dates this allocation
            var allDates = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id
                          && !sa.IsDeleted)
                .Select(sa => sa.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            int totalSessions = allDates.Count;

            var summaries = studentBatches.Select((sb, idx) => new StudentAttendanceSummaryViewModel
            {
                RowNumber = idx + 1,
                StudentBatchId = sb.Id,
                StudentName = $"{sb.Student.FirstName} {sb.Student.MiddleName}".Trim(),
                IdNumber = sb.Student.IdNumber,
                ClassNumber = sb.ClassNumber,
                TotalDays = totalSessions,
                PresentDays = sb.StudentAttendances.Count(sa => sa.IsActive),
                AbsentDays = sb.StudentAttendances.Count(sa => !sa.IsActive)
            }).ToList();

            ViewBag.AllocationId = allocationId;
            ViewBag.Allocation = allocation;
            ViewBag.AllDates = allDates;
            ViewBag.TotalSessions = totalSessions;

            _config.changeMenuType((int)menuTypes.Allocation, allocationId.ToString(),
                allocation.Subject?.Name ?? "", "", "Attendance");

            return View(summaries);
        }

        // ─────────────────────────────────────────────────────────────────
        // DailySheet – detailed attendance grid (all students × all dates)
        // ─────────────────────────────────────────────────────────────────
        public async Task<IActionResult> DailySheet(int? id, int? year, int? month)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;
            if (allocationId == 0)
                return RedirectToAction("Active", "Allocations");

            var allocation = await _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Batch).ThenInclude(b => b.Branch)
                .Include(a => a.Section)
                .Include(a => a.Subject)
                .Include(a => a.Semester)
                .FirstOrDefaultAsync(a => a.Id == allocationId && !a.IsDeleted);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active", "Allocations");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            var studentBatches = await _context.StudentBatches
                .Include(sb => sb.Student)
                .Where(sb => sb.BatchId == allocation.BatchId
                          && sb.SectionId == allocation.SectionId
                          && !sb.IsDeleted)
                .OrderBy(sb => sb.ClassNumber)
                .ThenBy(sb => sb.Student.FirstName)
                .ToListAsync();

            // Collect all distinct (year, month) pairs that have records
            var allDistinctDates = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id && !sa.IsDeleted)
                .Select(sa => sa.Date)
                .Distinct()
                .ToListAsync();

            var availableMonths = allDistinctDates
                .Select(d => new { d.Year, d.Month })
                .Distinct()
                .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
                .Select(x => new AvailableMonth { Year = x.Year, Month = x.Month })
                .ToList();

            // Default to the most recent month that has data
            int selYear  = year  ?? availableMonths.FirstOrDefault()?.Year  ?? DateTime.Today.Year;
            int selMonth = month ?? availableMonths.FirstOrDefault()?.Month ?? DateTime.Today.Month;

            // Dates for the selected month only
            var allDates = allDistinctDates
                .Where(d => d.Year == selYear && d.Month == selMonth)
                .OrderBy(d => d)
                .ToList();

            // Records for the selected month only
            var allRecords = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id
                          && !sa.IsDeleted
                          && sa.Date.Year  == selYear
                          && sa.Date.Month == selMonth)
                .ToListAsync();

            var lookup = allRecords
                .GroupBy(sa => sa.StudentBatchId)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(sa => sa.Date, sa => sa.IsActive));

            ViewBag.AllocationId     = allocationId;
            ViewBag.Allocation       = allocation;
            ViewBag.AllDates         = allDates;
            ViewBag.StudentBatches   = studentBatches;
            ViewBag.Lookup           = lookup;
            ViewBag.AvailableMonths  = availableMonths;
            ViewBag.SelectedYear     = selYear;
            ViewBag.SelectedMonth    = selMonth;

            _config.changeMenuType((int)menuTypes.Allocation, allocationId.ToString(),
                allocation.Subject?.Name ?? "", "", "Attendance");

            return View();
        }

        // ─────────────────────────────────────────────────────────────────
        // DeleteDate – soft-delete all attendance for a specific date
        // ─────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDate(int allocationId, string date)
        {
            if (!DateOnly.TryParse(date, out var attendanceDate))
            {
                TempData["Error"] = "Invalid date.";
                return RedirectToAction("Index", new { id = allocationId });
            }

            var allocation = await _context.InstructorAllocations
                .FirstOrDefaultAsync(a => a.Id == allocationId && !a.IsDeleted);
            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active", "Allocations");
            }

            var studentBatchIds = await _context.StudentBatches
                .Where(sb => sb.BatchId == allocation.BatchId
                          && sb.SectionId == allocation.SectionId
                          && !sb.IsDeleted)
                .Select(sb => sb.Id)
                .ToListAsync();

            var records = await _context.StudentAttendances
                .Where(sa => sa.InstructorAllocationId == allocation.Id
                          && sa.Date == attendanceDate
                          && !sa.IsDeleted)
                .ToListAsync();

            foreach (var rec in records)
                rec.IsDeleted = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Attendance for {attendanceDate:MMMM dd, yyyy} deleted.";
            return RedirectToAction("Index", new { id = allocationId });
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // ViewModels (kept in same file for simplicity, matching project style)
    // ─────────────────────────────────────────────────────────────────────

    public class StudentAttendanceItemViewModel
    {
        public int RowNumber { get; set; }
        public int StudentBatchId { get; set; }
        public string StudentName { get; set; }
        public string IdNumber { get; set; }
        public string ClassNumber { get; set; }
        public bool IsPresent { get; set; }
        public bool HasRecord { get; set; }
    }

    public class StudentAttendanceSummaryViewModel
    {
        public int RowNumber { get; set; }
        public int StudentBatchId { get; set; }
        public string StudentName { get; set; }
        public string IdNumber { get; set; }
        public string ClassNumber { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public double AttendanceRate => TotalDays > 0
            ? Math.Round((double)PresentDays / TotalDays * 100, 1)
            : 0.0;
    }

    public class AttendanceDateSummary
    {
        public DateOnly Date { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int TotalCount { get; set; }
        public double PresentRate => TotalCount > 0
            ? Math.Round((double)PresentCount / TotalCount * 100, 1)
            : 0.0;
    }

    public class AvailableMonth
    {
        public int Year  { get; set; }
        public int Month { get; set; }
        public string Label => new DateTime(Year, Month, 1).ToString("MMM yyyy");
    }
}
