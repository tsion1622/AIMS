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
    public class AwardLevelsController : Controller
    {
        private readonly AIMSContext _context;
        public AwardLevelsController(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetAwardLevels()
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
                var returnData = (from manudata in _context.AwardLevels.Where(x=>x.IsDeleted==false) select manudata);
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

        // GET: AwardLevels

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
              //return View(await _context.AwardLevels.Where(x=>!x.IsDeleted).ToListAsync());
        //}


        // GET: AwardLevels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.AwardLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var awardLevel = await _context.AwardLevels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (awardLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(awardLevel);
        }

        // GET: AwardLevels/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,IsActive")] AwardLevel awardLevel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(awardLevel);
                await _context.SaveChangesAsync();
                TempData["Success"] = "awardLevel saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving awardLevel. Please review your input.";
            return View(awardLevel);
        }

        // GET: AwardLevels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.AwardLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var awardLevel = await _context.AwardLevels.FindAsync(id);
            if (awardLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            return View(awardLevel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,IsActive")] AwardLevel awardLevel)
        {
            if (id != awardLevel.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(awardLevel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AwardLevelExists(awardLevel.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "awardLevel saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving awardLevel. Please review your input.";
            return View(awardLevel);
        }

        // GET: AwardLevels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.AwardLevels == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var awardLevel = await _context.AwardLevels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (awardLevel == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(awardLevel);
        }

        // POST: AwardLevels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.AwardLevels == null)
            {
                return Problem("Entity set 'AIMSContext.AwardLevels'  is null.");
            }
            var awardLevel = await _context.AwardLevels.FindAsync(id);
            if (awardLevel != null)
            {
                 awardLevel.IsDeleted = true;
                _context.Update(awardLevel);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AwardLevelExists(int id)
        {
          return _context.AwardLevels.Any(e => e.Id == id);
        }
    }
}
