using ClosedXML.Excel;
using AIMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;
using System.Reflection;

namespace AIMS.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly AIMSContext _context;
        public ApplicationsController(AIMSContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult GetApplications ()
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
                var returnData = (from manudata in _context.Applications.Where(x=>x.IsDeleted==false) select manudata);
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

        
        public async Task<IActionResult> Index()
        {
            return View(await _context.Applications.Where(x => !x.IsDeleted).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Applications == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var application = await _context.Applications
                .Include(a => a.MenuCategories).ThenInclude(mc => mc.Menus)
                .Include(a => a.MenuCategories).ThenInclude(m => m.MenuType)
                .Include(a => a.MenuCategories).ThenInclude(m => m.Parent)

                .FirstOrDefaultAsync(m => m.Id == id);
            if (application == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }
            ViewData["ApplicationId"] = new SelectList(_context.Applications.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["MenuTypeId"] = new SelectList(_context.MenuTypes.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["ParentId"] = new SelectList(_context.MenuCategories.Where(x => x.IsDeleted == false), "Id", "Name");

            return View(application);
        }

      
        public IActionResult Create()
        {
            return View();
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Acronym,Icon,Code,Color,Version,Description,Url,SortOrder,IsActive,IsDeleted")] Application application)
        {
            if (ModelState.IsValid)
            {
                _context.Add(application);
                await _context.SaveChangesAsync();
                TempData["Success"] = "application saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving application. Please review your input.";
            return View(application);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Applications == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var application = await _context.Applications.FindAsync(id);
            if (application == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            return View(application);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Acronym,Icon,Code,Color,Version,Description,Url,SortOrder,IsActive,IsDeleted")] Application application)
        {
            if (id != application.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(application);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApplicationExists(application.Id))
                    {
                        TempData["Error"] = "The information you're looking for was not found!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "application saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "An error occured while saving application. Please review your input.";
            return View(application);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Applications == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var application = await _context.Applications
                .FirstOrDefaultAsync(m => m.Id == id);
            if (application == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }
            return View(application);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Applications == null)
            {
                return Problem("Entity set 'AIMSContext.Applications'  is null.");
            }
            var application = await _context.Applications.FindAsync(id);
            if (application != null)
            {
                 application.IsActive = false;
                 application.IsDeleted = true;
                _context.Update(application);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        
        [HttpPost]
        public IActionResult AddMenuCategory(int ApplicationId, string name, int OrderNumber, int menuTypeId, string icon, int parentId)
        {
            var application = _context.Applications.Find(ApplicationId);
            var menuCategory = application.MenuCategories.FirstOrDefault(m => m.Name == name && m.IsDeleted == false);
            if (menuCategory != null)
            {
                TempData["Error"] = "Menu Category with this name already exists.";
                return RedirectToAction("Details", new { id = ApplicationId });
            }

            int nextOrderNumber = _context.MenuCategories
               .Where(u => u.ApplicationId == ApplicationId && !u.IsDeleted)
               .Select(u => (int?)u.OrderNumber)
               .Max() ?? 0;

            var newMenuCategory = new MenuCategory
            {
                Name = name,

                MenuTypeId = menuTypeId,
                Icon = icon,
                ApplicationId = ApplicationId,
                ParentId = parentId > 0 ? parentId : null,
                OrderNumber = nextOrderNumber + 1,
                IsActive = true,
                IsDeleted = false

            };
            _context.MenuCategories.Add(newMenuCategory);
            _context.SaveChanges();
            TempData["Success"] = "Menu Category added successfully.";

            return RedirectToAction("Details");
        }

        [HttpPost]
        public IActionResult EditMenuCategory(int id, int applicationId, string name, int menuTypeId, string icon, int parentId)
        {
            var menuCategory = _context.MenuCategories
                .Include(mc => mc.Application)
                .FirstOrDefault(mc => mc.Id == id && !mc.IsDeleted);

            if (menuCategory == null)
            {
                TempData["Error"] = "Menu Category not found.";
                return RedirectToAction("Details", "Applications", new { id = applicationId });
            }

           
            if (parentId == id)
            {
                TempData["Error"] = "A category cannot be its own parent.";
                return RedirectToAction("Details", "Applications", new { id = applicationId });
            }

            int nextOrderNumber = _context.MenuCategories
              .Where(u => u.ApplicationId == applicationId && !u.IsDeleted)
              .Select(u => (int?)u.OrderNumber)
              .Max() ?? 0;

            if (parentId != 0 && !_context.MenuCategories.Any(x => x.Id == parentId && !x.IsDeleted))
            {
                TempData["Error"] = "Selected parent category does not exist.";
                return RedirectToAction("Details", "Applications", new { id = applicationId });
            }

            
            var duplicate = _context.MenuCategories
                .FirstOrDefault(mc => mc.ApplicationId == applicationId &&
                                      mc.Id != id &&
                                      mc.Name == name &&
                                      !mc.IsDeleted);

            if (duplicate != null)
            {
                TempData["Error"] = "A Menu Category with this name already exists.";
                return RedirectToAction("Details", "Applications", new { id = applicationId });
            }

           
            menuCategory.Name = name;
            menuCategory.MenuTypeId = menuTypeId;
            menuCategory.Icon = icon;
            menuCategory.ApplicationId = applicationId;
            menuCategory.ParentId = parentId == 0 ? null : parentId;
            menuCategory.OrderNumber = nextOrderNumber + 1;

            _context.MenuCategories.Update(menuCategory);
            _context.SaveChanges();

            TempData["Success"] = "Menu Category updated successfully.";
            return RedirectToAction("Details", "Applications", new { id = applicationId });
        }


        private bool ApplicationExists(int id)
        {
          return _context.Applications.Any(e => e.Id == id);
        }

        public JsonResult GetUnsavedMenus()
        {
            var savedMenus = _context.Menus
                .Select(m => new { m.Action, m.Controller })
                .ToHashSet(); // For fast lookup

            var result = Assembly.GetExecutingAssembly()
                 .GetTypes()
                 .Where(type => typeof(Controller).IsAssignableFrom(type))
                 .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
                 .Where(m => !m.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false))
                 .Select(m => new
                 {
                     ControllerName = m.DeclaringType.Name.Replace("Controller", ""),
                     ActionName = m.Name
                 })
                 .Where(x => !savedMenus.Any(sm =>
                     sm.Action == x.ActionName && sm.Controller == x.ControllerName))
                 .GroupBy(x => x.ControllerName)
                 .Select(g => new Controlr
                 {
                     Name = g.Key,
                     ctrlMenus = g.Select(a => new CtrlMenu { Name = a.ActionName }).DistinctBy(m => m.Name).ToList()
                 })
                 .ToList();


            return Json(result);
        }



        [HttpPost]
        public IActionResult AddMenu(int menuCategoryId, string title, string controller, string action, int? orderNumber)
        {
            var menuCategory = _context.MenuCategories
                .Include(mc => mc.Menus)
                .FirstOrDefault(mc => mc.Id == menuCategoryId && !mc.IsDeleted);

            if (menuCategory == null)
            {
                TempData["Error"] = "Menu category not found.";
                return RedirectToAction("Details", new { id = menuCategoryId });
            }

            var duplicate = menuCategory.Menus
                .FirstOrDefault(m => m.Title == title && !m.IsDeleted);

            if (duplicate != null)
            {
                TempData["Error"] = "A menu with this title already exists in the selected category.";
                return RedirectToAction("Details", new { id = menuCategory.ApplicationId });
            }

            var newMenu = new Menu
            {
                MenuCategoryId = menuCategoryId,
                Title = title,
                Controller = controller,
                Action = action,
                OrderNumber = orderNumber,
                IsMenu = true,
                IsTraceable = false,
                IsActive = true,
                IsDeleted = false
            };

            _context.Menus.Add(newMenu);
            _context.SaveChanges();

            TempData["Success"] = "Menu added successfully.";
            return RedirectToAction("Details", "Applications", new { id = menuCategory.ApplicationId });
        }

        [HttpPost]
        public IActionResult EditMenu(int id, string title, string controller, string action, int? orderNumber)
        {
            var menu = _context.Menus
                .Include(m => m.MenuCategory)
                .FirstOrDefault(m => m.Id == id && !m.IsDeleted);

            if (menu == null)
            {
                TempData["Error"] = "Menu not found.";
                return RedirectToAction("Index", "Applications");
            }

            var duplicate = _context.Menus
                     .Where(m => m.MenuCategoryId == menu.MenuCategoryId && m.Id != id && !m.IsDeleted)
                     .FirstOrDefault(m => m.Title == title);


            if (duplicate != null)
            {
                TempData["Error"] = "Another menu with this title already exists in the same category.";
                return RedirectToAction("Details", "Applications", new { id = menu.MenuCategory.ApplicationId });
            }


            menu.Title = title;
            menu.Controller = controller;
            menu.Action = action;
            menu.OrderNumber = orderNumber;
            menu.IsMenu = true;
            menu.IsTraceable = false;

            _context.Menus.Update(menu);
            _context.SaveChanges();

            TempData["Success"] = "Menu updated successfully.";
            return RedirectToAction("Details", "Applications", new { id = menu.MenuCategory.ApplicationId });
        }

        [HttpPost]
        public IActionResult saveMenu([FromBody] MenuDto menu)
        {
            // Save logic here, e.g. check if exists, then add or update
            _context.Menus.Add(new Menu
            {
                Controller = menu.ControllerName,
                Action = menu.ActionName,
                Title = menu.Title,
                MenuCategoryId = menu.MenuCategoryId,
                IsMenu = menu.IsMenu,
                IsActive=true,
                IsDeleted=false
            });
            _context.SaveChanges();

            return Ok();
        }


    }
    public class MenuDto
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string Title { get; set; }
        public int MenuCategoryId { get; set; }
        public bool IsMenu { get; set; }
    }

}
