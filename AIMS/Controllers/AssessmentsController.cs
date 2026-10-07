using AIMS.Models;
using DocumentFormat.OpenXml.Office2010.Excel;
using Insya.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class AssessmentsController(AIMSContext context,IHttpContextAccessor httpContext) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly IHttpContextAccessor _httpContext= httpContext;

        //get inactive allocations for of the sections assigned to the instructor


        [HttpPost]
        public IActionResult GetAssessments()
        {

            int? allocationId = _httpContext.HttpContext.Session.GetInt32("InstructorAllocationId"); 
            if (allocationId == null) return Ok(new { draw = 0, recordsFiltered = 0, recordsTotal = 0, data = new List<object>() });

            // Get all allocations for the same context (Batch, Section, Subject, Semester)
            var currentAlloc = _context.InstructorAllocations.AsNoTracking().FirstOrDefault(x => x.Id == allocationId.Value);
            if (currentAlloc == null) return Ok(new { draw = 0, recordsFiltered = 0, recordsTotal = 0, data = new List<object>() });

            var allAllocationsInChain = _context.InstructorAllocations
                .Where(x => x.BatchId == currentAlloc.BatchId && 
                            x.SectionId == currentAlloc.SectionId && 
                            x.SubjectId == currentAlloc.SubjectId && 
                            x.SemesterId == currentAlloc.SemesterId &&
                            !x.IsDeleted)
                .Select(x => x.Id)
                .ToList();

            var assessmentsQuery = _context.Assessments
                        .Include(x => x.AssessmentType)
                .Where(x => allAllocationsInChain.Contains(x.AllocationId) && !x.IsDeleted)
                .Select(s=> new
                {
                    s.Id,
                    s.Name,
                    AssessmentType= s.AssessmentType.Name,
                    s.Weight,
                    s.IsActive
                })
                ;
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
                var returnData = (from manudata in assessmentsQuery select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData
                        .Where(m => m.Name.Contains(searchValue));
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

        public IActionResult Index(int? id)
        {
            int allocationId = id ?? HttpContext.Session.GetInt32("InstructorAllocationId") ?? 0;

            if (allocationId == 0)
                return RedirectToAction("Index");

            var allocation = _context.InstructorAllocations
                .Include(al => al.Batch)
                    .ThenInclude(b => b.StudentBatches)
                        .ThenInclude(sb => sb.Student)
                .Include(al => al.Subject)
                .Include(al => al.Assessments)
                    .ThenInclude(asmt => asmt.AssessmentResults)
                .FirstOrDefault(al => al.Id == allocationId);

            if (allocation == null)
            {
                TempData["Error"] = "Allocation not found!";
                return RedirectToAction("Active");
            }

            HttpContext.Session.SetInt32("InstructorAllocationId", allocationId);

            var submission = _context.GradeSubmissions
                .FirstOrDefault(gs => gs.InstructionAllocationId == allocationId && !gs.IsDeleted);

            bool isApproved = submission != null && submission.ApprovalStatusId == 2;

            ViewBag.AssessmentTypes = new SelectList(
                _context.AssessmentTypes
                    .Where(a => !a.IsDeleted && a.IsActive),
                "Id",
                "Name"
            );

            ViewBag.AllocationId = allocationId;
            
            ViewBag.IsApproved = isApproved;

            return View();
        }


        public async Task<IActionResult> MasterSheet()
        {
            int? instructorAllocationId = _httpContext.HttpContext.Session.GetInt32("InstructorAllocationId");
            if (instructorAllocationId == null)
                return RedirectToAction("Active", "Allocations");
            
            var currentAllocation = await _context.InstructorAllocations
                .Include(x => x.Batch).ThenInclude(x => x.GradeLevel)
                .Include(x => x.Batch).ThenInclude(x => x.AcademicYear)
                .Include(x => x.Batch).ThenInclude(x => x.AdmissionType)
                .Include(x => x.Batch).ThenInclude(x => x.Branch)
                .Include(x => x.Section)
                .Include(x => x.Semester)
                .Include(x => x.Subject)
                .Include(x => x.User)
                .Include(x => x.Batch).ThenInclude(x => x.StudentBatches).ThenInclude(x => x.Student)
                .FirstOrDefaultAsync(x => x.Id == instructorAllocationId);

            if (currentAllocation == null) return RedirectToAction("Active", "Allocations");

            // Get all allocations for the same context (Batch, Section, Subject, Semester)
            var allAllocationsInChain = await _context.InstructorAllocations
                .Where(x => x.BatchId == currentAllocation.BatchId && 
                            x.SectionId == currentAllocation.SectionId && 
                            x.SubjectId == currentAllocation.SubjectId && 
                            x.SemesterId == currentAllocation.SemesterId &&
                            !x.IsDeleted)
                .Select(x => x.Id)
                .ToListAsync();

            // Load all assessments for the chain
            var assessments = await _context.Assessments
                .Include(a => a.AssessmentType)
                .Include(a => a.AssessmentResults)
                .Include(a => a.Allocation).ThenInclude(al => al.User)
                .Where(a => allAllocationsInChain.Contains(a.AllocationId) && !a.IsDeleted)
                .OrderBy(a => a.AllocationId).ThenBy(a => a.Id)
                .ToListAsync();

            ViewBag.AllAssessments = assessments;
            
            return View(currentAllocation);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Assessments == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
           
            var assessment = await _context.Assessments
                .Include(a => a.Allocation).ThenInclude(al => al.Subject)
                .Include(a => a.Allocation).ThenInclude(al => al.Section)
                .Include(a => a.Allocation).ThenInclude(al => al.Semester)
                .Include(a => a.Allocation).ThenInclude(al => al.Batch).ThenInclude(b => b.GradeLevel)
                .Include(a => a.Allocation).ThenInclude(al => al.Batch).ThenInclude(b => b.Steam)
                .Include(a => a.Allocation).ThenInclude(al => al.Batch).ThenInclude(b => b.AcademicYear)
                .Include(a => a.Allocation).ThenInclude(al => al.User)
                .Include(a => a.AssessmentType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (assessment == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(assessment);
        }


        public IActionResult Create()
        {
            var instructorAllocationId = HttpContext.Session.GetInt32("InstructorAllocationId");

            if (instructorAllocationId == null)
            {
                return RedirectToAction("Active", "Allocations");
            }

            var allocation = _context.InstructorAllocations.Find(instructorAllocationId.Value);

            ViewBag.Allocation = allocation;

            ViewBag.assessmentTypeId = new SelectList(
                _context.AssessmentTypes
                    .Where(b => !b.IsDeleted && b.IsActive),
                "Id",
                "Name"
            );

           

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Id,Name,AssessmentTypeId,Weight,IsActive,IsDeleted")] Assessment assessment)
        {
            int? allocationId = _httpContext.HttpContext.Session.GetInt32("InstructorAllocationId");
            if (allocationId == null)
                return RedirectToAction("Active", "Allocations");

            var allocation = _context.InstructorAllocations.Find(allocationId.Value);
            ViewBag.Allocation = allocation;
            assessment.AllocationId = allocationId.Value;
            if (ModelState.IsValid)
            {
                if (IsAssessmentExist(allocationId.Value, assessment.Name))
                {
                    TempData["Info"] = Localization.Get("Assessment with the same name exists in the database for this allocation!");
                    return RedirectToAction("Index");
                }

                if (!IsAssessmentValid(allocationId.Value, assessment.Weight))
                {
                    TempData["Info"] = Localization.Get("Total weight for assessment cannot exceed 100");
                    return RedirectToAction("Index");
                }

                _context.Assessments.Add(assessment);
                _context.SaveChanges();
                var studentBatches = _context.InstructorAllocations
              .Include(a => a.Batch).ThenInclude(b => b.StudentBatches)
              .FirstOrDefault(a => a.Id == allocationId)?
              .Batch.StudentBatches;

                if (studentBatches != null)
                {
                    foreach (var sb in studentBatches)
                    {
                        _context.AssessmentResults.Add(new AssessmentResult
                        {
                            StudentBatchId = sb.Id,
                            AssessmentId = assessment.Id,
                            IsActive = true,
                            IsDeleted = false
                        });
                    }
                    _context.SaveChanges();
                }

                    TempData["Success"] = Localization.Get("Operation Successful");
                return RedirectToAction("Index");
            }

            ViewBag.assessmentTypeId = new SelectList(
                _context.AssessmentTypes
                    .Where(b => !b.IsDeleted && b.IsActive),
                "Id",
                "Name",
                assessment.AssessmentTypeId
            );

            ViewBag.AllocationId = new SelectList(
                _context.InstructorAllocations
                    .Where(b => !b.IsDeleted && b.IsActive),
                "Id",
                "Id",
                assessment.AllocationId
            );

            TempData["Error"] = Localization.Get("An error occurred while saving the assessment.");
            return View(assessment);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromModal(int allocationId, string Name, int AssessmentTypeId, double Weight)
        {
            if (string.IsNullOrWhiteSpace(Name))
                return Json(new { success = false, message = "Assessment Name is required!" });

            var totalWeight = _context.Assessments
                .Where(a => a.AllocationId == allocationId && !a.IsDeleted)
                .Sum(a => a.Weight);

            if (totalWeight + Weight > 100)
                return Json(new { success = false, message = "Total weight cannot exceed 100!" });

            var assessment = new Assessment
            {
                Name = Name,
                AssessmentTypeId = AssessmentTypeId,
                Weight = Weight,
                AllocationId = allocationId,
                IsActive = true,
                IsDeleted = false
            };

            _context.Assessments.Add(assessment);
            await _context.SaveChangesAsync();


            var studentBatches = _context.InstructorAllocations
                .Include(a => a.Batch).ThenInclude(b => b.StudentBatches)
                .FirstOrDefault(a => a.Id == allocationId)?
                .Batch.StudentBatches;

            if (studentBatches != null)
            {
                foreach (var sb in studentBatches)
                {
                    _context.AssessmentResults.Add(new AssessmentResult
                    {
                        StudentBatchId = sb.Id,
                        AssessmentId = assessment.Id,
                        IsActive = true,
                        IsDeleted = false
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Assessment created successfully!" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAssessmentById(int id)
        {
            var assessment = await _context.Assessments
                .Include(a => a.AssessmentResults.Where(r => !r.IsDeleted))
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (assessment == null)
                return Json(new { success = false, message = "Assessment not found." });


            var otherWeights = await _context.Assessments
                .Where(a => a.AllocationId == assessment.AllocationId && a.Id != id && !a.IsDeleted)
                .SumAsync(a => (double?)a.Weight) ?? 0.0;

            var result = new
            {
                id = assessment.Id,
                name = assessment.Name,
                assessmentTypeId = assessment.AssessmentTypeId,
                weight = assessment.Weight,
                allocationId = assessment.AllocationId,
                otherWeights = Math.Round(otherWeights, 2)
            };

            return Json(new { success = true, data = result });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFromModal(int Id, string Name, int AssessmentTypeId, double Weight)
        {

            if (string.IsNullOrWhiteSpace(Name))
                return Json(new { success = false, message = "Name is required." });

            var assessment = await _context.Assessments
                .Include(a => a.AssessmentResults)
                .FirstOrDefaultAsync(a => a.Id == Id && !a.IsDeleted);

            if (assessment == null)
                return Json(new { success = false, message = "Assessment not found." });

            var otherWeights = await _context.Assessments
                .Where(a => a.AllocationId == assessment.AllocationId && a.Id != Id && !a.IsDeleted)
                .SumAsync(a => (double?)a.Weight) ?? 0.0;

            if (otherWeights + Weight > 100.0)
                return Json(new { success = false, message = $"Total weight cannot exceed 100%. (other={otherWeights}%, new={Weight}%)" });

            bool weightChanged = Math.Abs(assessment.Weight - Weight) > 0.0001;
            double oldWeight = assessment.Weight;
            double newWeight = Weight;
            bool recalculated = false;

            if (weightChanged && assessment.AssessmentResults != null && assessment.AssessmentResults.Any())
            {

                if (oldWeight > 0)
                {
                    foreach (var res in assessment.AssessmentResults)
                    {
                        if (res.Score.HasValue)
                        {
                            double oldScore = res.Score.Value;
                            double scaled = (oldScore / oldWeight) * newWeight;

                            res.Score = Math.Round(scaled, 2);
                        }
                    }
                    recalculated = true;
                }
                else
                {
                    recalculated = false;
                }
            }


            assessment.Name = Name;
            assessment.AssessmentTypeId = AssessmentTypeId;
            assessment.Weight = newWeight;

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Assessment updated successfully.", recalculated });
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Assessments == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var assessment = await _context.Assessments.FindAsync(id);
            if (assessment == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["AllocationId"] = new SelectList(_context.InstructorAllocations  .Where(x=>x.IsDeleted==false), "Id", "Id", assessment.AllocationId);
            ViewData["AssessmentTypeId"] = new SelectList(_context.AssessmentTypes  .Where(x=>x.IsDeleted==false), "Id", "Name", assessment.AssessmentTypeId);
            return View(assessment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,AssessmentTypeId,AllocationId,Weight,IsActive")] Assessment assessment)
        {
            if (id != assessment.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(assessment);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    if (!AssessmentExists(assessment.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found! "+ex;
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "assessment saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving assessment. Please review your input.";
            ViewData["AllocationId"] = new SelectList(_context.InstructorAllocations  .Where(x=>x.IsDeleted==false), "Id", "Id", assessment.AllocationId);
            ViewData["AssessmentTypeId"] = new SelectList(_context.AssessmentTypes  .Where(x=>x.IsDeleted==false), "Id", "Name", assessment.AssessmentTypeId);
            return View(assessment);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Assessments == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var assessment = await _context.Assessments
                .Include(a => a.Allocation)
                .Include(a => a.AssessmentType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (assessment == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(assessment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Assessments == null)
            {
                return Problem("Entity set 'AIMSContext.Assessments'  is null.");
            }
            var assessment = await _context.Assessments.FindAsync(id);
            if (assessment != null)
            {
                 assessment.IsDeleted = true;
                _context.Update(assessment);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AssessmentExists(int id)
        {
          return _context.Assessments.Any(e => e.Id == id);
        }



        private bool IsAssessmentExist(int AllocationId, string Name)
        {
            return _context.Assessments.Any(x => x.AllocationId == AllocationId && x.Name.ToLower().Trim() == Name.ToLower().Trim());
        }

        private bool IsAssessmentExist(int AllocationId, int AssessmentId, string Name)
        {
            return _context.Assessments.Any(x => x.Id != AssessmentId && x.AllocationId == AllocationId && x.Name.ToLower().Trim() == Name.ToLower().Trim());
        }

        private bool IsAssessmentValid(int AllocationId, double NewWeight)
        {
            var Assessments = _context.Assessments.Where(x => x.AllocationId == AllocationId && x.IsActive).ToList();
            var TotalWeight = Assessments.Sum(x => x.Weight);
            TotalWeight = TotalWeight + NewWeight;

            return TotalWeight <= 100;
        }

        private bool IsAssessmentValid(int AllocationId, int AssessmentId, double NewWeight)
        {
            var assessment = _context.Assessments.AsNoTracking().Where(x => x.Id == AssessmentId).FirstOrDefault();
            var Assessments = _context.Assessments.AsNoTracking().Where(x => x.AllocationId == AllocationId && x.IsActive == true).ToList();
            var OldWeight = assessment.Weight;
            var TotalWeight = Assessments.Sum(x => x.Weight);
            TotalWeight = (TotalWeight - OldWeight) + NewWeight;

            return TotalWeight <= 100;
        }

        private void MakeAssessmentActive(int AssessmentId)
        {
            var assessment = _context.Assessments.Find(AssessmentId);
            assessment.IsActive = true;
            assessment.IsDeleted = false;
            _context.Update(assessment);
            _context.SaveChanges();
        }

      
}
    }
