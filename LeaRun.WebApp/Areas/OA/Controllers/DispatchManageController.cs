using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class DispatchManageController : Controller
    {
        //
        // GET: /OA/DispatchManage/

        public ActionResult Index(string id)
        {
            ViewBag.flowNo = id;
            //System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
            //DataRow[] drs    = dt_task.Select("No='" + id + "'");
            //if (drs.Length > 0) ViewBag.IsFlow = true;
            ViewBag.IsFlow = true;
            //if (ViewBag.IsFlow == true)
            //{
            ViewBag.No = id;
              //  ViewBag.Name = drs[0]["Name"];
                
             
            //}
            return View();
        }
        //SpIndex
        public ActionResult SpIndex(string id)
        {

            ViewBag.flowNo = id;
            //System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
            //DataRow[] drs = dt_task.Select("No='" + id + "'");
            //if (drs.Length > 0) ViewBag.IsFlow = true;
            ViewBag.IsFlow = false;
            //if (ViewBag.IsFlow == true)
            //{
                //ViewBag.No = drs[0]["No"];
                //ViewBag.Name = drs[0]["Name"];
            ViewBag.No = id;

            //}
            return View();
        }
        //WcIndex

        public ActionResult WcIndex(string id)
        {
          
            ViewBag.flowNo = id;
            //System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
            //DataRow[] drs = dt_task.Select("No='" + id + "'");
            //if (drs.Length > 0) ViewBag.IsFlow = true;
            ViewBag.IsFlow = false;
            //if (ViewBag.IsFlow == true)
            //{
                ViewBag.No = id;
                //ViewBag.Name = drs[0]["Name"];


            //}
            return View();
        }
    }
}
