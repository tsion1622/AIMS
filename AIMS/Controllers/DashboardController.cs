using Microsoft.AspNetCore.Mvc;
using AIMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AIMS.Controllers
{
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult cfg_01()
        {
            return View();
        }
          public ActionResult sims_01()
        {
            return View();
        }

        public ActionResult hrm_01()
        {
            return View();
        } 
        public ActionResult app_01()
        {
            return View();
        } 
        public ActionResult app_02()
        {
            return View();
        }

        public ActionResult app_03()
        {
            return View();
        }

        public ActionResult app_04()
        {
            return View();
        }
    }
}