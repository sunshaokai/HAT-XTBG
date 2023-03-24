using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    public class EM_WeeklyInspectionController : Controller
    {
        public ActionResult Index(string id)
        {
            ViewBag.flowNo = id;           
            ViewBag.IsFlow = true;
            ViewBag.No = id;          
            return View();
        }
        //SpIndex
        public ActionResult SpIndex(string id)
        {
            ViewBag.flowNo = id;
            ViewBag.IsFlow = false;
            ViewBag.No = id;   
            return View();
        }
        //WcIndex

        public ActionResult WcIndex(string id)
        {
            ViewBag.flowNo = id;   
            ViewBag.IsFlow = false;
            ViewBag.No = id;  
            return View();
        }

    }
}
