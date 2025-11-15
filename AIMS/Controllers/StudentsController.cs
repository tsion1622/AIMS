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
    public class StudentsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext = httpContext;
        private readonly CurrentUser _currentUser = currentUser;

        [HttpPost]
        public IActionResult GetStudents()
        {
            var _session = _httpContext.HttpContext.Session;
            int batchId = _session.GetInt32("BatchId") ?? 0;
            int sectionId = _session.GetInt32("SectionId") ?? 0;

            var students = _context.Students
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Nationality)
                .Include(s => s.Sex)
                .Include(s => s.StudentBatches)
                
                .Where(x =>x.StudentBatches.Any(sb=>sb.BatchId==batchId && sb.SectionId== sectionId)&& !x.IsDeleted)
                

                .Select(s => new
                {
                    s.Id,
                    s.IdNumber,
                    FullName = s.FirstName + " " + s.MiddleName + " " + s.LastName,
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

                var returnData = students;

                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }

                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m => m.FullName.Contains(searchValue));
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
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(student);
        }

       
        public IActionResult Create()
        {
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            ViewData["NationalityId"] = new SelectList(_context.Countries  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["SexId"] = new SelectList(_context.Sexes  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdNumber,FirstName,MiddleName,LastName,SexId,DateOfBirth,NationalityId,ActionBy,CreatedDate,IsActive")] Student student)
        {
            var session = _httpContext.HttpContext.Session;
            int? batchId = session.GetInt32("BatchId");
            if (batchId == null)
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                _addBatch(student.Id, batchId.Value);
                TempData["Success"] = "student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving student. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", student.ActionBy);
            ViewData["NationalityId"] = new SelectList(_context.Countries .Where(x=>x.IsDeleted==false), "Id", "Name", student.NationalityId);
            ViewData["SexId"] = new SelectList(_context.Sexes .Where(x=>x.IsDeleted==false), "Id", "Name", student.SexId);
            return View(student);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Students == null)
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
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", student.ActionBy);
            ViewData["NationalityId"] = new SelectList(_context.Countries  .Where(x=>x.IsDeleted==false), "Id", "Name", student.NationalityId);
            ViewData["SexId"] = new SelectList(_context.Sexes  .Where(x=>x.IsDeleted==false), "Id", "Name", student.SexId);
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
                TempData["Success"] = "student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving student. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", student.ActionBy);
            ViewData["NationalityId"] = new SelectList(_context.Countries  .Where(x=>x.IsDeleted==false), "Id", "Name", student.NationalityId);
            ViewData["SexId"] = new SelectList(_context.Sexes  .Where(x=>x.IsDeleted==false), "Id", "Name", student.SexId);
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
            var session = _httpContext.HttpContext.Session;
            var importResults = new List<ImportError>();

           
            int? batchId = session.GetInt32("BatchId");
            if (batchId == null)
            {
                return Json(importResults);
            }

           
            int? sectionId = session.GetInt32("SectionId");
            if (sectionId == 0 || sectionId == -1)
            {
                sectionId = null;
            }

          
            if (file == null || file.Length == 0)
            {
                return Json(importResults);
            }

            string fileExtension = Path.GetExtension(file.FileName);
            if (fileExtension != ".xls" && fileExtension != ".xlsx")
            {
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
                    
                }
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return Json(importResults);
        }

        private void _addBatch(int studentId, int batchId)
        {

            var studentBatch = _context.StudentBatches
                .FirstOrDefault(x => x.StudentId == studentId && x.BatchId == batchId);

            if (studentBatch == null)
            {
                 studentBatch = new StudentBatch
                {
                    StudentId = studentId,
                    BatchId = batchId,
                    ActionBy = _currentUser.GetActionBy(),
                    StudentStatuseId = 1,
                    IsActive = true,
                    IsDeleted = false
                };
                _context.StudentBatches.Add(studentBatch);
            }
            else
            {
                studentBatch.IsActive = true;
                studentBatch.IsDeleted = false;
                _context.Update(studentBatch);
            }

            _context.SaveChanges();
        }
    }
}
