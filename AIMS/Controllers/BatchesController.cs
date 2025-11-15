using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AIMS.Controllers
{
    public class BatchesController(AIMSContext context, HttpContextAccessor httpContext) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext= httpContext;

        [HttpPost]
        public IActionResult GetBatcheList()
        {
            var batches = _context.Batches
                .Include(b => b.AcademicYear)
                .Include(b => b.AdmissionType)
                .Include(b => b.Branch)
                .Include(b => b.GradeLevel)
                .Include(b => b.Steam)
                

                .Where(x => x.IsDeleted == false)
                .Select(s => new
                {
                    s.Id,
                    Branch = s.Branch.Name,
                    Steam = s.Steam.Name,
                    GradeLevel = s.GradeLevel.Name,
                    AcademicYear = s.AcademicYear.Name,
                    AdmissionType = s.AdmissionType.Name,
                    s.NumberOfSections,
                    IsActive = s.IsActive ? "Active" : "Inactive"
                });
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
                var returnData = (from manudata in batches select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    //returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m => m.AcademicYear.Contains(searchValue));
                }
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

        // GET: Batches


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

        // GET: Batches/Create
        public IActionResult Create()
        {
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["BranchId"] = new SelectList(_context.Branches.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["SteamId"] = new SelectList(_context.Streams.Where(x => x.IsDeleted == false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BranchId,SteamId,GradeLevelId,AcademicYearId,AdmissionTypeId,NumberOfSections,IsActive")] Batch batch)
        {
            if (ModelState.IsValid)
            {
                
                bool batchExists = await _context.Batches.AnyAsync(b =>
                    b.BranchId == batch.BranchId &&
                    b.AcademicYearId == batch.AcademicYearId &&
                    b.GradeLevelId == batch.GradeLevelId &&
                    b.SteamId == batch.SteamId &&
                    b.AdmissionTypeId == batch.AdmissionTypeId
                );

                if (batchExists)
                {
                    TempData["Error"] = "A batch with the same Branch, Academic Year, Grade Level, Stream, and Admission Type already exists.";
                }
                else
                {
                    _context.Add(batch);
                    await _context.SaveChangesAsync();
                    GenerateSection(batch.Id, batch.NumberOfSections);
                    TempData["Success"] = "Batch saved successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                TempData["Error"] = "An error occurred while saving batch. Please review your input.";
            }

           
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears.Where(x => !x.IsDeleted), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes.Where(x => !x.IsDeleted), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches.Where(x => !x.IsDeleted), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels.Where(x => !x.IsDeleted), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams.Where(x => !x.IsDeleted), "Id", "Name", batch.SteamId);

            return View(batch);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Batches == null)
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
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears.Where(x => x.IsDeleted == false), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes.Where(x => x.IsDeleted == false), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches.Where(x => x.IsDeleted == false), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels.Where(x => x.IsDeleted == false), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams.Where(x => x.IsDeleted == false), "Id", "Name", batch.SteamId);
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

            if (ModelState.IsValid)
            {
                
                bool batchExists = await _context.Batches.AnyAsync(b =>
                    b.Id != batch.Id &&
                    b.BranchId == batch.BranchId &&
                    b.AcademicYearId == batch.AcademicYearId &&
                    b.GradeLevelId == batch.GradeLevelId &&
                    b.SteamId == batch.SteamId &&
                    b.AdmissionTypeId == batch.AdmissionTypeId
                );

                if (batchExists)
                {
                    TempData["Error"] = "Another batch with the same Branch, Academic Year, Grade Level, Stream, and Admission Type already exists.";
                }
                else
                {
                    try
                    {
                        _context.Update(batch);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Batch updated successfully.";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!BatchExists(batch.Id))
                        {
                            TempData["Error"] = "The information you're looking for was not found!";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
            }
            else
            {
                TempData["Error"] = "An error occurred while saving batch. Please review your input.";
            }

            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYears.Where(x => !x.IsDeleted), "Id", "Name", batch.AcademicYearId);
            ViewData["AdmissionTypeId"] = new SelectList(_context.AdmissionTypes.Where(x => !x.IsDeleted), "Id", "Name", batch.AdmissionTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches.Where(x => !x.IsDeleted), "Id", "Name", batch.BranchId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels.Where(x => !x.IsDeleted), "Id", "Name", batch.GradeLevelId);
            ViewData["SteamId"] = new SelectList(_context.Streams.Where(x => !x.IsDeleted), "Id", "Name", batch.SteamId);

            return View(batch);
        }

        // GET: Batches/Delete/5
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

        // POST: Batches/Delete/5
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

        private bool BatchExists(int id)
        {
            return _context.Batches.Any(e => e.Id == id);
        }

        public JsonResult GetAcademicYears()
        {
            
            var academicYears = _context.AcademicYears
                .Where(x => x.IsActive)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.IsCurrent
                })
                .ToList();

            var session = _httpContext.HttpContext.Session;
            int selectedAcademicYearId = session.GetInt32("AcademicYearId") ?? 0;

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
            var _session =_httpContext.HttpContext.Session;

            if (AcademicYearId == null)
            {
                AcademicYearId = _session.GetInt32("AcademicYearId") != null ? _session.GetInt32("AcademicYearId") : GetCurrentAcademicYear();
            }
            _session.SetInt32("AcademicYearId", AcademicYearId.Value) ;

            var Batches = _context.Batches.Where(x => x.AcademicYearId == AcademicYearId && x.IsDeleted == false);

            var streams = Batches.Select(x => x.Steam).Distinct().Select(s => new
            {
                s.Id,
                s.Name,
                s.IsActive,
                s.IsDeleted,
                batches = s.Batches.Where(x => x.AcademicYearId == AcademicYearId).Select(b => new
                {
                    b.Id,
                    b.AcademicYearId,
                    AcademicYear = b.AcademicYear.Name,
                    b.GradeLevelId,
                    GradeLevel = b.GradeLevel.Name,
                    b.SteamId,
                    Stream = b.Steam.Name,
                    b.NumberOfSections,
                    b.IsDeleted,
                    sections = b.BatchSections.Select(sec => new
                    {
                        sec.Id,
                        Name = sec.Section,
                        sec.IsActive,
                        sec.IsDeleted
                    })
                })
            });


            return Json(streams);
        }

        public IActionResult SelectBatch(int? BatchId, int? SectionId)
        {
            var session = _httpContext.HttpContext.Session;
            int batchId = 0;
            int sectionId = 0;

            if (BatchId.HasValue)
            {
                batchId = BatchId.Value;
            }
            else
            {
                var storedBatchId = session.GetInt32("BatchId");
                if (storedBatchId.HasValue)
                {
                    batchId = storedBatchId.Value;
                }
            }

            var batch = _context.Batches
                .Include(b => b.GradeLevel)
                .Include(b => b.AcademicYear)
                .Include(b => b.Steam)
                .FirstOrDefault(b => b.Id == batchId);

            if (batch != null)
            {
                session.SetInt32("BatchId", batchId);
                session.SetString("Batch",
                    $"{batch.GradeLevel?.Name} | {batch.AcademicYear?.Name} | {batch.Steam?.Name}");
            }

            if (SectionId.HasValue)
            {
                sectionId = SectionId.Value;
                session.SetInt32("SectionId", sectionId);
            }

           
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
                return Redirect(referer);

            return RedirectToAction("Index"); 
        }

        #endregion


        private int GetCurrentAcademicYear()
        {
            var CurrentAcademicYears = _context.AcademicYears.Where(x => x.IsActive && x.IsCurrent);
            if (CurrentAcademicYears.Any())
            {
                return CurrentAcademicYears.FirstOrDefault().Id;
            }
            else
            {
                var AcademicYears = _context.AcademicYears.Where(x => x.IsActive);
                return AcademicYears.Any() ? AcademicYears.FirstOrDefault().Id : 0;
            }
        }


        #region Sections
        public JsonResult GetSections()
        {
            var _session = _httpContext.HttpContext.Session;
            int BatchId =_session.GetInt32("BatchId")?? 0;
            int SectionId = _session.GetInt32("SectionId") ?? 0;
            var sections = _context.BatchSections.Where(x => x.BatchId == BatchId && x.IsActive && !x.IsDeleted).Select(s => new {
                s.Id,
                Name = s.Section,
                s.IsActive
            });
            var result = new { sections, SectionId };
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


        public JsonResult RemoveStudentfromSection(int StudentBatchId, int SectionId)
        {
            var studentBatche = _context.StudentBatches.Find(StudentBatchId);
            studentBatche.SectionId = null;
            _context.Update(studentBatche);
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