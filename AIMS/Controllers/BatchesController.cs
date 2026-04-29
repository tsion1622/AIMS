using AIMS.Models;
using AIMS.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class BatchesController(AIMSContext context, HttpContextAccessor httpContext) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext= httpContext;

        [HttpPost]
        public IActionResult GetBatchList()
        {
            try
            {
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
                var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
                var sortColumn = Request.Form[$"columns[{Request.Form["order[0][column]"].FirstOrDefault()}][name]"].FirstOrDefault();
                var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();

                var query = _context.Batches
                    .Include(b => b.AcademicYear)
                    .Include(b => b.AdmissionType)
                    .Include(b => b.Branch)
                    .Include(b => b.GradeLevel)
                    .Include(b => b.Steam)
                    .Where(x => !x.IsDeleted)
                    .Select(s => new
                    {
                        s.Id,
                        Branch = s.Branch.Name,
                        Steam = s.Steam.Name,
                        GradeLevel = s.GradeLevel.Name,
                        AcademicYear = s.AcademicYear.Name,
                        AdmissionType = s.AdmissionType.Name,
                        s.NumberOfSections,
                        s.IsActive
                    });

                if (!string.IsNullOrEmpty(searchValue))
                {
                    query = query.Where(m => m.AcademicYear.Contains(searchValue)
                                          || m.Branch.Contains(searchValue)
                                          || m.GradeLevel.Contains(searchValue));
                }

                if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
                {
                    query = query.OrderBy($"{sortColumn} {sortDirection}");
                }

                var recordsTotal = query.Count();
                var data = query.Skip(start).Take(length).ToList();

                return Ok(new
                {
                    draw,
                    recordsFiltered = recordsTotal,
                    recordsTotal,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error"+ ex);
            }
        }

        public IActionResult Index()
        {
            return View();
        }
       
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Batches == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var batch = await _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.AdmissionType)
                .Include(b => b.Branch)
                .Include(b => b.GradeLevel)
                .Include(b => b.Steam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (batch == null)
            {
                TempData["Error"] = "The information you're looking for was not found!"; return RedirectToAction("Index");
            }

            return View(batch);
        }

        public IActionResult Create()
        {
            GetSelectLists(new Batch());
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BranchId,SteamId,GradeLevelId,AcademicYearId,AdmissionTypeId,NumberOfSections,IsActive")] Batch batch)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "An error occurred while saving batch. Please review your input.";
                GetSelectLists(batch);
                return View(batch);

            }
            if (IsBatchExist(batch.BranchId, batch.AcademicYearId, batch.GradeLevelId, batch.SteamId, batch.AdmissionTypeId))
            {
                TempData["Error"] = "A batch with the same Branch, Academic Year, Grade Level, Stream, and Admission Type already exists.";
                GetSelectLists(batch);
                return View(batch);
            }
            _context.Add(batch);
            await _context.SaveChangesAsync();
            GenerateSection(batch.Id, batch.NumberOfSections);
            TempData["Success"] = "Batch saved successfully.";
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var batch = await _context.Batches.FindAsync(id);
            if (batch == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            GetSelectLists(batch); 
            return View(batch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BranchId,SteamId,GradeLevelId,AcademicYearId,AdmissionTypeId,NumberOfSections,IsActive")] Batch batch)
        {
            if (id != batch.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "An error occurred while saving batch. Please review your input.";
                GetSelectLists(batch);
                return View(batch);

            }
            if (IsBatchExist(batch.Id, batch.BranchId, batch.AcademicYearId, batch.GradeLevelId, batch.SteamId, batch.AdmissionTypeId))
            {
                TempData["Error"] = "A batch with the same Branch, Academic Year, Grade Level, Stream, and Admission Type already exists.";
                GetSelectLists(batch);
                return View(batch);
            }

            try
            {
                _context.Update(batch);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Batch updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while editing the record! "+ex;
                GetSelectLists(batch);
                return View(batch);
            }
        }

        private void GetSelectLists(Batch batch)
        {
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears.Where(x => x.IsDeleted == false), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes.Where(x => x.IsDeleted == false), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches.Where(x => x.IsDeleted == false), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels.Where(x => x.IsDeleted == false), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams.Where(x => x.IsDeleted == false), "Id", "Name", batch.SteamId);
        }

        private bool IsBatchExist(int id,int branchId,int academicYearId, int gradeLevelId, int steamId,int admissionTypeId)
        {
            return _context.Batches.Any(b =>
                b.Id != id &&
                b.BranchId == branchId &&
                b.AcademicYearId == academicYearId &&
                b.GradeLevelId == gradeLevelId &&
                b.SteamId == steamId &&
                b.AdmissionTypeId == admissionTypeId &&
                !b.IsDeleted);
        }
       
        private bool IsBatchExist(int branchId, int academicYearId, int gradeLevelId, int steamId, int admissionTypeId)
        {
            return _context.Batches.Any(b =>
                b.BranchId == branchId &&
                b.AcademicYearId == academicYearId &&
                b.GradeLevelId == gradeLevelId &&
                b.SteamId == steamId &&
                b.AdmissionTypeId == admissionTypeId &&
                !b.IsDeleted);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Batches == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var batch = await _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.AdmissionType)
                .Include(b => b.Branch)
                .Include(b => b.GradeLevel)
                .Include(b => b.Steam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (batch == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(batch);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Batches == null)
            {
                return Problem("Entity set 'AIMSContext.Batches'  is null.");
            }
            var batch = await _context.Batches.FindAsync(id);
            if (batch != null)
            {
                batch.IsDeleted = true;
                _context.Update(batch);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<JsonResult> GetAcademicYears()
        {
            var session = _httpContext.HttpContext.Session;
            int selectedAcademicYearId = session.GetInt32("AcademicYearId") ?? 0;
            var academicYears = await _context.AcademicYears
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.IsCurrent)
                .ThenBy(x => x.Name)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.IsCurrent
                })
                .ToListAsync();
            if (selectedAcademicYearId == 0)
            {
                var current = academicYears.FirstOrDefault(x => x.IsCurrent);
                if (current != null)
                {
                    selectedAcademicYearId = current.Id;
                    session.SetInt32("AcademicYearId", selectedAcademicYearId);
                    session.SetString("AcademicYearName", current.Name);
                }
            }
            else
            {
                var selected = academicYears.FirstOrDefault(x => x.Id == selectedAcademicYearId);
                if (selected != null)
                {
                    session.SetString("AcademicYearName", selected.Name);
                }
            }
            var result = new
            {
                academicYears,
                selectedAcademicYearId
            };
            return Json(result);
        }

        #region Batch
        [HttpPost]
        public JsonResult GetBatches(int? AcademicYearId)
        {
            var session = _httpContext.HttpContext.Session;
            if (!AcademicYearId.HasValue || AcademicYearId == 0)
            {
                AcademicYearId = session.GetInt32("AcademicYearId") ?? GetCurrentAcademicYear();
            }
            session.SetInt32("AcademicYearId", AcademicYearId.Value);

            // Get all streams first
            var allStreams = _context.Streams.Where(s => !s.IsDeleted).ToList();

            // Get all batches for this year to map them manually
            var allBatches = _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.GradeLevel)
                .Include(b => b.BatchSections)
                .Where(b => b.AcademicYearId == AcademicYearId.Value && !b.IsDeleted)
                .ToList();

            var result = allStreams.Select(s => new
            {
                id = s.Id,
                name = s.Name,
                // Match batches to this stream manually to ensure no data is lost
                batches = allBatches.Where(b => b.SteamId == s.Id).Select(b => new
                {
                    id = b.Id,
                    academicYear = b.AcademicYear?.Name,
                    gradeLevel = b.GradeLevel?.Name,
                    sections = b.BatchSections
                        .Where(sec => sec.IsActive && !sec.IsDeleted)
                        .Select(sec => new { id = sec.Id, name = sec.Section }) // Check if 'sec.Section' is a string or object!
                        .ToList()
                }).ToList()
            }).ToList();

            return Json(result);
        }

        public IActionResult SelectBatch(int? BatchId, int? SectionId)
        {
            var _session = _httpContext.HttpContext.Session;
            int? batchId = BatchId ?? _session.GetInt32("BatchId") ?? 0;
            int? sectionId = SectionId ?? _session.GetInt32("SectionId") ?? 0;
            //int? sectionId = SectionId ?? _session.GetInt32("BatchId") ?? 0;

            var batch = _context.Batches
                .Where(b => b.Id == batchId)
                .Include(b => b.GradeLevel)
                .Include(b => b.AcademicYear)
                .Include(b => b.Steam)
                .FirstOrDefault();

            if (batch != null)
            {
                _session.SetInt32("BatchId", batchId.Value);
                _session.SetString("Batch",
                    $"{batch.GradeLevel?.Name} | {batch.AcademicYear?.Name} | {batch.Steam?.Name}");
            }
            //_session.SetInt32("SectionId", sectionId.Value);
            _session.SetInt32("SectionId", sectionId ?? 0);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        #endregion

        private int GetCurrentAcademicYear()
        {
            var currentYear = _context.AcademicYears
                .FirstOrDefault(x => x.IsActive && x.IsCurrent);

            if (currentYear != null)
                return currentYear.Id;

            var activeYear = _context.AcademicYears
                .FirstOrDefault(x => x.IsActive);

            return activeYear?.Id ?? 0;
        }

        #region Sections
        public JsonResult GetSections()
        {
            var _session = _httpContext.HttpContext.Session;
            int batchId =_session.GetInt32("BatchId")?? 0;
            int sectionId = _session.GetInt32("SectionId") ?? 0;
            var sections = _context.BatchSections.Where(x => x.BatchId == batchId && x.IsActive && !x.IsDeleted)
                .Select(s => new
                {
                    s.Id,
                    Name = s.Section,
                    s.IsActive
                });
            var result = new { sections, sectionId };
            return Json(result);
        }

        [HttpPost]
        public JsonResult SelectSections(int id)
        {
            var _session = _httpContext.HttpContext.Session;
            _session.SetInt32("SectionId", id);
            string section = id == 0 ? "All" : id == -1 ? "None" : _context.BatchSections.Find(id).Section;
            _session.SetString("Section", section);
            return Json(id);
        }

        public ActionResult GetBatchSections(int Id)
        {
            var model = _context.BatchSections.Find(Id);
            return PartialView("_batchSection", model);
        }

        public JsonResult RemoveStudentSection(int StudentBatchId, int SectionId)
        {
            var studentBatch = _context.StudentBatches.Find(StudentBatchId);
            studentBatch.SectionId = null;
            _context.Update(studentBatch);
            _context.SaveChanges();
            return Json(SectionId);
        }

        public JsonResult ChangeStudentSection(int StudentBatchId, int NewSectionId)
        {
            var studentBatche = _context.StudentBatches.Find(StudentBatchId);
            int? OldSectionId = studentBatche.SectionId;
            studentBatche.SectionId = NewSectionId;
            _context.Update(studentBatche);
            _context.SaveChanges();
            return Json(OldSectionId);
        }

        public JsonResult AddNewSection(int BatchId, string Section)
        {
            AddSection(BatchId, Section);
            TempData["Success"] = "Section Added Successfully";
            return Json("Success");
        }

        private void GenerateSection(int BatchId, int NumberOfSections)
        {
            for (int i = 1; i <= NumberOfSections; i++)
            {
                AddSection(BatchId, i.ToString());
            }
        }

        private void AddSection(int BatchId, string Section)
        {
            var batchSection = _context.BatchSections.FirstOrDefault(x => x.BatchId == BatchId && x.Section.ToLower().Trim() == Section.ToLower().Trim());
            if (batchSection==null)
            {
                batchSection = new BatchSection
                {
                    BatchId = BatchId,
                    Section = Section,
                    IsActive = true,
                    IsDeleted = false
                };
                _context.BatchSections.Add(batchSection);
                _context.SaveChanges();
            }
            else
            {
                batchSection.IsActive = true;
                batchSection.IsDeleted = false;
                _context.Update(batchSection);
                _context.SaveChanges();
            }
            AdjustBatchNumberOfSection(BatchId);
        }

        private void AdjustBatchNumberOfSection(int Id)
        {
            var batch = _context.Batches.Find(Id);
            if (batch.BatchSections.Count(x => x.IsActive) > batch.NumberOfSections)
            {
                batch.NumberOfSections = batch.BatchSections.Count(x => x.IsActive);
                _context.Entry(batch).State = EntityState.Modified;
                _context.SaveChanges();
            }
        }

        public JsonResult RemoveSection(int Id)
        {
            var batchSection = _context.BatchSections.Find(Id);
            if (!batchSection.StudentBatches.Any(x => x.IsActive))
            {
                batchSection.IsActive = false;
                batchSection.IsDeleted = true;
                _context.Entry(batchSection).State = EntityState.Modified;
                _context.SaveChanges();
                TempData["Success"] = "Section removed successfully!";
            }
            else
            {
                TempData["Info"] = "There are students in this section please remove students from this section first!";
            }
            return Json("Success");
        }

        public JsonResult EditBatchSection(int BatchSectionId, string Name)
        {
            var batchSection = _context.BatchSections.Find(BatchSectionId);

            if (!batchSection.Batch.BatchSections.Any(x => x.Section.Trim().ToLower() == Name.Trim().ToLower()))
            {
                batchSection.Section = Name;
                _context.Entry(batchSection).State = EntityState.Modified;
                _context.SaveChanges();
            }
            return Json("Success");
        }

        #endregion

    }
}