using AIMS.Models;
using AIMS.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class StudentsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser, StudentManager sm) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext = httpContext;
        private readonly CurrentUser _currentUser = currentUser;
        private readonly StudentManager _sm = sm;

        [HttpPost]
        public IActionResult GetStudents()
        {
            var session = _httpContext.HttpContext.Session;
            int batchId = session.GetInt32("BatchId") ?? 0;
            int sectionId = session.GetInt32("SectionId") ?? 0;

            var query = _context.Students
                .Where(x => x.StudentBatches.Any(sb => sb.BatchId == batchId && !sb.IsDeleted) && !x.IsDeleted);

            if (sectionId > 0)
            {
                query = query.Where(x => x.StudentBatches.Any(sb => sb.SectionId == sectionId));
            }
            else if (sectionId == -1)
            {
                query = query.Where(x => x.StudentBatches.Any(sb => sb.SectionId == null));
            }

            var selectedStudents = query.Select(s => new
            {
                s.Id,
                s.IdNumber,
                s.FirstName,
                s.MiddleName,
                FullName =$"{s.FirstName} {s.MiddleName} {s.LastName}" ,
                Sex = s.Sex.Name,
                s.DateOfBirth,
                Nationality = s.Nationality.Name,
                s.IsActive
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

                var returnData = (from manudata in selectedStudents select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m => m.FirstName.Contains(searchValue) || m.MiddleName.Contains(searchValue));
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

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            var student = await _context.Students
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Nationality)
                .Include(s => s.Sex)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(student);
        }

        public IActionResult Create()
        {
            Student student = new Student();
            GetSelectLists(student);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdNumber,FirstName,MiddleName,LastName,SexId,DateOfBirth,NationalityId,ActionBy,CreatedDate,IsActive")] Student student)
        {
            var _session = _httpContext.HttpContext.Session;
            int? batchId = _session.GetInt32("BatchId");
            if (batchId == null)
                return RedirectToAction("Index");

            if (_sm.IsStudentIdExist(student.IdNumber))
            {
                TempData["Error"] = $"Student with ID Number {student.IdNumber} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            if (_sm.IsStudentExist(student.FirstName,student.MiddleName,student.LastName))
            {
                TempData["Error"] = $"Student with Name {student.FirstName} {student.MiddleName} {student.LastName} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            student.CreatedDate = DateOnly.FromDateTime(DateTime.Now);
            student.ActionBy = _currentUser.GetActionBy();

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                int? sectionId = _session.GetInt32("SectionId") > 0 ? _session.GetInt32("SectionId") : null;
                _sm.AddBatch(student.Id, batchId.Value, sectionId);
                TempData["Success"] = "student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occurred while saving student. Please review your input.";
            GetSelectLists(student);
            return View(student);
        }
        private void GetSelectLists(Student model)
        {
            ViewData["NationalityId"] = new SelectList(_context.Countries.Where(x => x.IsDeleted == false), "Id", "Name", model.NationalityId);
            ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => x.IsDeleted == false), "Id", "Name",model.SexId);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            GetSelectLists(student); 
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdNumber,FirstName,MiddleName,LastName,SexId,DateOfBirth,NationalityId,ActionBy,CreatedDate,IsActive")] Student student)
        {
            if (id != student.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            if (_sm.IsStudentIdExist(id,student.IdNumber))
            {
                TempData["Error"] = $"Student with ID Number {student.IdNumber} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            if (_sm.IsStudentExist(id,student.FirstName, student.MiddleName, student.LastName))
            {
                TempData["Error"] = $"Student with Name {student.FirstName} {student.MiddleName} {student.LastName} exist in the database!";
                GetSelectLists(student);
                return View(student);
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "Student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occurred while saving student. Please review your input.";
            GetSelectLists(student); 
            return View(student);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Students == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var student = await _context.Students
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Nationality)
                .Include(s => s.Sex)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Students == null)
            {
                return Problem("Entity set 'AIMSContext.Students'  is null.");
            }
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                 student.IsDeleted = true;
                _context.Update(student);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
          return _context.Students.Any(e => e.Id == id);
        }

        [HttpPost]
        public async Task<JsonResult> Import(IFormFile file)
        {
            var _session = _httpContext.HttpContext.Session;
            int? batchId = _session.GetInt32("BatchId");
            var importResults = new List<ImportErrorViewModel>();
            if (batchId == null)
            {
                importResults.Add(new ImportErrorViewModel
                {
                    Title = "Batch Not Selected",
                    Description = "Please select a batch before importing students.",
                    IsSuccess = false
                });
                return Json(importResults);
            }

            int? sectionId = _session.GetInt32("SectionId");
            if (sectionId == 0 || sectionId == -1)
                sectionId = null;

            if (file == null || file.Length == 0)
            {
                importResults.Add(new ImportErrorViewModel
                {
                    Title = "No File Selected",
                    Description = "Please select a valid file to import.",
                    IsSuccess=false
                });
                return Json(importResults);
            }

            string fileExtension = Path.GetExtension(file.FileName);
            if (fileExtension != ".xls" && fileExtension != ".xlsx")
            {
                importResults.Add(new ImportErrorViewModel
                {
                    Title = "Selected File is not Excel",
                    Description = "Please select a valid Excel file to import.",
                    IsSuccess = false
                });
                return Json(importResults);
            }

            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Imports", "Students", batchId.ToString());
            Directory.CreateDirectory(basePath);

            string filePath = Path.Combine(basePath, Path.GetFileName(file.FileName));

            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch
                {
                    throw;
                }
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var importResult = _sm.ImportStudents(filePath, batchId.Value, sectionId);
            importResults.AddRange(importResult);
            return Json(importResults);
        }

    }
}
