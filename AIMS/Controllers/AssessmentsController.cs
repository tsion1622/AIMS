using AIMS.Models;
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

        [HttpPost]
        public IActionResult GetAssessments()
        {

            int? allocationId = _httpContext.HttpContext.Session.GetInt32("InstructorAllocationId"); 
            var assessments = _context.Assessments
                        .Include(x => x.AssessmentType)
                        
                .Where(x =>x.AllocationId==allocationId && !x.IsDeleted)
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
                var returnData = (from manudata in assessments select manudata);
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

        // GET: Assessments

       
        public IActionResult Index()
        {
            return View();
        }

        public ActionResult MasterSheet()
        {
            int? instructorAllocationId = _httpContext.HttpContext.Session.GetInt32("InstructorAllocationId");
            if (instructorAllocationId == null)
                return RedirectToAction("Active", "Allocations");
            
            var InstructorAllocations = _context.InstructorAllocations
                .Where(x => x.Id == instructorAllocationId)
                .Include(x=>x.Batch).ThenInclude(x=>x.GradeLevel)
                .Include(x => x.Batch).ThenInclude(x => x.AcademicYear)
                .Include(x => x.Batch).ThenInclude(x => x.AdmissionType)
                .Include(x => x.Batch).ThenInclude(x => x.Branch)
                .Include(x => x.Assessments).ThenInclude(x => x.AssessmentType)
                .Include(x => x.Assessments).ThenInclude(x => x.AssessmentResults)
                .Include(x => x.Section)
                .Include(x => x.Semester)
                .Include(x => x.Subject)
                .Include(x => x.User)
                .Include(x => x.ActionByNavigation)
                .Include(x => x.AllocationStudents).ThenInclude(x => x.StudentBatch).ThenInclude(x=>x.Student)
                .Include(x => x.Batch).ThenInclude(x => x.StudentBatches).ThenInclude(x=>x.Student)
                .FirstOrDefault();
            return View(InstructorAllocations);
        }

        public async Task<IActionResult> Details(int? id)
        {

            if (id == null || _context.Assessments == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
           // _httpContext.HttpContext.Session.SetInt32("InstructorAllocationId",id.Value);
            var assessment = await _context.Assessments
                .Include(a => a.Allocation)
                .Include(a => a.AssessmentType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (assessment == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(assessment);
        }

        // GET: Assessments/Create

        public IActionResult Create()
        {
            // Get the InstructorAllocationId from session
            var instructorAllocationId = HttpContext.Session.GetInt32("InstructorAllocationId");

            if (instructorAllocationId == null)
            {
                // If session is empty, redirect back to Active page
                return RedirectToAction("Active", "Allocations");
            }

            // Fetch the allocation object
            var allocation = _context.InstructorAllocations.Find(instructorAllocationId.Value);

            // Pass data to ViewBag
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
            // ✅ Use ASP.NET Core Session API
            int? allocationId = _httpContext.HttpContext.Session.GetInt32("InstructorAllocationId");
            if (allocationId == null)
                return RedirectToAction("Active", "Allocations");

            var allocation = _context.InstructorAllocations.Find(allocationId.Value);
            ViewBag.Allocation = allocation;
            assessment.AllocationId = allocationId.Value;
            if (ModelState.IsValid)
            {
                // ✅ Check if assessment already exists for this allocation
                if (IsAssessmentExist(allocationId.Value, assessment.Name))
                {
                    TempData["Info"] = Localization.Get("Assessment with the same name exists in the database for this allocation!");
                    return RedirectToAction("Index");
                }

                // ✅ Validate total weight
                if (!IsAssessmentValid(allocationId.Value, assessment.Weight))
                {
                    TempData["Info"] = Localization.Get("Total weight for assessment cannot exceed 100");
                    return RedirectToAction("Index");
                }

                // ✅ Assign allocation and save
               
                _context.Assessments.Add(assessment);
                _context.SaveChanges();

                // ✅ Create corresponding results
              //  AddAssessmentResult(assessment.Id);

                TempData["Success"] = Localization.Get("Operation Successful");
                return RedirectToAction("Index");
            }

            // ✅ If invalid model, rebind dropdowns and return view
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

       



        // GET: Assessments/Edit/5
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
                catch (_context.UpdateConcurrencyException)
                {
                    if (!AssessmentExists(assessment.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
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

        // GET: Assessments/Delete/5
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

        // POST: Assessments/Delete/5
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
