using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AIMS.Models;

namespace AIMS.Controllers
{
    public class AcademicInstitutionsController : Controller
    {
        private readonly AIMSContext _context;
        public AcademicInstitutionsController(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetAcademicInstitutions()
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
                var returnData = (from manudata in _context.AcademicInstitutions.Where(x=>x.IsDeleted==false) select manudata);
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

        // GET: AcademicInstitutions

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
            //var aIMSContext = _context.AcademicInstitutions.Include(a => a.Country);
            //return View(await aIMSContext.ToListAsync());
        //}


        // GET: AcademicInstitutions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.AcademicInstitutions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var academicInstitution = await _context.AcademicInstitutions
                .Include(a => a.Country)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (academicInstitution == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(academicInstitution);
        }

        // GET: AcademicInstitutions/Create
        public IActionResult Create()
        {
            ViewData["CountryId"] = new SelectList(_context.Countries  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,CountryId,IsActive")] AcademicInstitution academicInstitution)
        {
            if (ModelState.IsValid)
            {
                _context.Add(academicInstitution);
                await _context.SaveChangesAsync();
                TempData["Success"] = "academicInstitution saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving academicInstitution. Please review your input.";
            ViewData["CountryId"] = new SelectList(_context.Countries .Where(x=>x.IsDeleted==false), "Id", "Name", academicInstitution.CountryId);
            return View(academicInstitution);
        }

        // GET: AcademicInstitutions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.AcademicInstitutions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var academicInstitution = await _context.AcademicInstitutions.FindAsync(id);
            if (academicInstitution == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            ViewData["CountryId"] = new SelectList(_context.Countries  .Where(x=>x.IsDeleted==false), "Id", "Name", academicInstitution.CountryId);
            return View(academicInstitution);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,CountryId,IsActive")] AcademicInstitution academicInstitution)
        {
            if (id != academicInstitution.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(academicInstitution);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AcademicInstitutionExists(academicInstitution.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "academicInstitution saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving academicInstitution. Please review your input.";
            ViewData["CountryId"] = new SelectList(_context.Countries  .Where(x=>x.IsDeleted==false), "Id", "Name", academicInstitution.CountryId);
            return View(academicInstitution);
        }

        // GET: AcademicInstitutions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.AcademicInstitutions == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var academicInstitution = await _context.AcademicInstitutions
                .Include(a => a.Country)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (academicInstitution == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(academicInstitution);
        }

        // POST: AcademicInstitutions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.AcademicInstitutions == null)
            {
                return Problem("Entity set 'AIMSContext.AcademicInstitutions'  is null.");
            }
            var academicInstitution = await _context.AcademicInstitutions.FindAsync(id);
            if (academicInstitution != null)
            {
                 academicInstitution.IsDeleted = true;
                _context.Update(academicInstitution);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AcademicInstitutionExists(int id)
        {
          return _context.AcademicInstitutions.Any(e => e.Id == id);
        }
    }
}
