using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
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
    public class SubjectsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser, StudentManager sm) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext = httpContext;
        private readonly CurrentUser _currentUser = currentUser;
        private readonly StudentManager _sm = sm;

        [HttpPost]
        public IActionResult GetSubjects()
        {
            int batchId = _httpContext.HttpContext.Session.GetInt32("BatchId") ?? 0;

            var query = _context.Subjects
                .Include(s => s.Category)
                .Include(s => s.GradeLevel)
                .Include(s => s.Stream)
                .Where(x => x.IsDeleted == false);

            if (batchId > 0)
            {
                var batch = _context.Batches.FirstOrDefault(b => b.Id == batchId);
                if (batch != null)
                {
                    query = query.Where(s => s.GradeLevelId == batch.GradeLevelId && s.StreamId == batch.SteamId);
                }
            }

            var subjects = query
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Code,
                    Category = s.Category != null ? s.Category.Name : "",
                    GradeLevel = s.GradeLevel != null ? s.GradeLevel.Name : "",
                    Stream = s.Stream != null ? s.Stream.Name : "",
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
                var returnData = (from manudata in subjects select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m => m.Name.Contains(searchValue));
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

        // GET: Subjects

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
            //var aIMSContext = _context.Subjects.Include(s => s.Category).Include(s => s.GradeLevel).Include(s => s.Stream);
            //return View(await aIMSContext.ToListAsync());
        //}


        // GET: Subjects/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Subjects == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var subject = await _context.Subjects
                .Include(s => s.Category)
                .Include(s => s.GradeLevel)
                .Include(s => s.Stream)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (subject == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(subject);
        }

        // GET: Subjects/Create
        public IActionResult Create()
        {
           
         
            ViewData["CategoryId"] = new SelectList(_context.SubjectCategories  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=> x.IsDeleted==false), "Id", "Name");
            ViewData["StreamId"] = new SelectList(_context.Streams  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StreamId,GradeLevelId,CategoryId,Name,Code,IsActive")] Subject subject)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subject);
                await _context.SaveChangesAsync();
                TempData["Success"] = "subject saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving subject. Please review your input.";
            ViewData["CategoryId"] = new SelectList(_context.SubjectCategories .Where(x=>x.IsDeleted==false), "Id", "Name", subject.CategoryId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels .Where(x=>x.IsDeleted==false), "Id", "Name", subject.GradeLevelId);
            ViewData["StreamId"] = new SelectList(_context.Streams .Where(x=>x.IsDeleted==false), "Id", "Name", subject.StreamId);
            return View(subject);
        }

        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Subjects == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["CategoryId"] = new SelectList(_context.SubjectCategories  .Where(x=>x.IsDeleted==false), "Id", "Name", subject.CategoryId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name", subject.GradeLevelId);
            ViewData["StreamId"] = new SelectList(_context.Streams  .Where(x=>x.IsDeleted==false), "Id", "Name", subject.StreamId);
            return View(subject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StreamId,GradeLevelId,CategoryId,Name,Code,IsActive")] Subject subject)
        {
            if (id != subject.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subject);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubjectExists(subject.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "subject saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving subject. Please review your input.";
            ViewData["CategoryId"] = new SelectList(_context.SubjectCategories  .Where(x=>x.IsDeleted==false), "Id", "Name", subject.CategoryId);
            ViewData["GradeLevelId"] = new SelectList(_context.GradeLevels  .Where(x=>x.IsDeleted==false), "Id", "Name", subject.GradeLevelId);
            ViewData["StreamId"] = new SelectList(_context.Streams  .Where(x=>x.IsDeleted==false), "Id", "Name", subject.StreamId);
            return View(subject);
        }

        // GET: Subjects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Subjects == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var subject = await _context.Subjects
                .Include(s => s.Category)
                .Include(s => s.GradeLevel)
                .Include(s => s.Stream)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (subject == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Subjects == null)
            {
                return Problem("Entity set 'AIMSContext.Subjects'  is null.");
            }
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                 subject.IsDeleted = true;
                _context.Update(subject);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubjectExists(int id)
        {
          return _context.Subjects.Any(e => e.Id == id);
        }
    }
}
