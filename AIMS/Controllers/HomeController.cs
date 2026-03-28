using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using AIMS.Models;
using AIMS.Controllers;
using DocumentFormat.OpenXml.InkML;
using AIMS;
using AIMS.Utilities;
using hu_utils;
using Insya.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Spreadsheet;

namespace AIMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly AIMSContext _context;

        private readonly IHttpContextAccessor _httpContext;

        private readonly CurrentUser _currentUser;

        public HomeController(AIMSContext context, IHttpContextAccessor httpContext, CurrentUser currentUser)
        {
            _context = context;
            _httpContext = httpContext;
            _currentUser = currentUser;
        }

        public ActionResult Index()
        {
            var _session=_httpContext.HttpContext.Session;
            ViewBag.MenuTypeId = 1;
            //var userId = HttpContext.Session.GetInt32("UserId");

            //if (userId==null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            var applicationCode= _session.GetString("ApplicationCode");
            if (applicationCode!=null)
            {
                return RedirectToAction(applicationCode, "Dashboard");
            }
            return View();
        }

        public ActionResult Menus()
        {
            return View();
        }

        public IActionResult  About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult LogIn()
        {

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId!=null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        public ActionResult Logout()
        {
            TempData["Headedto"] = null;
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Clear();
           
            return RedirectToAction("LogIn", "Home");
        }

        public ActionResult ForgotPassword()
        {
            ViewBag.Message = "Your reset page.";

            return View();
        }

        public ActionResult ChangeLayout(string Name)
        {
            TempData["info"] = "Layout has been changed successfully.";
            HttpContext.Session.SetString("Layout",Name);
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            
            return RedirectToAction("Index", "Home");
        }

        public ActionResult ChangeLang(string lang = "en_US")
        {
            //Response.Cookies["CacheLang"].Value = lang;
            HttpContext.Session.SetString("lang", lang);
            TempData["info"] = "Language has been changed successfully.";

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult ResetPassword(string id, string verification_code)
        {
            //if (!string.IsNullOrEmpty(id))
            //{
            //    if (_context.UserPasswordResets.Any(x => x.Token == id && x.ExpiryDate > DateTime.Now && x.Validated != true))
            //    {
            //        var USrPR = _context.UserPasswordResets.FirstOrDefault(x => x.Token == id);

            //        var prvm =new PasswordResetViewModel
            //        {
            //            FullName = USrPR.User.Employee.FullName,
            //            Token = USrPR.Token,
            //            ExpiryDate = USrPR.ExpiryDate,
            //            Photo = USrPR.User.Employee.PhotoUrl,
            //            uprId = USrPR.Id,
            //            VerificationCode = verification_code
            //        };

            //        return View(prvm);
            //    }
            //    else
            //    {
            //        TempData["Error"] = "The link you are trying to access is already verified or expired.";
            //    }

            //}
            return RedirectToAction("Login");
        }


        public ActionResult MyProfile()
        {
            //if (string.IsNullOrEmpty(_session.GetString("UserId")))
            //{
            //    return RedirectToAction("Index", "Home");
            //}
            //int userId = int.Parse(_session.GetString("UserId"));
            //var user = _context.Users.Find(userId);
            return View();//user
        }

        public ActionResult ChangePassword()
        {
            //if (string.IsNullOrEmpty(_session.GetString("UserId")))
            //{
            //    return RedirectToAction("Index", "Home");
            //}
            //int userId = int.Parse(_session.GetString("UserId"));
            //ViewBag.pwdChanges = _context.UserPasswords.Where(x => x.UserId == userId);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}