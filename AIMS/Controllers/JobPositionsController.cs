using AIMS.Models;
using ClosedXML.Excel;
using Insya.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace AIMS.Controllers
{
    public class JobPositionsController : Controller
    {
        private readonly AIMSContext _context;
        public JobPositionsController(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetJobPositions()
        {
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
                var returnData = (from manudata in _context.JobPositions.Where(x => x.IsDeleted == false) select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                //if (!string.IsNullOrEmpty(searchValue))
                //{
                //    returnData = returnData.Where(m => m.Name.Contains(searchValue));
                //}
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

        // GET: JobPositions


        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
        //var aIMSContext = _context.JobPositions.Include(j => j.BranchDepartment).Include(j => j.JobTitle).Include(j => j.Rank);
        //return View(await aIMSContext.ToListAsync());
        //}


        // GET: JobPositions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.JobPositions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var jobPosition = await _context.JobPositions
                .Include(j => j.BranchDepartment)
                .Include(j => j.JobTitle)
                .Include(j => j.Rank)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jobPosition == null)
            {
                TempData["Error"] = "The information you're looking for was not found!"; return RedirectToAction("Index");
            }

            return View(jobPosition);
        }

        // GET: JobPositions/Create
        public IActionResult Create()
        {
            ViewData["BranchDepartmentId"] = new SelectList(_context.BranchDepartments.Where(x => x.IsDeleted == false), "Id", "Id");
            ViewData["JobTitleId"] = new SelectList(_context.JobTitles.Where(x => x.IsDeleted == false), "Id", "Discerptions");
            ViewData["RankId"] = new SelectList(_context.Ranks.Where(x => x.IsDeleted == false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BranchDepartmentId,JobTitleId,RankId,RequiredNumber,IsActive")] JobPosition jobPosition)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jobPosition);
                await _context.SaveChangesAsync();
                TempData["Success"] = "jobPosition saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving jobPosition. Please review your input.";
            ViewData["BranchDepartmentId"] = new SelectList(_context.BranchDepartments.Where(x => x.IsDeleted == false), "Id", "Id", jobPosition.BranchDepartmentId);
            ViewData["JobTitleId"] = new SelectList(_context.JobTitles.Where(x => x.IsDeleted == false), "Id", "Discerptions", jobPosition.JobTitleId);
            ViewData["RankId"] = new SelectList(_context.Ranks.Where(x => x.IsDeleted == false), "Id", "Name", jobPosition.RankId);
            return View(jobPosition);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.JobPositions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var jobPosition = await _context.JobPositions.FindAsync(id);
            if (jobPosition == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["BranchDepartmentId"] = new SelectList(_context.BranchDepartments.Where(x => x.IsDeleted == false), "Id", "Id", jobPosition.BranchDepartmentId);
            ViewData["JobTitleId"] = new SelectList(_context.JobTitles.Where(x => x.IsDeleted == false), "Id", "Discerptions", jobPosition.JobTitleId);
            ViewData["RankId"] = new SelectList(_context.Ranks.Where(x => x.IsDeleted == false), "Id", "Name", jobPosition.RankId);
            return View(jobPosition);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BranchDepartmentId,JobTitleId,RankId,RequiredNumber,IsActive")] JobPosition jobPosition)
        {
            if (id != jobPosition.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jobPosition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobPositionExists(jobPosition.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "jobPosition saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving jobPosition. Please review your input.";
            ViewData["BranchDepartmentId"] = new SelectList(_context.BranchDepartments.Where(x => x.IsDeleted == false), "Id", "Id", jobPosition.BranchDepartmentId);
            ViewData["JobTitleId"] = new SelectList(_context.JobTitles.Where(x => x.IsDeleted == false), "Id", "Discerptions", jobPosition.JobTitleId);
            ViewData["RankId"] = new SelectList(_context.Ranks.Where(x => x.IsDeleted == false), "Id", "Name", jobPosition.RankId);
            return View(jobPosition);
        }

       
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.JobPositions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var jobPosition = await _context.JobPositions
                .Include(j => j.BranchDepartment)
                .Include(j => j.JobTitle)
                .Include(j => j.Rank)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jobPosition == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(jobPosition);
        }

        // POST: JobPositions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.JobPositions == null)
            {
                return Problem("Entity set 'AIMSContext.JobPositions'  is null.");
            }
            var jobPosition = await _context.JobPositions.FindAsync(id);
            if (jobPosition != null)
            {
                jobPosition.IsDeleted = true;
                _context.Update(jobPosition);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JobPositionExists(int id)
        {
            return _context.JobPositions.Any(e => e.Id == id);
        }
        [HttpPost]
        public IActionResult AddSalary(
         int JobPositionId,
         int SalaryScaleId,
         float Salary,
         string FromDate,
         string ToDate
     )
        {
            var existingSalary = _context.JobPositionSalaries
                .FirstOrDefault(x =>
                    x.JobPositionId == JobPositionId &&
                    x.SalaryScaleId == SalaryScaleId &&
                    x.FromDate == FromDate &&
                    x.ToDate == ToDate &&
                    !x.IsDeleted
                );

            if (existingSalary == null)
            {
                var jobpositionsalary = new JobPositionSalary
                {
                    JobPositionId = JobPositionId,
                    SalaryScaleId = SalaryScaleId,
                    Salary = Salary,
                    FromDate = FromDate,
                    ToDate = ToDate,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.JobPositionSalaries.Add(jobpositionsalary);
                _context.SaveChanges();

                MakeOtherScalesInactive(jobpositionsalary.Id, jobpositionsalary.JobPositionId);

                TempData["Success"] = "Operation successfully completed.";
            }
            else
            {
                TempData["info"] = "Salary Scale already exists for this Job Position!";
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public IActionResult EditSalary(
      int EditJobPositionSalaryId,
      int EditJobPositionId,
      int EditSalaryScaleId,
      float EditSalary,
      string EditFromDate,
      string EditToDate)
        {
            var salary = _context.JobPositionSalaries
                .FirstOrDefault(x => x.Id == EditJobPositionSalaryId);

            if (salary == null)
            {
                TempData["Error"] = "Salary record not found.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            salary.SalaryScaleId = EditSalaryScaleId;
            salary.Salary = EditSalary;
            salary.FromDate = EditFromDate;
            salary.ToDate = EditToDate;

            _context.SaveChanges();

            TempData["Success"] = "Operation successfully completed.";

            return Redirect(Request.Headers["Referer"].ToString());
        }


        [HttpPost("DeleteSalary")]
        public IActionResult DeleteSalary(int Id)
        {
            var jobPositionSalary = _context.JobPositionSalaries
                .Include(x => x.EmployeeJobPositionSalaries)
                .FirstOrDefault(x => x.Id == Id);

            if (jobPositionSalary == null)
            {
                TempData["Error"] = "Salary not found!";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (jobPositionSalary.EmployeeJobPositionSalaries.Any(x => !x.IsDeleted))
            {
                TempData["Error"] = "You can't delete job position!";
            }
            else
            {
                jobPositionSalary.IsActive = false;
                jobPositionSalary.IsDeleted = true;

                _context.JobPositionSalaries.Update(jobPositionSalary);
                _context.SaveChanges();

                TempData["Success"] = "Operation successfully completed.";
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }



       
        public ActionResult MakeSalaryScaleActive(int id)
        {
            var salaryScale = _context.JobPositionSalaries.FirstOrDefault(x => x.Id == id);
            if (salaryScale == null)
            {
                TempData["Error"] = "Salary scale not found.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            salaryScale.IsActive = true;
            salaryScale.IsDeleted = false;
            _context.Entry(salaryScale).State = EntityState.Modified;

           
           // MakeOtherScalesInactive(salaryScale.Id, salaryScale.JobPositionId);

            _context.SaveChanges();

            TempData["Success"] = "Salary scale activated successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

       
        public ActionResult MakeSalaryScaleInactive(int id)
        {
            var salaryScale = _context.JobPositionSalaries.FirstOrDefault(x => x.Id == id);
            if (salaryScale == null)
            {
                TempData["Error"] = "Salary scale not found.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            salaryScale.IsActive = false;
            salaryScale.IsDeleted = false;
            _context.Entry(salaryScale).State = EntityState.Modified;
            _context.SaveChanges();

            TempData["Success"] = "Salary scale deactivated successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

      
        public ActionResult MakeEmployeeJobPositionActive(int id)
        {
            var employeePosition = _context.EmployeeJobPositionSalaries.FirstOrDefault(x => x.Id == id);
            if (employeePosition == null)
            {
                TempData["Error"] = "Employee job position not found.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            employeePosition.IsActive = true;
            employeePosition.IsDeleted = false;
            _context.Entry(employeePosition).State = EntityState.Modified;

            MakeOtherEmployeeJobPositionsInactive(employeePosition.Id, employeePosition.EmployeeId);

            _context.SaveChanges();

            TempData["Success"] = "Employee job position activated successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        public ActionResult MakeEmployeeJobPositionInactive(int id)
        {
            var employeePosition = _context.EmployeeJobPositionSalaries.FirstOrDefault(x => x.Id == id);
            if (employeePosition == null)
            {
                TempData["Error"] = "Employee job position not found.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            employeePosition.IsActive = false;
            employeePosition.IsDeleted = false;
            _context.Entry(employeePosition).State = EntityState.Modified;
            _context.SaveChanges();

            TempData["Success"] = "Employee job position deactivated successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        private void MakeOtherScalesInactive(int currentId, int jobPositionId)
        {
            var otherScales = _context.JobPositionSalaries
                                .Where(x => x.Id != currentId && x.JobPositionId == jobPositionId && x.IsActive)
                                .ToList();

            foreach (var scale in otherScales)
            {
                scale.IsActive = false;
                _context.Entry(scale).State = EntityState.Modified;
            }
        }

        
        private void MakeOtherEmployeeJobPositionsInactive(int currentId, int employeeId)
        {
            var otherPositions = _context.EmployeeJobPositionSalaries
                                   .Where(x => x.Id != currentId && x.EmployeeId == employeeId && x.IsActive)
                                   .ToList();

            foreach (var position in otherPositions)
            {
                position.IsActive = false;
                _context.Entry(position).State = EntityState.Modified;
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddEmployeeJobPositionSalary(int employeeId, int jobPositionSalaryId, int positionId, int EmployementTypeId
            , string startDate, string positionNumber)
        {
            await InactivateEmployeeJobPositionSalaries(employeeId);

            
            await AddOrUpdateJobPositionSalary(employeeId, jobPositionSalaryId, positionId, EmployementTypeId
, startDate, positionNumber);
            ViewBag.EmployementTypeId = new SelectList(
               _context.EmployementTypes
                   .Where(e => !e.IsDeleted && e.IsActive),
               "Id",
               "Name"
           );
            ViewBag.EmployeeId = new SelectList(
                _context.Employees
                    .Where(e => !e.IsDeleted && e.IsActive),
                "Id",
                "Name"
            );

            ViewBag.PositionId = new SelectList(
                _context.Positions
                    .Where(p => !p.IsDeleted && p.IsActive),
                "Id",
                "Name"
            );
            TempData["Success"] = "Employee job position saved successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        private async Task AddOrUpdateJobPositionSalary(int employeeId, int jobPositionSalaryId, int positionId, int employmentTypeId, string startDate, string positionNumber)
        {
            var jobPositionSalary = await _context.EmployeeJobPositionSalaries
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.JobPositionSalarId == jobPositionSalaryId);

            if (jobPositionSalary == null)
            {
                jobPositionSalary = new EmployeeJobPositionSalary
                {
                    EmployeeId = employeeId,
                    JobPositionSalarId = jobPositionSalaryId,
                    EmployedDate = startDate,
                    PositionId = positionId,
                    EmployementTypeId = employmentTypeId,
                    PositionNumber = positionNumber,
                    IsActive = true,
                    IsDeleted = false
                };
                await _context.EmployeeJobPositionSalaries.AddAsync(jobPositionSalary);
            }
            else
            {
                jobPositionSalary.PositionId = positionId;
                jobPositionSalary.EmployementTypeId = employmentTypeId;
                jobPositionSalary.PositionNumber = positionNumber;
                jobPositionSalary.EmployedDate = startDate;
                jobPositionSalary.IsActive = true;
                jobPositionSalary.IsDeleted = false;
                _context.EmployeeJobPositionSalaries.Update(jobPositionSalary);
            }

            await _context.SaveChangesAsync();
        }

        private async Task InactivateEmployeeJobPositionSalaries(int employeeId)
        {
            var jobPositions = await _context.EmployeeJobPositionSalaries
                .Where(x => x.EmployeeId == employeeId && x.IsActive)
                .ToListAsync();

            foreach (var job in jobPositions)
            {
                job.IsActive = false;
                job.IsDeleted = false;
            }

            _context.EmployeeJobPositionSalaries.UpdateRange(jobPositions);
            await _context.SaveChangesAsync();
        }

        [HttpPost]
        public async Task<IActionResult> EditEmployeeJobPositionSalary(int employeeJobPositionSalarId, string editStartDate, int editPositionId, int editEmploymentTypeId, string editPositionNumber)
        {
            var jobPositionSalary = await _context.EmployeeJobPositionSalaries.FindAsync(employeeJobPositionSalarId);
            if (jobPositionSalary == null)
            {
                TempData["Error"] = "Employee job position not found.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            jobPositionSalary.EmployedDate = editStartDate;
            jobPositionSalary.PositionId = editPositionId;
            jobPositionSalary.EmployementTypeId = editEmploymentTypeId;
            jobPositionSalary.PositionNumber = editPositionNumber;
            jobPositionSalary.IsActive = true;
            jobPositionSalary.IsDeleted = false;

            _context.EmployeeJobPositionSalaries.Update(jobPositionSalary);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee job position edited successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeJobPositionSalary(int id)
        {
            var jobPositionSalary = await _context.EmployeeJobPositionSalaries.FindAsync(id);
            if (jobPositionSalary == null)
            {
                TempData["Error"] = "Employee job position not found.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            jobPositionSalary.IsActive = false;
            jobPositionSalary.IsDeleted = true;

            _context.EmployeeJobPositionSalaries.Update(jobPositionSalary);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee job position deleted successfully.";
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        //[HttpPost]
        //private async Task MakeOtherEmployeeJobPositionsInactive(int id, int employeeId)
        //{
        //    var otherJobPositions = await _context.EmployeeJobPositionSalaries
        //        .Where(x => x.Id != id && x.EmployeeId == employeeId && x.IsActive)
        //        .ToListAsync();

        //    foreach (var position in otherJobPositions)
        //    {
        //        position.IsActive = false;
        //    }

        //    _context.EmployeeJobPositionSalaries.UpdateRange(otherJobPositions);
        //    await _context.SaveChangesAsync();
        //}

        public ActionResult MakeEmployeeJobPostionActive(int Id)
        {
            var result = _context.EmployeeJobPositionSalaries.FirstOrDefault(x => x.Id == Id);
            result.IsActive = true;
            result.IsDeleted = false;
            _context.Update(result);
            _context.SaveChanges();
          //  MakeOhterEmployeeJobPostionInactive(result.Id, result.EmployeeId);
            TempData["Success"] = "Operation successfully completed.";
            return Redirect(Request.Headers["Referer"].ToString());
        }
        public ActionResult MakeEmployeeJobPostionInactive(int Id)
        {
            var result = _context.EmployeeJobPositionSalaries.FirstOrDefault(x => x.Id == Id);
            result.IsActive = false;
            result.IsDeleted = false;
            _context.Update(result);
            _context.SaveChanges();
            TempData["Success"] = "Operation successfully completed.";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public ActionResult EditEmployeeJobPostionSalary(int EmployeeJobPositionSalarId, string EditStartDate, int EditPositionId, int EditEmployementTypeId, string EditPositionNumber)
        {
            var jobPositionSalary = _context.EmployeeJobPositionSalaries.FirstOrDefault(x=>x.Id==EmployeeJobPositionSalarId);
            jobPositionSalary.EmployedDate = EditStartDate;
            jobPositionSalary.PositionId = EditPositionId;
            jobPositionSalary.EmployementTypeId = EditEmployementTypeId;
            jobPositionSalary.PositionNumber = EditPositionNumber;
            jobPositionSalary.IsActive = true;
            jobPositionSalary.IsDeleted = false;
            _context.Update(jobPositionSalary);
            _context.SaveChanges();
            TempData["Success"] = Localization.Get("Employeejobpositioneditedsuccessfully");
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public ActionResult DeleteEmployeeJobPostionSalary(int Id)
        {
            var jobPositionSalary = _context.EmployeeJobPositionSalaries.FirstOrDefault(x=>x.Id==Id);

            jobPositionSalary.IsActive = false;
            jobPositionSalary.IsDeleted = true;
            _context.Update(jobPositionSalary);
            _context.SaveChanges();
            TempData["Success"] = Localization.Get("Employeejobpositiondeletedsuccessfully");
            return Redirect(Request.Headers["Referer"].ToString());
        }

    }

}