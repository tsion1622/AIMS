using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net;

namespace AIMS.Controllers
{
    public class OrganizationStructuresController : Controller
    {
        private readonly AIMSContext _context;
        private readonly CurrentUser _current;


        public OrganizationStructuresController(AIMSContext context , CurrentUser current)
        {
            _context = context;
            _current = current;
        }

        #region Index & Trash
        public IActionResult Index(string Sorting_Order, string Search_Data, string Filter_Value, int? Page_No, string SizeOfPage)
        {
            var organizationStructure = _context.OrganizationStructures
                .Include(o => o.AcademicYear)
                .Include(o => o.BranchDepartments)
                .ThenInclude(b => b.Department)
                .Include(o => o.BranchDepartments)
                .ThenInclude(b => b.Branch)
                .Where(x => !x.IsDeleted);

            if (Search_Data != null) Page_No = 1;
            else Search_Data = Filter_Value;

            ViewBag.FilterValue = Search_Data;

            if (!string.IsNullOrEmpty(Search_Data))
            {
                organizationStructure = organizationStructure.Where(d =>
                    d.Title.ToUpper().Contains(Search_Data.ToUpper()) ||
                    d.AcademicYear.Name.ToUpper().Contains(Search_Data.ToUpper()));
            }

            string currentSort = HttpContext.Session.GetString("CurrentSortOrder");

            if (!string.IsNullOrEmpty(Sorting_Order))
            {
                bool desc = currentSort == Sorting_Order;
                organizationStructure = organizationStructure.OrderBy($"{Sorting_Order} {(desc ? "descending" : "ascending")}");
                HttpContext.Session.SetString("CurrentSortOrder", desc ? Sorting_Order + "_dsc" : Sorting_Order);
            }
            else
            {
                organizationStructure = organizationStructure.OrderBy(x => x.Id);
            }

            int pageSize = 10;
            if (!string.IsNullOrEmpty(SizeOfPage))
            {
                pageSize = int.Parse(SizeOfPage);
                HttpContext.Session.SetString("Size_Of_Page", SizeOfPage);
            }
            else if (HttpContext.Session.GetString("Size_Of_Page") != null)
            {
                pageSize = int.Parse(HttpContext.Session.GetString("Size_Of_Page"));
            }

            int pageNumber = Page_No ?? 1;
            var pagedData = organizationStructure
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(organizationStructure.Count() / (double)pageSize);

            return View(pagedData);
        }

        public IActionResult Trash(string Sorting_Order, string Search_Data, string Filter_Value, int? Page_No, string SizeOfPage)
        {
            var organizationStructure = _context.OrganizationStructures
                .Include(o => o.AcademicYear)
                .Where(x => x.IsDeleted);

            int pageSize = string.IsNullOrEmpty(SizeOfPage) ? 10 : int.Parse(SizeOfPage);
            int pageNumber = Page_No ?? 1;

            var pagedData = organizationStructure
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return View(pagedData);
        }
        #endregion

        #region Recover & Delete
        public IActionResult Recover(int? id)
        {
            if (id == null) return BadRequest();

            var entity = _context.OrganizationStructures.Find(id);
            if (entity == null) return NotFound();

            entity.IsDeleted = false;
            entity.IsActive = true;
            _context.SaveChanges();

            TempData["Success"] = "Recovered Successfully";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult CompleteDelete(int? id)
        {
            if (id == null) return BadRequest();

            var entity = _context.OrganizationStructures.Find(id);
            if (entity == null) return NotFound();

            _context.OrganizationStructures.Remove(entity);
            _context.SaveChanges();

            TempData["Success"] = "Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult RecoverAll()
        {
            _context.Database.ExecuteSqlRaw("UPDATE OrganizationStructures SET IsActive=1, IsDeleted=0 WHERE IsDeleted=1");
            TempData["Success"] = "All Recovered";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult EmptyTrash()
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM OrganizationStructures WHERE IsDeleted=1");
            TempData["Success"] = "Trash Emptied";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult DeleteConfirmed(int id)
        {
            var entity = _context.OrganizationStructures.Find(id);
            entity.IsDeleted = true;
            entity.IsActive = false;
            _context.SaveChanges();
            TempData["Success"] = "Moved to Trash";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Details, Create, Edit
        public IActionResult Details(int? id, int? branchId, int? branchDepartmentId)
        {
            if (id == null) return BadRequest();

            var organizationStructure = _context.OrganizationStructures
                .Include(x => x.BranchDepartments)
                    .ThenInclude(b => b.Department)
                .Include(x => x.BranchDepartments)
                    .ThenInclude(b => b.Branch)
                .Include(x => x.BranchDepartments)
                    .ThenInclude(b => b.JobPositions)
                        .ThenInclude(j => j.JobTitle)
                .Include(x => x.BranchDepartments)
                    .ThenInclude(b => b.JobPositions)
                        .ThenInclude(j => j.JobPositionSalaries)
                            .ThenInclude(s => s.SalaryScale)
                .Include(x => x.BranchDepartments)
                    .ThenInclude(b => b.JobPositions)
                        .ThenInclude(j => j.JobPositionSalaries)
                            .ThenInclude(s => s.EmployeeJobPositionSalaries)
                .Include(x => x.AcademicYear)
                .FirstOrDefault(x => x.Id == id);

            if (organizationStructure == null) return NotFound();


            ViewBag.Ranks = _context.Ranks
    .Where(r => !r.IsDeleted)
    .ToList();

            int selectedBranchId = branchId
                ?? organizationStructure.BranchDepartments
                    .Select(x => x.BranchId)
                    .FirstOrDefault();

            ViewBag.SelectedBranchId = selectedBranchId;
            ViewBag.BranchDepartmentId = branchDepartmentId ?? 0;
            ViewBag.BranchName = organizationStructure.BranchDepartments
                .FirstOrDefault(x => x.BranchId == selectedBranchId)
                ?.Branch?.Name ?? "No branch selected";
            var parentBranchDepartments = organizationStructure.BranchDepartments
    .Where(x => x.BranchId == selectedBranchId && x.IsActive)
    .Select(s => new
    {
        s.Id,
        Name = s.Department.Name + " (" + s.Branch.Name + ")"
    })
    .ToList();

            ViewBag.ParentBranchDepartments = new SelectList(
                parentBranchDepartments,
                "Id",
                "Name",
                branchDepartmentId
            );

            var departments = _context.Departments
     .Where(d => d.IsActive && !d.IsDeleted) 
     .Select(d => new { d.Id, d.Name })
     .ToList();

            
            ViewBag.Departments = new SelectList(departments, "Id", "Name");
            var branches = _context.Branches
    .Where(b => b.IsActive && !b.IsDeleted)
    .Select(b => new
    {
        b.Id,
        b.Name
    })
    .ToList();
            ViewBag.JobTitleId = new SelectList(
    _context.JobTitles.Where(x => x.IsActive && !x.IsDeleted),
    "Id",
    "Name"
);

            ViewBag.Branchs = new SelectList(branches, "Id", "Name");


            return View(organizationStructure);
        }

        public IActionResult Create()
        {
            //ViewBag.ActionBy = new SelectList(
            //    _context.Employees.Where(x => !x.IsDeleted && x.IsActive),
            //    "Id", "IdNumber");

            ViewBag.AcademicYearId = new SelectList(
                _context.AcademicYears.Where(x => !x.IsDeleted && x.IsActive),
                "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrganizationStructure organizationStructure)
        {
            if (ModelState.IsValid)
            {
                organizationStructure.ActionBy= _current.GetActionBy();
                organizationStructure.AppliedDate= DateTime.Now;
                _context.OrganizationStructures.Add(organizationStructure);
                _context.SaveChanges();
                TempData["Success"] = "Organization Structure Created";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Error Occurred";
            return View(organizationStructure);
        }

      
        
        
        
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var entity = _context.OrganizationStructures.Find(id);
            if (entity == null) return NotFound();

            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(OrganizationStructure organizationStructure)
        {
            if (ModelState.IsValid)
            {
                _context.Update(organizationStructure);
                _context.SaveChanges();
                TempData["Success"] = "Organization Structure Updated";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Error Occurred";
            return View(organizationStructure);
        }
        #endregion
        private List<int> GetChildBranchDepartments(int? parentId)
        {
            var child = new List<int>();

            var branchDepartments = _context.BranchDepartments
                .Where(x => x.ParentId == parentId && x.IsActive)
                .ToList();

            foreach (var branchDepartment in branchDepartments)
            {
                
                child.AddRange(GetChildBranchDepartments(branchDepartment.Id));

               
                child.Add(branchDepartment.Id);
            }

            return child;
        }


        public IActionResult AddBranchDepartment(int OrganizationStructureId, int ParentId, int BranchId, int DepartmentId)
        {
            // Check if the BranchId exists and is active
            var branchExists = _context.Branches.Any(b => b.Id == BranchId && !b.IsDeleted && b.IsActive);
            if (!branchExists)
            {
                TempData["Error"] = "The selected Branch does not exist or is inactive.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            int? parentId = ParentId == 0 ? null : ParentId;

            var entity = _context.BranchDepartments
                .FirstOrDefault(x => x.OrganizationStructureId == OrganizationStructureId && x.BranchId == BranchId && x.DepartmentId == DepartmentId);

            if (entity == null)
            {
                entity = new BranchDepartment
                {
                    OrganizationStructureId = OrganizationStructureId,
                    ParentId = parentId,
                    BranchId = BranchId,
                    DepartmentId = DepartmentId,
                    IsActive = true,
                    IsDeleted = false
                };
                _context.BranchDepartments.Add(entity);
            }
            else
            {
                entity.ParentId = parentId;
                entity.IsActive = true;
                entity.IsDeleted = false;
                _context.Update(entity);
            }

            _context.SaveChanges();
            TempData["Success"] = "Branch Department Added";
            return Redirect(Request.Headers["Referer"].ToString());
        }

       
        
        public IActionResult EditBranchDepartment(int BranchDepartmentId, int? ParentBranchDepartmentId)
        {
            int? parentId = ParentBranchDepartmentId == 0 ? null : ParentBranchDepartmentId;

            var entity = _context.BranchDepartments.Find(BranchDepartmentId);
            entity.ParentId = parentId;
            entity.IsActive = true;
            entity.IsDeleted = false;

            _context.Update(entity);
            _context.SaveChanges();
            TempData["Success"] = "Branch Department Updated";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public JsonResult DeleteBranchDepartment(int Id)
        {
            var entity = _context.BranchDepartments.Find(Id);
            if (entity != null && !entity.JobPositions.Any(x => !x.IsDeleted))
            {
                entity.IsActive = false;
                entity.IsDeleted = true;
                _context.SaveChanges();
                TempData["Success"] = "Branch Department Deleted";
            }
            else
            {
                TempData["Info"] = "Cannot delete because active Job Positions exist";
            }

            return Json("success");
        }
        
        #region JobPosition
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateJobPosition(JobPosition jobPosition)
        {
           
            if (jobPosition.BranchDepartmentId <= 0)
                ModelState.AddModelError("", "Department is required.");

            if (jobPosition.RankId <= 0)
                ModelState.AddModelError("", "Rank is required.");

            if (jobPosition.JobTitleId <= 0)
                ModelState.AddModelError("", "Job title is required.");

            if (jobPosition.RequiredNumber <= 0)
                ModelState.AddModelError("", "Required number must be greater than zero.");

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill all required fields correctly.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            try
            {
                _context.JobPositions.Add(jobPosition);
                _context.SaveChanges();

                TempData["Success"] = "Job Position added successfully.";
            }
            catch (DbUpdateException ex)
            {
               
                TempData["Error"] = "Invalid data detected. Please check Rank, Department, and Job Title.";
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditJobPosition(int JobPositionId, int NewJobTitleId, int NewRequiredNumber)
        {
            var job = _context.JobPositions
                .FirstOrDefault(j => j.Id == JobPositionId && !j.IsDeleted);

            if (job == null)
            {
                TempData["Error"] = "Job Position not found.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (NewJobTitleId <= 0)
            {
                TempData["Error"] = "Invalid Job Title selected.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (NewRequiredNumber <= 0)
            {
                TempData["Error"] = "Required number must be greater than zero.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            job.JobTitleId = NewJobTitleId;
            job.RequiredNumber = NewRequiredNumber;

            _context.JobPositions.Update(job);
            _context.SaveChanges();

            TempData["Success"] = "Job Position updated successfully.";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public IActionResult JobPosition(int? id)
        {
            if (id == null)
                return BadRequest();

            var jobPosition = _context.JobPositions
                .Include(j => j.JobPositionSalaries)
                    .ThenInclude(s => s.EmployeeJobPositionSalaries)
                        .ThenInclude(ej => ej.Employee)
                .Include(j => j.JobPositionSalaries)
                    .ThenInclude(s => s.SalaryScale)
                .Include(j => j.JobTitle)
                .Include(j => j.BranchDepartment)
                    .ThenInclude(bd => bd.Department)
                .Include(j => j.BranchDepartment)
                    .ThenInclude(bd => bd.Branch)
                .FirstOrDefault(j => j.Id == id);

            if (jobPosition == null)
                return NotFound();

            // Populate dropdowns safely
            ViewBag.EmployementTypeId = new SelectList(
                _context.EmployementTypes
                    .Where(e => !e.IsDeleted && e.IsActive)
                    .ToList(),
                "Id",
                "Name"
            );

            ViewBag.EmployeeId = new SelectList(
                _context.Employees
                    .Where(e => !e.IsDeleted && e.IsActive)
                    .ToList(),
                "Id",
                "FullName" // make sure Employee has FullName property
            );

            ViewBag.PositionId = new SelectList(
                _context.Positions
                    .Where(p => !p.IsDeleted && p.IsActive)
                    .ToList(),
                "Id",
                "Name"
            );

            ViewBag.SalaryScaleId = _context.SalaryScales
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList();

            ViewBag.BrandColor = "primary";

            return View(jobPosition);
        }

        public JsonResult DeleteJobPosition(int Id)
        {
            var job = _context.JobPositions.Find(Id);
            job.IsActive = false;
            job.IsDeleted = true;

            _context.Update(job);
            _context.SaveChanges();
            TempData["Success"] = "Job Position Deleted";
            return Json("success");
        }
        #endregion

        #region JobDescription
        public IActionResult AddJobDescription(int JobPositionId, string Description, string Criteria)
        {
            var jobDesc = new JobDescription
            {
                JobPositionId = JobPositionId,
                Description = Description,
                Criteria = Criteria,
                IsActive = true,
                IsDeleted = false
            };

            _context.JobDescriptions.Add(jobDesc);
            _context.SaveChanges();
            TempData["Success"] = "Job Description Added";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public IActionResult EditJobDescription(int JobDescriptionId, string NewDescription, string NewCriteria)
        {
            var jobDesc = _context.JobDescriptions.Find(JobDescriptionId);
            jobDesc.Description = NewDescription;
            jobDesc.Criteria = NewCriteria;
            jobDesc.IsActive = true;
            jobDesc.IsDeleted = false;

            _context.Update(jobDesc);
            _context.SaveChanges();
            TempData["Success"] = "Job Description Updated";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public JsonResult DeleteJobDescription(int Id)
        {
            var jobDesc = _context.JobDescriptions.Find(Id);
            jobDesc.IsActive = false;
            jobDesc.IsDeleted = true;

            _context.Update(jobDesc);
            _context.SaveChanges();
            TempData["Success"] = "Job Description Deleted";
            return Json("success");
        }
        #endregion

        #region Export
        public IActionResult Export()
        {
            var table = new DataTable("OrganizationStructures");
            table.Columns.Add("Title");
            table.Columns.Add("Description");
            table.Columns.Add("AcademicYear");

            foreach (var item in _context.OrganizationStructures.Include(x => x.AcademicYear).Where(x => !x.IsDeleted))
            {
                table.Rows.Add(item.Title, item.Description, item.AcademicYear?.Name);
            }

            using var wb = new XLWorkbook();
            wb.Worksheets.Add(table);
            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "OrganizationStructures.xlsx");
        }
        #endregion
    }
}
