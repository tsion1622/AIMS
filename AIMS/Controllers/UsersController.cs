using ClosedXML.Excel;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AIMS.Models;
using AIMS.Utilities;
using System.Data;
using System.Linq.Dynamic.Core;
//using System.Data.Entity;

namespace AIMS.Controllers
{
    public class UsersController :Controller
    {
        private readonly AIMSContext _context;
        private readonly UserManagement _um;
        private readonly CurrentUser _currentUser;
        private readonly IHttpContextAccessor _httpContext;
        private readonly Configurations _config;
        private readonly DataLevelAuthorization _dal;

        private readonly MailService _mailService;
        public UsersController(AIMSContext context, UserManagement um, CurrentUser currentUser, IHttpContextAccessor httpContext, Configurations config, DataLevelAuthorization dal,MailService mailService)

        {
            _context = context;
            _um = um;
            _currentUser = currentUser;
            _httpContext = httpContext;
            _config = config;
            _dal = dal;

            _mailService = mailService;
        }
        
        #region ------------Basic User Managment------------
        
        public IActionResult Index()
        {
            _config.changeMenuType((int)menuTypes.General);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetUsers()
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
                var returnData = (from manudata in _context.Users
                                  .Where(x => x.IsDeleted == false)
                                  .Include(x=>x.Employee)
                                  .Select(x => new
                                  {
                                      x.Id,
                                      x.UserName,
                                      x.Email,
                                      x.MobileNumber,
                                      EmployeeName =$"{x.Employee.FirstName} {x.Employee.MiddleName}" ,
                                      x.LastLogon,
                                      x.IsActive
                                  })
                                  select manudata);
                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
                {
                    returnData = returnData.OrderBy(sortColumn + " " + sortColumnDirection);
                }
                if (!string.IsNullOrEmpty(searchValue))
                {
                    returnData = returnData.Where(m =>
                       m.UserName.Contains(searchValue)
                    || m.MobileNumber.Contains(searchValue)

                    || m.Email.Contains(searchValue)
                    );
                }
                recordsTotal = returnData.Count();
                var data = await returnData.Skip(skip).Take(pageSize).ToListAsync();
                var jsonData = new { draw, recordsFiltered = recordsTotal, recordsTotal, data };
                return Ok(jsonData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ActionResult Details(int? id)
        {
            id ??= _httpContext.HttpContext.Session.GetInt32("SelectdUserId");
            if (id == null)
                return RedirectToAction("Index", "Users");

            User user = _context.Users
                .Include(x=>x.Employee)
                .ThenInclude(x => x.Sex)
                .Include(x => x.UserRoles).ThenInclude(x => x.Role)
                .FirstOrDefault(x => x.Id == id);
            ViewBag.RoleId = _context.Roles.ToList().Select(x => new SelectListItem()
            {
                Value = x.Id.ToString(),
                Text = x.Name
            });
            if (user == null)
            {
                return RedirectToAction("Index", "Users");
            }
            string photoUrl = user.Photo != null ? user.Photo : user.Employee.SexId == (int)Gander.Male ? "~/Content/img/user/Male_No_Image.jpg" : "~/Content/img/user/Female_No_Image.jpg";
           _config.changeMenuType((int)menuTypes.Employee, id.ToString(), user.Employee.FirstName, photoUrl, user.Employee.Sex.Name + ", " + user.IsActive);
            _httpContext.HttpContext.Session.SetInt32("SelectdUserId", id.Value);
            return View(user);
        }

        public ActionResult Create()
        {
            ViewBag.EmployeeId = new SelectList(
      _context.Employees.Where(x => !x.IsDeleted),
      "Id",
      "FullName"
  );

            ViewBag.DefaultLanguageId = new SelectList(
                _context.Languages.Where(x => !x.IsDeleted),
                "Id",
                "Name"
            );
            ViewData["TitleId"] = new SelectList(_context.Titles.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => x.IsDeleted == false), "Id", "Name");
            return View();
        }
        [HttpPost]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                user.CreatedDate = DateTime.Now;
                user.IsActive = true;
                user.IsDeleted = false;
                user.FailureCount = 0;
                user.Use2Fa = false;
                user.LastLogon = null;
                user.BlockEndDate = null;
                user.DefaultLanguageId = null;

               
                _context.Users.Add(user);
                _context.SaveChanges();

                
                user.Password = hu_utils.Password._one_way_encrypt(user.Password, user.Id);
                _context.Update(user);
                _context.SaveChanges();

                TempData["Success"] = "OSC";
                return RedirectToAction("Index");
            }

            return View(user);
        }


        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            User user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            ViewData["TitleId"] = new SelectList(_context.Titles.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => x.IsDeleted == false), "Id", "Name");
            return View(user);
        }

        [HttpPost]
        public ActionResult Edit([Bind("Id,TitleId,FirstName,MiddleName,LastName,FullName,SexId,MobileNumber,Email,UserName,Password,CreatedDate,LastLogon,FailureCount,BlockEndDate,DefaultLanguageId,IsActive,IsDeleted")] User user)
        {
            if (ModelState.IsValid)
            {
                user.FailureCount = null;
                user.BlockEndDate = null;
                _context.Update(user);
                _context.SaveChanges();
                TempData["Success"] = "User edited successfully!";
                return RedirectToAction("Index");
            }
            TempData["Error"] = "erroroccured";
            ViewData["TitleId"] = new SelectList(_context.Titles.Where(x => x.IsDeleted == false), "Id", "Name");
            ViewData["SexId"] = new SelectList(_context.Sexes.Where(x => x.IsDeleted == false), "Id", "Name");
            return View(user);
        }

        private void encryptPassword(int userId, string password)
        {
            if (!string.IsNullOrEmpty(password))
            {
                User user = _context.Users.Find(userId);
                user.Password = hu_utils.Password._one_way_encrypt(user.Password, user.Id);
                _context.Update(user);
                _context.SaveChanges();
            }
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            User user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            User user = _context.Users.Find(id);
            user.IsActive = false;
            user.IsDeleted = true;
            _context.Entry(user).State = EntityState.Modified;
            _context.SaveChanges();
            TempData["Success"] = "OSC";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
        public void export()
        {
            var user = new DataTable("FileData");
            user.Columns.Add("EmployeeId", typeof(string));
            user.Columns.Add("MobileNumber", typeof(string));
            user.Columns.Add("Email", typeof(string));
            user.Columns.Add("UserName", typeof(string));
            user.Columns.Add("Password", typeof(string));
            user.Columns.Add("CreatedDate", typeof(string));
            user.Columns.Add("LastLogon", typeof(string));
            user.Columns.Add("FailureCount", typeof(string));
            user.Columns.Add("BlockEndDate", typeof(string));
            user.Columns.Add("DefaultLanguageId", typeof(string));
            user.Columns.Add("IsActive", typeof(string));
            user.Columns.Add("IsDeleted", typeof(string));
            user.Columns.Add("Employee", typeof(string));
            user.Columns.Add("UserRoles", typeof(string));
            foreach (var items in _context.Users)
            {
                DataRow dr = user.NewRow();
                dr.SetField(1, items.MobileNumber);
                dr.SetField(2, items.Email);
                dr.SetField(3, items.UserName);
                dr.SetField(4, items.Password);
                dr.SetField(5, items.CreatedDate);
                dr.SetField(6, items.LastLogon);
                dr.SetField(7, items.FailureCount);
                dr.SetField(8, items.BlockEndDate);
                dr.SetField(10, items.IsActive);
                dr.SetField(11, items.IsDeleted);
                user.Rows.Add(dr);
            }
            XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Sheet1");
            var wc = ws.Cell(1, 1).InsertTable(user);
            wc.ShowAutoFilter = false;
            ws.Rows().Style.Alignment.SetWrapText();
            ws.Columns().AdjustToContents();
            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AppendTrailer("content-disposition", String.Format(@"attachment;filename={0}.xlsx", "user"));
        }

        #endregion

        [HttpPost]
        public ActionResult LogIn(LoginViewModel login, string Headedto, string FingerPrint, string Browser, string Platform, string TimeZone, string UserAgent)
        {   
            
            if (Headedto != null) TempData["Headedto"] = Headedto;
            var users = _context.Users
                .Include(x => x.Employee)
                    .ThenInclude(x => x.Sex)
                .Where(x => x.UserName == login.UserName);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                TempData["Error"] = "Invalid User name or password";
                return RedirectToAction("Login", "Home");
            }

            if (user.BlockEndDate > DateTime.Now)
            {
                TempData["Error"] = "Your account has been blocked until " + user.BlockEndDate + " due to multiple login failure.";
                return RedirectToAction("Login", "Home");
            }

            if (users.Count() > 1)
            {
                user.UserName =$"{user.UserName}{user.Employee.LastName.Substring(0, 1)}";
                _context.Update(user);
                _context.SaveChanges();
                BackgroundJob.Enqueue(() => _mailService.ConfirmUser(user.Id));
            }

            if (user.Password != hu_utils.Password._one_way_encrypt(login.Password, user.Id))
            {
                user.FailureCount++;
                int maxAllowedFailures = 5;
                if (user.FailureCount == maxAllowedFailures)
                {
                    user.BlockEndDate = DateTime.Now.AddMinutes(15);
                }
                else if (user.FailureCount == maxAllowedFailures - 1)
                {
                    BackgroundJob.Enqueue(() => _mailService.crackAttempt(user.Id));
                }

                _context.Update(user);
                _context.SaveChanges();
                TempData["Error"] = "Invalid User name or password";
                return RedirectToAction("Login", "Home");
            }

            if (!user.IsActive)
            {
                TempData[user.LastLogon == null ? "Info" : "Error"] =
                    user.LastLogon == null
                    ? "Your account is not activated yet. Please contact the system administrator."
                    : "Your account has been blocked. Please contact the system administrator.";

                return RedirectToAction("Login", "Home");
            }

            user.FailureCount = 0;
            user.LastLogon = DateTime.Now;
            _context.Update(user);
            _context.SaveChanges();
            HttpContext.Session.SetInt32("UserId", user.Id);

            // -------------User Basic info-------------
            _um.setUserInfo(user);

            // -------------UserLogons-------------
            _um.saveUserLogons(user, FingerPrint, Browser, Platform, TimeZone, UserAgent);

            // -------------User Image-------------
            _um.setUserImage(user);
            // -------------User Applications-------------

            _um.LoadApplications(user.Id);
           
            return RedirectToAction("Index", "Home");
        }

        public ActionResult SelectApplication(int id)
        {
            int userId =(int)_httpContext.HttpContext.Session.GetInt32("ActionBy");
            var app = _context.Applications.FirstOrDefault(x=>x.Id==id);
            var roles = _um.GetUserRoles(userId);
            _um.selectApplication(id, roles);
            if (!string.IsNullOrEmpty(app.Url))
            {
                return Redirect(app.Url);
            }
            return RedirectToAction("Index", "Home");
        }
        public ActionResult ResendPasswordToEmail(int? id, bool f = false)
        {
            if (id == null)
            {
                return BadRequest();
            }
            User user = _context.Users.Find(id);
            string prc = hu_utils.Password._get_password_reset_code(6);
            if (!user.UserPasswordResets.Any(x => x.Validated != true && x.ExpiryDate > DateTime.Now))
            {
                UserPasswordReset upr = new UserPasswordReset
                {
                    UserId = user.Id,
                    Validated = false,
                    VerificationCode = prc,
                    Token = hu_utils.Password._one_way_encrypt(prc, user.Id),
                    ExpiryDate = DateTime.Now.AddHours(48)
                };

                _context.UserPasswordResets.Add(upr);
                _context.SaveChanges();
                if (f)
                    BackgroundJob.Enqueue(() => _mailService.ForgotPassword(upr.Id));
                else
                    BackgroundJob.Enqueue(() => _mailService.ConfirmUser(upr.Id));

            }
            else
            {
                var upr = user.UserPasswordResets.FirstOrDefault(x => x.Validated != true && x.ExpiryDate > DateTime.Now);
                if (f)
                    BackgroundJob.Enqueue(() => _mailService.ForgotPassword(upr.Id));
                else
                    BackgroundJob.Enqueue(() => _mailService.ConfirmUser(upr.Id));
            }


            TempData["Success"] = "Reset code has been sent to the user email. " + user.Email;
            return RedirectToAction("Details", new { id = user.Id });
        }
        [HttpPost]
        public ActionResult ResetPassword(PasswordResetViewModel prvm)
        {
            if (!string.IsNullOrEmpty(prvm.VerificationCode))
            {
                var USrPR = _context.UserPasswordResets
                    .Include(x => x.User)
                    .FirstOrDefault(x=>x.Id==prvm.uprId);
                if (USrPR.Validated == false)
                {
                    if (USrPR.VerificationCode == prvm.VerificationCode)
                    {
                        USrPR.Validated = true;
                        _context.Update(USrPR);
                        var user = USrPR.User;
                        ChangePasswordViewModel cpvm = new ChangePasswordViewModel
                        {
                            OldPassword = user.Password,
                            Password = prvm.Password,
                            ConfirmPassword = prvm.ConfirmPassword
                        };
                        savechangedPassword(cpvm, user);

                        _context.SaveChanges();
                    }
                    else
                    {
                        TempData["Error"] = "Invalid reset code. Please check your email and try again.";
                        return RedirectToAction("ResetPassword", "Account", new { id = prvm.Token });
                    }
                }
            }
            TempData["Success"] = "Successfully changed your password. You can login now with your new password.";
            return RedirectToAction("Login", "Account");
        }
      
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["Error"] = "Please provide a valid email address.";
                return RedirectToAction("ForgotPassword", "Home");
            }

            var user = await _context.Users
                .Include(u => u.UserPasswordResets)
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive && !u.IsDeleted);

            if (user == null)
            {
                TempData["Error"] = "The information you provided does not exist.";
                return RedirectToAction("ForgotPassword", "Home");
            }

            var existingReset = user.UserPasswordResets
                .FirstOrDefault(r => !r.Validated && r.ExpiryDate > DateTime.Now);

            if (existingReset == null)
            {
                string code = hu_utils.Password._get_password_reset_code(6);
                existingReset = new UserPasswordReset
                {
                    UserId = user.Id,
                    Validated = false,
                    VerificationCode = code,
                    Token = hu_utils.Password._one_way_encrypt(code, user.Id),
                    ExpiryDate = DateTime.Now.AddHours(48)
                };

                await _context.UserPasswordResets.AddAsync(existingReset);
                await _context.SaveChangesAsync();
            }

            BackgroundJob.Enqueue(() => _mailService.ForgotPassword(existingReset.Id));

            TempData["Success"] = "Password reset link sent to email successfully.";
            return RedirectToAction("ForgotPassword", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel changePassword)
        {
            int userId = _currentUser.GetActionBy();
            var user = _context.Users.Find(userId);
            string oldPassword = hu_utils.Password._one_way_encrypt(changePassword.OldPassword, user.Id);
            if (user.Password == oldPassword)
            {
                savechangedPassword(changePassword, user);
                TempData["Success"] = "You have changed your password successfully!";
            }
            else
            {
                TempData["Error"] = "The old password is incorrect please try again!";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        private void savechangedPassword(ChangePasswordViewModel changePassword, User user)
        {
            UserPassword upwd = new UserPassword
            {
                UserId = user.Id,
                Password = hu_utils.Password._one_way_encrypt(changePassword.OldPassword, user.Id),
                ChangedDate = DateTime.Now
            };
            _context.UserPasswords.Add(upwd);

            user.Password = hu_utils.Password._one_way_encrypt(changePassword.Password, user.Id);
            _context.Update(user);
            _context.SaveChanges();
            BackgroundJob.Enqueue(() => _mailService.PasswordChanged(user.Id));
        }

        [HttpPost]
        public IActionResult Verify(string verification)
        {
            if (HttpContext.Session.GetString("VerificationId") is null)
            {
                TempData["Error"] = "Session expired or not set.";
                return RedirectToAction("Login", "Account");
            }

            int id = int.Parse(HttpContext.Session.GetString("VerificationId"));
            if (_context.UserLogons.Any(x => x.Id == id && x.VerificationCode == verification))
            {
                var ul = _context.UserLogons.Find(id);
                ul.IsVerified = true;
                _context.Entry(ul).State = EntityState.Modified;
                _context.SaveChanges();

                TempData["Success"] = "Your computer/browser has been successfully verified.";

                var cookieOptions = new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddMonths(6),
                    IsEssential = true,
                    HttpOnly = true,
                };

                var cookieValue = "User:" + ul.UserId.ToString();
                HttpContext.Response.Cookies.Append("FingerPrint", ul.FingerPrint, cookieOptions);
                HttpContext.Response.Cookies.Append("UserId", cookieValue, cookieOptions);

                return LoginSuccess(null, ul.UserId);
            }
            else
            {
                TempData["Error"] = "Invalid Verification code.";
                return RedirectToAction("NewLocation", "Account", new { Id = id });
            }
        }
        private ActionResult LoginSuccess(string Headedto, int userId)
        {
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Block(int Id)
        {
            var user = _context.Users.FirstOrDefault(x=>x.Id==Id);
            user.IsActive = false;
            _context.Update(user);
            _context.SaveChanges();
            TempData["Success"] = "User block successfully!";

            string refererUrl = Request.Headers["Referer"].ToString(); 
            if (!string.IsNullOrEmpty(refererUrl)) 
            { 
                return Redirect(refererUrl); 
            }
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Activate(int Id)
        {
            var user = _context.Users.Find(Id);
            user.IsActive = true;
            _context.Update(user);
            _context.SaveChanges();
            BackgroundJob.Enqueue(() => _mailService.ConfirmUser(user.Id));
            TempData["Success"] = "User activated successfully!";

            string refererUrl = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(refererUrl))
            {
                return Redirect(refererUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult saveRoles(int userId, params string[] selectedRoles)
        {
            var userrole = _context.UserRoles.Where(ur => ur.UserId == userId);
            _context.UserRoles.RemoveRange(userrole);
            _context.SaveChanges();
            if (selectedRoles != null)
            {
                foreach (string item in selectedRoles)
                {
                    var userroleNew = new UserRole();
                    userroleNew.RoleId = int.Parse(item);
                    userroleNew.UserId = userId;
                    userroleNew.IsActive = true;
                    _context.UserRoles.Add(userroleNew);
                }
                _context.SaveChanges();
            }
            TempData["Success"] = "User role added successfully!";
            string refererUrl = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(refererUrl))
            {
                return Redirect(refererUrl);
            }
            return RedirectToAction("Index", "Home");
        }


        public ActionResult Passwords(int? id)
        {
            id ??= _httpContext.HttpContext.Session.GetInt32("SelectdUserId");
            if (id == null)
                return RedirectToAction("Index", "Users");
            User user = _context.Users
                .Include(x => x.UserPasswords)
                  .Include(x => x.Employee)
                .ThenInclude(x => x.Sex)
                .FirstOrDefault(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        
        public ActionResult Emails(int? id)
        {
            id ??= _httpContext.HttpContext.Session.GetInt32("SelectdUserId");
            if (id == null)
                return RedirectToAction("Index", "Users");
            User user = _context.Users
                .Include(x=>x.UserEmails)
                .Include(x => x.Employee)
                .ThenInclude(x => x.Sex)
                .FirstOrDefault(x=>x.Id==id);
            if (user == null)
            {
                return RedirectToAction("Index", "Users");
            }
           
            return View(user);
        }
        public ActionResult AddEmail(int userId, string email)
        {
            if (!_context.Users.Any(x => x.Email == email) && !_context.UserEmails.Any(x => x.Email == email))
            {
                var user = _context.Users.Find(userId);
                string oldmail = user.Email;
                if (!_context.UserEmails.Any(x => x.UserId == userId && x.Email == oldmail))
                {
                    UserEmail userEmail = new UserEmail
                    {
                        Email = user.Email,
                        UserId = userId,
                        IsActive = false,
                        IsDeleted = false
                    };
                    _context.UserEmails.Add(userEmail);
                }
                user.Email = email;
                _context.Update(user);
                _context.SaveChanges();
                TempData["Success"] = "Email address changed successfully.";
                BackgroundJob.Enqueue(() => _mailService.sendEmailChanged(user.Id, oldmail));
            }
            else
            {
                TempData["Error"] = "Email address already used.";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        
        public ActionResult DefaultEmail(int emailId)
        {
            var userEmail = _context.UserEmails.FirstOrDefault(x=>x.Id==emailId);
            var user = _context.Users.FirstOrDefault(x=>x.Id==userEmail.UserId);
            string oldmail = user.Email;

            if (!_context.UserEmails.Any(x => x.UserId == userEmail.UserId && x.Email == oldmail))
            {
                UserEmail newuserEmail = new UserEmail
                {
                    Email = oldmail,
                    UserId = user.Id,
                    IsActive = false,
                    IsDeleted = false
                };
                _context.UserEmails.Add(newuserEmail);
            }
            user.Email = userEmail.Email;
            _context.Update(user);
            _context.SaveChanges();
            BackgroundJob.Enqueue(() => _mailService.sendEmailChanged(user.Id, oldmail));
            TempData["Success"] = "Email address changed successfully.";
            return Redirect(Request.Headers["Referer"].ToString());
        }
        
        public ActionResult LoginHistory(int? id)
        {
            id ??= _httpContext.HttpContext.Session.GetInt32("SelectdUserId");
            if (id == null)
                return RedirectToAction("Index", "Users");
            User user = _context.Users
                .Include(x => x.UserLogons)
                .Include(x => x.Employee)
                     .ThenInclude(x => x.Sex)
                .FirstOrDefault(x => x.Id == id);
            if (user == null)
            {
                return RedirectToAction("Index", "Users");
            }
            return View(user);
        }
        public ActionResult EnableDisable2FA(int? id)
        {
            if (id == null)
                return BadRequest();
            var user = _context.Users.FirstOrDefault(x=>x.Id==id);
            if (user.Use2Fa)
                user.Use2Fa = false;
            else
                user.Use2Fa = true;
            _context.Update(user);
            _context.SaveChanges();
            TempData["Success"] = "2FA enabled success!";
            return Redirect(Request.Headers["Referer"].ToString());
        }
        public ActionResult VerifyUser(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var userLogon = _context.UserLogons.FirstOrDefault(x=>x.Id==id);
            if (userLogon.IsVerified)
                userLogon.IsVerified = false;
            else
            {
                userLogon.IsVerified = true;
            }
            _context.Update(userLogon);
            _context.SaveChanges();
            TempData["Success"] = "User logon verified success";
            return Redirect(Request.Headers["Referer"].ToString());
        }
        
        public ActionResult search(string q)
        {
            var data = _context.Users
                .Include(x=>x.Employee)
                .ToList().Where(p => p.Employee.FirstName.StartsWith(q, StringComparison.InvariantCultureIgnoreCase) || p.Employee.MiddleName.StartsWith(q, StringComparison.InvariantCultureIgnoreCase)).Take(30);
            var searchData = data.Select(p => new
            {
                p.Id,
                Name = p.Employee.FirstName
            }).ToList();
            return Json(searchData);
        }
    }
}
