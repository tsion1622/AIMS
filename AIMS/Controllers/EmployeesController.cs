using AIMS.Models;
using AIMS.Utilities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Hosting;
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
    public class EmployeesController : Controller
    {
        private readonly AIMSContext _context;
        private readonly CurrentUser _currentUser;
        private readonly IHttpContextAccessor _httpContext;
        private readonly Configurations _config;
        public EmployeesController(AIMSContext context, CurrentUser currentUser, IHttpContextAccessor httpContext, Configurations config)
        {
            _context = context;
            _currentUser = currentUser;
            _httpContext = httpContext;
            _config = config;
        }
        [HttpPost]
        public IActionResult GetEmployees()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            int start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            int length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
            var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var sortColumn = Request.Form[$"columns[{sortColumnIndex}][name]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            var query = _context.Employees
                .Include(x => x.Sex)
                .Include(x => x.Status)
                .Include(x => x.ActionByNavigation)
                .Where(x => !x.IsDeleted)
                .Select(x => new
                {
                    x.Id,
                    x.RecordNumber,
                    x.FirstName,
                    x.MiddleName,
                    x.LastName,
                    ActionByNavigation = x.ActionByNavigation != null ? x.ActionByNavigation.FullName : "",
                    Sex = x.Sex != null ? x.Sex.Name : "",
                    Status = x.Status != null ? x.Status.Name : "",
                    IsActive = x.IsActive ? "Active" : "Inactive"
                });

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(searchValue) ||
                    x.MiddleName.Contains(searchValue) ||
                    x.LastName.Contains(searchValue) ||
                    x.RecordNumber.Contains(searchValue));
            }

            int recordsTotal = query.Count();

            if (!string.IsNullOrEmpty(sortColumn))
            {
                query = query.OrderBy($"{sortColumn} {sortDirection}");
            }

            var data = query
                .Skip(start)
                .Take(length)
                .ToList();

            return Ok(new
            {
                draw,
                recordsFiltered = recordsTotal,
                recordsTotal,
                data
            });
        }

        public IActionResult Index()
        {
            return View();
        }
       

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Employees == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var employee = await _context.Employees
                .Include(e => e.ActionByNavigation)
                .Include(e => e.Sex)
                .Include(e => e.Status)
                .Include(e => e.Title)
                .Include(e => e.EmployeeImages)
                .Include(e => e.EmployeeMaritalInformations)
                .Include(e => e.EmployeeAddresses).ThenInclude(a => a.AddressType)
                .Include(e => e.EmployeeEducationalBackgrounds).ThenInclude(e => e.EducationalLevel)
                .Include(e => e.EmployeeEducationalBackgrounds).ThenInclude(e => e.FiledOfStudy)
                .Include(e => e.EmployeeEducationalBackgrounds).ThenInclude(e => e.AcademicInstitution)
                .Include(e => e.EmployeeEmergencyContacts).ThenInclude(c => c.Relationship)
                .Include(e => e.EmployeeEmergencyContacts).ThenInclude(c => c.Sex)
                .Include(e => e.EmployeeEmergencyContacts).ThenInclude(c => c.EmergencyContactAddresses).ThenInclude(a => a.AddressType)
                .Include(e => e.EmployeeAwards).ThenInclude(a => a.AwardLevel)
                .Include(x=>x.EmployeeDependants).ThenInclude(c => c.Relationship)
                .Include(x=>x.EmployeeJobPositionSalaries).ThenInclude(c => c.Position)
                .Include(x=>x.EmployeeJobPositionSalaries).ThenInclude(c => c.JobPositionSalar)
                .Include(x=>x.EmployeeJobPositionSalaries).ThenInclude(c => c.EmployementType)
                .Include(x=>x.EmployeeDependants).ThenInclude(c => c.Sex)
                .Include(x => x.EmployeeTrainings).ThenInclude(t => t.Training)
                .Include(x => x.EmployeeLanguageSkills).ThenInclude(t => t.Language)

                
                .Include(x => x.EmployeeSkills).ThenInclude(t => t.Skill)
             .FirstOrDefaultAsync(m => m.Id == id); 
            if (employee == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";return RedirectToAction("Index");
            }
            ViewBag.AddressTypes = await _context.AddressTypes.Where(x => !x.IsDeleted).ToListAsync();
            ViewBag.EducationalLevels = await _context.EducationalLevels.ToListAsync();
            ViewBag.FieldsOfStudy = await _context.FieldOfStudies.ToListAsync();
            ViewBag.Institutions = await _context.AcademicInstitutions.ToListAsync();
            ViewBag.Sexes = await _context.Sexes.ToListAsync();
            ViewBag.Relationships = await _context.Relationships.ToListAsync();
            ViewBag.AwardLevels = await _context.AwardLevels.ToListAsync();
            //ViewBag.Positions = await _context.Positions.ToListAsync();
            ViewBag.JobSalaries = await _context.JobPositionSalaries.ToListAsync();
            
            ViewBag.JobSalaries = await _context.JobPositionSalaries.ToListAsync();
           // ViewBag.EmploymentTypes = await _context.EmployementTypes.ToListAsync();
            ViewBag.Skills = await _context.Skills.ToListAsync();
            ViewBag.Trainings = await _context.Trainings.ToListAsync();
            ViewBag.Languages = await _context.Languages.ToListAsync();
            ViewBag.Positions = new SelectList(_context.Positions.Where(x => !x.IsDeleted), "Id", "Name");
            ViewBag.EmploymentTypes = new SelectList(_context.EmployementTypes.Where(x => !x.IsDeleted), "Id", "Name");
           
            ViewBag.JobPositionSalaries = _context.JobPositionSalaries
                .Include(x => x.JobPosition).ThenInclude(x => x.JobTitle)
                .Where(x => !x.IsDeleted)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.JobPosition.JobTitle.Name} - {x.Salary:N0} ({x.SalaryScale.Name})"
                }).ToList();
            return View(employee);
        }

       
        public IActionResult Create()
        {
           // ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName");
            ViewData["SexId"] = new SelectList(_context.Sexes  .Where(x=>x.IsDeleted==false), "Id", "Name");
            //ViewData["StatusId"] = new SelectList(_context.EmployeeStatuses  .Where(x=>x.IsDeleted==false), "Id", "Name");
            ViewData["TitleId"] = new SelectList(_context.Titles  .Where(x=>x.IsDeleted==false), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
          [Bind("Id,RecordNumber,TitleId,FirstName,MiddleName,LastName,SexId,DateOfBirth,CreatedDate,IsActive")]
        Employee employee)
        {
           
            bool recordExists = _context.Employees.Any(x =>
                !x.IsDeleted &&
                x.RecordNumber == employee.RecordNumber);

            if (recordExists)
            {
                ModelState.AddModelError("RecordNumber", "An employee with this Record Number already exists.");
            }

            bool personExists = _context.Employees.Any(x =>
                !x.IsDeleted &&
                x.FirstName == employee.FirstName &&
                x.MiddleName == employee.MiddleName &&
                x.LastName == employee.LastName &&
                x.DateOfBirth == employee.DateOfBirth);

            if (personExists)
            {
                ModelState.AddModelError(string.Empty, "This employee already exists in the system.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Duplicate employee detected.";

                //ViewData["ActionBy"] = new SelectList(_context.Employees.Where(x => !x.IsDeleted), "Id", "FirstName", employee.ActionBy);
                ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => !x.IsDeleted), "Id", "Name", employee.SexId);
               // ViewData["StatusId"] = new SelectList(_context.EmployeeStatuses.Where(x => !x.IsDeleted), "Id", "Name", employee.StatusId);
                ViewData["TitleId"] = new SelectList(_context.Titles.Where(x => !x.IsDeleted), "Id", "Name", employee.TitleId);

                return View(employee);
            }
            employee.IsActive = true;
            employee.CreatedDate = DateTime.Now;
            employee.ActionBy = _currentUser.GetActionBy();
            employee.StatusId = 1;

            _context.Add(employee);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee saved successfully.";
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Employees == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            employee.ActionBy = _currentUser.GetActionBy();
            employee.StatusId = 1;
            //ViewData["ActionBy"] = new SelectList(_context.Employees  .Where(x=>x.IsDeleted==false), "Id", "FirstName", employee.ActionBy);
            ViewData["SexId"] = new SelectList(_context.Sexes  .Where(x=>x.IsDeleted==false), "Id", "Name", employee.SexId);
            //ViewData["StatusId"] = new SelectList(_context.EmployeeStatuses  .Where(x=>x.IsDeleted==false), "Id", "Name", employee.StatusId);
            ViewData["TitleId"] = new SelectList(_context.Titles  .Where(x=>x.IsDeleted==false), "Id", "Name", employee.TitleId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
     int id,
     [Bind("Id,RecordNumber,TitleId,FirstName,MiddleName,LastName,SexId,DateOfBirth,CreatedDate,IsActive")]
    Employee employee)
        {
            if (id != employee.Id)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction(nameof(Index));
            }

            bool recordExists = _context.Employees.Any(x =>
                !x.IsDeleted &&
                x.RecordNumber == employee.RecordNumber &&
                x.Id != employee.Id);

            if (recordExists)
            {
                ModelState.AddModelError(nameof(employee.RecordNumber),
                    "An employee with this Record Number already exists.");
            }

            bool personExists = _context.Employees.Any(x =>
                !x.IsDeleted &&
                x.FirstName == employee.FirstName &&
                x.MiddleName == employee.MiddleName &&
                x.LastName == employee.LastName &&
                x.DateOfBirth == employee.DateOfBirth &&
                x.Id != employee.Id);

            if (personExists)
            {
                ModelState.AddModelError(nameof(employee.FirstName),
                    "This employee already exists in the system.");
            }

            if (!ModelState.IsValid)
            {
                //ViewData["ActionBy"] = new SelectList(_context.Employees.Where(x => !x.IsDeleted), "Id", "FirstName", employee.ActionBy);
                ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => !x.IsDeleted), "Id", "Name", employee.SexId);
               // ViewData["StatusId"] = new SelectList(_context.EmployeeStatuses.Where(x => !x.IsDeleted), "Id", "Name", employee.StatusId);
                ViewData["TitleId"] = new SelectList(_context.Titles.Where(x => !x.IsDeleted), "Id", "Name", employee.TitleId);
                return View(employee);
            }

            try
            {
                employee.IsActive = true;
                employee.CreatedDate = DateTime.Now;
                employee.ActionBy = _currentUser.GetActionBy();
                employee.StatusId = 1;
                _context.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.Id))
                {
                    TempData["Error"] = "The information you're looking for was not found!";
                    return RedirectToAction(nameof(Index));
                }
                throw;
            }

            TempData["Success"] = "Employee updated successfully.";
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Employees == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            var employee = await _context.Employees
                .Include(e => e.ActionByNavigation)
                .Include(e => e.Sex)
                .Include(e => e.Status)
                .Include(e => e.Title)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                TempData["Error"] = "The information you're looking for was not found!";
                return RedirectToAction("Index");
            }

            return View(employee);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Employees == null)
            {
                return Problem("Entity set 'AIMSContext.Employees'  is null.");
            }
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                 employee.IsDeleted = true;
                _context.Update(employee);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
          return _context.Employees.Any(e => e.Id == id);
        }
        [HttpPost]
        public async Task<IActionResult> UploadEmployeeImage(int employeeId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return RedirectToAction("Details", new { id = employeeId });

            var employee = await _context.Employees
                .Include(e => e.EmployeeImages)
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if (employee == null) return NotFound();

            var oldImage = employee.EmployeeImages.FirstOrDefault(x => x.IsProfileImage && !x.IsDeleted);
            if (oldImage != null)
            {
                oldImage.IsDeleted = true;
                oldImage.IsActive = false;

                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldImage.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

           
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/employees");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploads, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            var employeeImage = new EmployeeImage
            {
                EmployeeId = employeeId,
                ImageUrl = "/uploads/employees/" + fileName,
                IsProfileImage = true,
                IsActive = true,
                IsDeleted = false
            };

            _context.EmployeeImages.Add(employeeImage);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = employeeId });
        }
        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeImage(int imageId)
        {
            var image = await _context.EmployeeImages.FindAsync(imageId);
            if (image != null)
            {
                int empId = image.EmployeeId;

                image.IsDeleted = true;
                image.IsActive = false;
                image.IsProfileImage = false;

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                await _context.SaveChangesAsync();

                return RedirectToAction("Details", new { id = empId });
            }

            return RedirectToAction("Index"); 
        }
        [HttpPost]
        public async Task<IActionResult> SaveEmployeeAddress(EmployeeAddress address)
        {
            if (address.Id == 0) 
            {
                address.IsDeleted = false;
                _context.EmployeeAddresses.Add(address);
            }
            else 
            {
                var existing = await _context.EmployeeAddresses.FindAsync(address.Id);
                if (existing == null) return NotFound();

                existing.AddressTypeId = address.AddressTypeId;
                existing.Value = address.Value;
                existing.IsActive = address.IsActive;
                _context.EmployeeAddresses.Update(existing);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = address.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeAddress(int id)
        {
            var address = await _context.EmployeeAddresses.FindAsync(id);
            if (address == null) return Json(new { success = false, message = "Not found" });

            address.IsDeleted = true;
            address.IsActive = false;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveEducation(EmployeeEducationalBackground edu)
        {
            if (edu.Id == 0)
            {
                edu.IsDeleted = false;
                _context.EmployeeEducationalBackgrounds.Add(edu);
            }
            else
            {
                var existing = await _context.EmployeeEducationalBackgrounds.FindAsync(edu.Id);
                if (existing == null) return NotFound();

                existing.EducationalLevelId = edu.EducationalLevelId;
                existing.FiledOfStudyId = edu.FiledOfStudyId;
                existing.AcademicInstitutionId = edu.AcademicInstitutionId;
                existing.GraduationYear = edu.GraduationYear;
                existing.MarkScored = edu.MarkScored;
                existing.IsActive = edu.IsActive;
                _context.Update(existing);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = edu.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEducation(int id)
        {
            var edu = await _context.EmployeeEducationalBackgrounds.FindAsync(id);
            if (edu == null) return Json(new { success = false });

            edu.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveEmergencyContact(EmployeeEmergencyContact contact)
        {
            if (contact.Id == 0)
            {
                contact.IsDeleted = false;
                contact.IsActive = true;
                _context.EmployeeEmergencyContacts.Add(contact);
            }
            else
            {
                var existing = await _context.EmployeeEmergencyContacts.FindAsync(contact.Id);
                existing.FirstName = contact.FirstName;
                existing.MiddleName = contact.MiddleName;
                existing.LastName = contact.LastName;
                existing.SexId = contact.SexId;
                existing.RelationshipId = contact.RelationshipId;
                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = contact.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> SaveEmergencyAddress(EmergencyContactAddress addr)
        {
            addr.IsActive = true;
            _context.EmergencyContactAddresses.Add(addr);
            await _context.SaveChangesAsync();

            var contact = await _context.EmployeeEmergencyContacts.FindAsync(addr.EmergencyContactId);
            return RedirectToAction("Details", new { id = contact.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmergency(int id)
        {
            var item = await _context.EmployeeEmergencyContacts.FindAsync(id);
            item.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteContactAddress(int id)
        {
            var item = await _context.EmergencyContactAddresses.FindAsync(id);
            item.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveAward(EmployeeAward award)
        {
            if (award.Id == 0)
            {
                award.IsDeleted = false;
                _context.EmployeeAwards.Add(award);
            }
            else
            {
                var existing = await _context.EmployeeAwards.FindAsync(award.Id);
                if (existing == null) return NotFound();

                existing.AwardTitle = award.AwardTitle;
                existing.AwardFrom = award.AwardFrom;
                existing.AwardedDate = award.AwardedDate;
                existing.AwardLevelId = award.AwardLevelId;
                existing.Memo = award.Memo;
                existing.IsActive = award.IsActive;
                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = award.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAward(int id)
        {
            var award = await _context.EmployeeAwards.FindAsync(id);
            if (award == null) return Json(new { success = false });

            award.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveDependant(EmployeeDependant dep)
        {
            if (dep.Id == 0)
            {
                dep.IsDeleted = false;
                _context.EmployeeDependants.Add(dep);
            }
            else
            {
                var existing = await _context.EmployeeDependants.FindAsync(dep.Id);
                existing.FirstName = dep.FirstName;
                existing.FatherName = dep.FatherName;
                existing.LastName = dep.LastName;
                existing.SexId = dep.SexId;
                existing.DateOfBirth = dep.DateOfBirth;
                existing.RelationshipId = dep.RelationshipId;
                existing.IsActive = dep.IsActive;
                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = dep.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDependant(int id)
        {
            var dep = await _context.EmployeeDependants.FindAsync(id);
            if (dep == null) return Json(new { success = false });
            dep.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveJobPosition(EmployeeJobPositionSalary job)
        {
            if (job.IsActive)
            {
                var otherJobs = await _context.EmployeeJobPositionSalaries
                    .Where(j => j.EmployeeId == job.EmployeeId && j.Id != job.Id)
                    .ToListAsync();
                foreach (var oj in otherJobs) { oj.IsActive = false; }
            }

            if (job.Id == 0)
            {
                job.IsDeleted = false;
                _context.EmployeeJobPositionSalaries.Add(job);
            }
            else
            {
                var existing = await _context.EmployeeJobPositionSalaries.FindAsync(job.Id);
                existing.JobPositionSalarId = job.JobPositionSalarId;
                existing.PositionId = job.PositionId;
                existing.EmployementTypeId = job.EmployementTypeId;
                existing.EmployedDate = job.EmployedDate;
                existing.EndDate = job.EndDate;
                existing.PositionNumber = job.PositionNumber;
                existing.IsActive = job.IsActive;
                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = job.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var item = await _context.EmployeeJobPositionSalaries.FindAsync(id);
            if (item == null) return Json(new { success = false });
            item.IsActive = false;
            item.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveSkill(EmployeeSkill skill)
        {
            if (skill.Id == 0)
            {
                skill.IsDeleted = false;
                _context.EmployeeSkills.Add(skill);
            }
            else
            {
                var existing = await _context.EmployeeSkills.FindAsync(skill.Id);
                existing.SkillId = skill.SkillId;
                existing.YearsOfExperiences = skill.YearsOfExperiences;
                existing.Memo = skill.Memo;
                existing.IsActive = skill.IsActive;
                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = skill.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var item = await _context.EmployeeSkills.FindAsync(id);
            if (item == null) return Json(new { success = false });
            item.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveTraining(EmployeeTraining training)
        {
            if (training.Id == 0)
            {
                training.IsDeleted = false;
                _context.EmployeeTrainings.Add(training);
            }
            else
            {
                var existing = await _context.EmployeeTrainings.FindAsync(training.Id);
                existing.TrainingId = training.TrainingId;
                existing.FromDate = training.FromDate;
                existing.ToDate = training.ToDate;
                existing.NumberOfDays = training.NumberOfDays;
                existing.IsCertified = training.IsCertified;
                existing.IsActive = training.IsActive;
                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = training.EmployeeId });
        }
        [HttpPost]
        public async Task<IActionResult> DeleteTraining(int id)
        {
            var training = await _context.EmployeeTrainings.FindAsync(id);

            if (training == null)
            {
                return Json(new { success = false, message = "Record not found." });
            }

            training.IsDeleted = true;

            _context.Update(training);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
       
        
        [HttpPost]
        public async Task<IActionResult> SaveLanguage(EmployeeLanguageSkill lang)
        {
            if (lang.Id == 0)
            {
                lang.IsDeleted = false;
                lang.IsActive = true;
                _context.Add(lang);
            }
            else
            {
                _context.Update(lang);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = lang.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLanguage(int id)
        {
            var ln = await _context.EmployeeLanguageSkills.FindAsync(id);
            if (ln != null)
            {
                ln.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> SaveMaritalInfo(EmployeeMaritalInformation info)
        {
            if (info.Id == 0)
            {
                info.IsDeleted = false;
                _context.Add(info);
            }
            else
            {
                var existing = await _context.EmployeeMaritalInformations.FindAsync(info.Id);
                if (existing != null)
                {
                    existing.FirstName = info.FirstName;
                    existing.MiddleName = info.MiddleName;
                    existing.LastName = info.LastName;
                    existing.DateFrom = info.DateFrom;
                    existing.DateTo = info.DateTo;
                    existing.IsActive = info.IsActive;
                    _context.Update(existing);
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = info.EmployeeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMaritalInfo(int id)
        {
            var info = await _context.EmployeeMaritalInformations.FindAsync(id);
            if (info != null)
            {
                info.IsDeleted = true; 
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> SaveEmployeePosition(EmployeeJobPositionSalary model)
        {
            if (model.Id == 0)
            {
                model.IsActive = true;
                _context.Add(model);
            }
            else
            {
                var existing = await _context.EmployeeJobPositionSalaries.FindAsync(model.Id);
                if (existing == null) return Json(new { success = false });

               
                existing.PositionId = model.PositionId;
                existing.JobPositionSalarId = model.JobPositionSalarId;
                existing.EmployementTypeId = model.EmployementTypeId;
                existing.EmployedDate = model.EmployedDate;
                existing.EndDate = model.EndDate;
                existing.PositionNumber = model.PositionNumber;
                existing.IsActive = model.IsActive;

                _context.Update(existing);
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

       
        [HttpPost]
        public async Task<IActionResult> DeleteEmployeePosition(int id)
        {
            var record = await _context.EmployeeJobPositionSalaries.FindAsync(id);
            if (record == null) return Json(new { success = false });

            record.IsDeleted = true; 
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

    }
}
