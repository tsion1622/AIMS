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
    public class EducationalLevelsController : Controller
    {
        private readonly AIMSContext _context;
        public EducationalLevelsController(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetEducationalLevels()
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
                var returnData = (from manudata in _context.EducationalLevels.Where(x=>x.IsDeleted==false) select manudata);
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

        // GET: EducationalLevels

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
              //return View(await _context.EducationalLevels.Where(x=>!x.IsDeleted).ToListAsync());
        //}


        // GET: EducationalLevels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.EducationalLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var educationalLevel = await _context.EducationalLevels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (educationalLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(educationalLevel);
        }

        // GET: EducationalLevels/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,IsActive")] EducationalLevel educationalLevel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(educationalLevel);
                await _context.SaveChangesAsync();
                TempData["Success"] = "educationalLevel saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving educationalLevel. Please review your input.";
            return View(educationalLevel);
        }

        // GET: EducationalLevels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.EducationalLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var educationalLevel = await _context.EducationalLevels.FindAsync(id);
            if (educationalLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            return View(educationalLevel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,IsActive")] EducationalLevel educationalLevel)
        {
            if (id != educationalLevel.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(educationalLevel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EducationalLevelExists(educationalLevel.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "educationalLevel saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving educationalLevel. Please review your input.";
            return View(educationalLevel);
        }

        // GET: EducationalLevels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.EducationalLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var educationalLevel = await _context.EducationalLevels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (educationalLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(educationalLevel);
        }

        // POST: EducationalLevels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.EducationalLevels == null)
            {
                return Problem("Entity set 'AIMSContext.EducationalLevels'  is null.");
            }
            var educationalLevel = await _context.EducationalLevels.FindAsync(id);
            if (educationalLevel != null)
            {
                 educationalLevel.IsDeleted = true;
                _context.Update(educationalLevel);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EducationalLevelExists(int id)
        {
          return _context.EducationalLevels.Any(e => e.Id == id);
        }
    }
}
