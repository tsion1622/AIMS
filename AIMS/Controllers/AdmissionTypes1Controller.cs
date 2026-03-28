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
    public class AdmissionTypes1Controller : Controller
    {
        private readonly AIMSContext _context;
        public AdmissionTypes1Controller(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetAdmissionTypes1()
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
                var returnData = (from manudata in _context.AdmissionTypes.Where(x=>x.IsDeleted==false) select manudata);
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

        // GET: AdmissionTypes1

       
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> Index()
        //{
              //return View(await _context.AdmissionTypes.Where(x=>!x.IsDeleted).ToListAsync());
        //}


        // GET: AdmissionTypes1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.AdmissionTypes == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var admissionType = await _context.AdmissionTypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (admissionType == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }

            return View(admissionType);
        }

        // GET: AdmissionTypes1/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,IsActive")] AdmissionType admissionType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(admissionType);
                await _context.SaveChangesAsync();
                TempData["Success"] = "admissionType saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving admissionType. Please review your input.";
            return View(admissionType);
        }

        // GET: AdmissionTypes1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.AdmissionTypes == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var admissionType = await _context.AdmissionTypes.FindAsync(id);
            if (admissionType == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            return View(admissionType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,IsActive")] AdmissionType admissionType)
        {
            if (id != admissionType.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(admissionType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdmissionTypeExists(admissionType.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "admissionType saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving admissionType. Please review your input.";
            return View(admissionType);
        }

        // GET: AdmissionTypes1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.AdmissionTypes == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var admissionType = await _context.AdmissionTypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (admissionType == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(admissionType);
        }

        // POST: AdmissionTypes1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.AdmissionTypes == null)
            {
                return Problem("Entity set 'AIMSContext.AdmissionTypes'  is null.");
            }
            var admissionType = await _context.AdmissionTypes.FindAsync(id);
            if (admissionType != null)
            {
                 admissionType.IsDeleted = true;
                _context.Update(admissionType);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdmissionTypeExists(int id)
        {
          return _context.AdmissionTypes.Any(e => e.Id == id);
        }
    }
}
