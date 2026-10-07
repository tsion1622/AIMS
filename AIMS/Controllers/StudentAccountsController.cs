using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AIMS.Models;
using AIMS.Utilities;

namespace AIMS.Controllers
{
    public class StudentAccountsController(AIMSContext context, HttpContextAccessor httpContext, CurrentUser currentUser, Configurations config) : Controller
    {
        private readonly AIMSContext _context = context;
        private readonly HttpContextAccessor _httpContext = httpContext;
        private readonly CurrentUser _currentUser = currentUser;
        private readonly Configurations _config = config;

        // ==========================================
        // Index — List Students with Account Status
        // ==========================================
        public IActionResult Index()
        {
            int batchId = _httpContext.HttpContext.Session.GetInt32("BatchId") ?? 0;

            var query = _context.StudentBatches
                .Include(sb => sb.Student)
                .Where(sb => sb.BatchId == batchId && !sb.IsDeleted && !sb.Student.IsDeleted);

            ViewBag.TotalCount = query.Count();
            ViewBag.Sexes = new SelectList(_context.Sexes.Where(x => !x.IsDeleted), "Id", "Name");
            ViewBag.Statuses = new SelectList(_context.StudentStatuses.Where(x => !x.IsDeleted), "Id", "Name");

            _config.changeMenuType((int)menuTypes.General);
            return View();
        }

        // ==========================================
        // GetStudents — Datatables AJAX query
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> GetStudents(int? sexId, int? statusId)
        {
            int batchId = _httpContext.HttpContext.Session.GetInt32("BatchId") ?? 0;
            int sectionId = _httpContext.HttpContext.Session.GetInt32("SectionId") ?? 0;

            string draw = Request.Form["draw"].FirstOrDefault();
            int start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            int length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            string searchValue = Request.Form["search[value]"].FirstOrDefault();

            if (batchId == 0)
            {
                return Ok(new { draw, recordsFiltered = 0, recordsTotal = 0, data = new List<object>() });
            }

            var query = _context.StudentBatches
                .Include(sb => sb.Student).ThenInclude(s => s.Sex)
                .Include(sb => sb.StudentStatuse)
                .Where(sb => sb.BatchId == batchId && !sb.IsDeleted && !sb.Student.IsDeleted);

            if (sectionId > 0) query = query.Where(sb => sb.SectionId == sectionId);
            else if (sectionId == -1) query = query.Where(sb => sb.SectionId == null);

            // Filtering
            if (sexId.HasValue && sexId > 0) query = query.Where(sb => sb.Student.SexId == sexId.Value);
            if (statusId.HasValue && statusId > 0) query = query.Where(sb => sb.StudentStatuseId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                query = query.Where(x =>
                    x.Student.FirstName.Contains(searchValue) ||
                    x.Student.MiddleName.Contains(searchValue) ||
                    x.Student.LastName.Contains(searchValue) ||
                    x.Student.IdNumber.Contains(searchValue));
            }

            int recordsFiltered = await query.CountAsync();

            var studentBatches = await query
                .OrderBy(x => x.Student.FirstName)
                .Skip(start)
                .Take(length)
                .ToListAsync();

            var studentIds = studentBatches.Select(sb => sb.StudentId).ToList();

            // Query existing non-deleted student accounts in bulk for the current page
            var accountsMap = await _context.StudentAccounts
                .Where(sa => studentIds.Contains(sa.StudentId) && !sa.IsDeleted)
                .ToDictionaryAsync(sa => sa.StudentId, sa => sa);

            var data = studentBatches.Select(sb => {
                var hasAccount = accountsMap.TryGetValue(sb.StudentId, out var account);
                return new
                {
                    Id = sb.Student.Id,
                    IdNumber = sb.Student.IdNumber,
                    FullName = sb.Student.FirstName + " " + sb.Student.MiddleName + " " + sb.Student.LastName,
                    Sex = sb.Student.Sex != null ? sb.Student.Sex.Name : "N/A",
                    DateOfBirth = sb.Student.DateOfBirth,
                    Status = sb.StudentStatuse != null ? sb.StudentStatuse.Name : "N/A",
                    HasAccount = hasAccount,
                    IsActiveAccount = hasAccount && account.IsActive,
                    UserName = hasAccount ? account.UserName : "",
                    Email = hasAccount ? account.Email : "",
                    MobileNumber = hasAccount ? account.MobileNumber : ""
                };
            }).ToList();

            return Ok(new
            {
                draw,
                recordsFiltered = recordsFiltered,
                recordsTotal = recordsFiltered,
                data = data
            });
        }

        // ==========================================
        // CreateAccount — Generate Student Credentials
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateAccount(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
            {
                return Json(new { success = false, message = "Student not found." });
            }

            var existing = await _context.StudentAccounts
                .FirstOrDefaultAsync(sa => sa.StudentId == studentId && !sa.IsDeleted);

            if (existing != null)
            {
                return Json(new { success = false, message = "Account already exists for this student." });
            }

            // Fetch email and mobile from student addresses (fallback to empty/defaults if not found)
            var emailAddress = await _context.StudentAddresses
                .Include(sa => sa.AddressType)
                .FirstOrDefaultAsync(sa => sa.StudentId == studentId && sa.AddressType.Name.Contains("Email") && !sa.IsDeleted && sa.IsActive);

            var mobileAddress = await _context.StudentAddresses
                .Include(sa => sa.AddressType)
                .FirstOrDefaultAsync(sa => sa.StudentId == studentId && (sa.AddressType.Name.Contains("Mobile") || sa.AddressType.Name.Contains("Phone")) && !sa.IsDeleted && sa.IsActive);

            string email = emailAddress?.Value;
            string mobile = mobileAddress?.Value ?? "0900000000"; // Required field fallback

            // Auto-generate unique username
            string username = !string.IsNullOrEmpty(student.IdNumber) ? student.IdNumber : $"{student.FirstName.ToLower()}{student.Id}";
            while (await _context.StudentAccounts.AnyAsync(sa => sa.UserName == username && !sa.IsDeleted))
            {
                username += "_" + new Random().Next(10, 99);
            }

            // Generate 6-digit random numeric password
            string plainPassword = new Random().Next(100000, 999999).ToString();

            // Create account (unencrypted password first to get valid save, then encrypt with Id)
            var account = new StudentAccount
            {
                Id = student.Id, // Set primary key explicitly as it is not auto-increment in DB
                StudentId = student.Id,
                UserName = username,
                Email = email,
                MobileNumber = mobile,
                Password = "temp", // temporary
                CreatedDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                FailureCount = 0
            };

            try
            {
                _context.StudentAccounts.Add(account);
                await _context.SaveChangesAsync();

                // One-way encrypt the password with account Id (matching project style)
                account.Password = hu_utils.Password._one_way_encrypt(plainPassword, account.Id);
                _context.Update(account);
                await _context.SaveChangesAsync();

                // Create message record in StudentMessages table
                var message = new StudentMessage
                {
                    StudentId = student.Id,
                    Subject = "Student Account Created",
                    Message = $"Your login account has been created. Username: {username}, Password: {plainPassword}",
                    CreatedDate = DateTime.Now,
                    ActionBy = _currentUser.GetActionBy(),
                    IsActive = true,
                    IsDeleted = false
                };

                _context.StudentMessages.Add(message);
                await _context.SaveChangesAsync();

                return Json(new { success = true, username = username, password = plainPassword, message = "Account created successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // ==========================================
        // ToggleBlock — Block/Activate account
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> ToggleBlock(int studentId)
        {
            var account = await _context.StudentAccounts
                .FirstOrDefaultAsync(sa => sa.StudentId == studentId && !sa.IsDeleted);

            if (account == null)
            {
                return Json(new { success = false, message = "Account not found." });
            }

            try
            {
                account.IsActive = !account.IsActive;
                _context.Update(account);
                await _context.SaveChangesAsync();

                string statusText = account.IsActive ? "activated" : "blocked";
                return Json(new { success = true, isActive = account.IsActive, message = $"Account successfully {statusText}." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // ==========================================
        // ResendPassword — Reset to a new generated credentials
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> ResendPassword(int studentId)
        {
            var account = await _context.StudentAccounts
                .FirstOrDefaultAsync(sa => sa.StudentId == studentId && !sa.IsDeleted);

            if (account == null)
            {
                return Json(new { success = false, message = "Account not found." });
            }

            // Generate new 6-digit random password
            string plainPassword = new Random().Next(100000, 999999).ToString();

            try
            {
                // Encrypt and update
                account.Password = hu_utils.Password._one_way_encrypt(plainPassword, account.Id);
                _context.Update(account);
                await _context.SaveChangesAsync();

                // Save new notification message
                var message = new StudentMessage
                {
                    StudentId = studentId,
                    Subject = "Student Password Reset",
                    Message = $"Your password has been reset. Username: {account.UserName}, Password: {plainPassword}",
                    CreatedDate = DateTime.Now,
                    ActionBy = _currentUser.GetActionBy(),
                    IsActive = true,
                    IsDeleted = false
                };

                _context.StudentMessages.Add(message);
                await _context.SaveChangesAsync();

                return Json(new { success = true, password = plainPassword, message = "New password reset message sent." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // ==========================================
        // ViewSentPassword — Find password in messages log
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> ViewSentPassword(int studentId)
        {
            var msg = await _context.StudentMessages
                .Where(x => x.StudentId == studentId && !x.IsDeleted && 
                           (x.Subject.Contains("Account") || x.Subject.Contains("Password") || x.Subject.Contains("Created")))
                .OrderByDescending(x => x.CreatedDate)
                .FirstOrDefaultAsync();

            if (msg == null)
            {
                return Json(new { success = false, message = "No sent account password records found in student messages." });
            }

            return Json(new
            {
                success = true,
                subject = msg.Subject,
                messageBody = msg.Message,
                createdDate = msg.CreatedDate.ToString("dd MMM yyyy, hh:mm tt")
            });
        }
    }
}
