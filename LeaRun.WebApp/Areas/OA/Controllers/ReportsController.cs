using LeaRun.Business;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class ReportsController : Controller
    {
        // GET: XFXJ/Reports
      
        public ActionResult Index(string id)
        {
            ViewBag.id = id;
            return View();
        }
        public ActionResult IndexSub(string id)
        {
            string aspx = "";
            if (id.Length>4)
            {
                switch (id.Split('-')[0].ToString())
                {
                    case "2":
                        aspx = "~/Content/Report/YDHBReport/YDHBHZReportCK.aspx?year="+ id.Split('-')[1].ToString() + "&month="+ id.Split('-')[2].ToString();
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (id)
                {
                    case "1":
                        aspx = "~/Content/Report/YDHBReport/YDHBHZReport.aspx";
                        break;
                    default:
                        break;
                }
            }
           
           

            using (var sw = new StringWriter())
            {
                System.Web.HttpContext.Current.Server.Execute(aspx, sw, true);
                return Content(sw.ToString());
            }
        }
    }
}