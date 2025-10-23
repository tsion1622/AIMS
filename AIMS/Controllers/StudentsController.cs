using AIMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Controllers
{
    public class StudentsController(AIMSContext context) : Controller
    {
        private readonly AIMSContext _context = context;

        [HttpPost]
        public IActionResult GetStudents()
        {
            var students = _context.Students.Where(x => x.IsDeleted == false)
                .Include(s => s.ActionByNavigation)
                .Include(s => s.Nationality)
                .Include(s=> s.Sex)
                .Select(s => new
                {
                    s.Id,
                    s.IdNumber,
                    FullName=$"{s.FirstName} {s.MiddleName} {s.LastName}" ,
                    Sex= s.Sex.Name,
                    s.DateOfBirth,
                    Nationality=s.Nationality.Name,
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
                var returnData = (from manudata in students select manudata);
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

        // GET: Students

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
            //var aIMSContext = _context.Students.Include(s => s.ActionByNavigation).Include(s => s.Nationality).Include(s => s.Sex);
            //return View(await aIMSContext.ToListAsync());
        //}


        // GET: Students/Details/5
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

        // GET: Students/Create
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
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "student saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving student. Please review your input.";
            ViewData["ActionBy"] = new SelectList(_context.Employees .Where(x=>x.IsDeleted==false), "Id", "FirstName", student.ActionBy);
            ViewData["NationalityId"] = new SelectList(_context.Countries .Where(x=>x.IsDeleted==false), "Id", "Name", student.NationalityId);
            ViewData["SexId"] = new SelectList(_context.Sexes .Where(x=>x.IsDeleted==false), "Id", "Name", student.SexId);
            return View(student);
        }

        // GET: Students/Edit/5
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

        // GET: Students/Delete/5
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

        // POST: Students/Delete/5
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
    }
}
