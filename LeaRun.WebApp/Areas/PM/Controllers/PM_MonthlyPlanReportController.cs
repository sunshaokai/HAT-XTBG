using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;
using System.IO;
namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 项目计划信息控制器
    /// </summary>
    public class PM_MonthlyPlanReportController : PublicController<PM_MonthlyPlanExecuteReport>
    {
        PM_MonthlyPlanExecuteReportBll pep_bll = new PM_MonthlyPlanExecuteReportBll();

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult MonthlyPlanExecuteReport()
        {
            ViewBag.ReportUserName = ManageProvider.Provider.Current().UserName;
            return View();
        }

        public ActionResult MonthlyPlanExecuteReportSub()
        {
            string aspx = "~/Content/Report/Plan/MonthlyPlanExecuteReport.aspx";
            using (var sw = new StringWriter())
            {
                System.Web.HttpContext.Current.Server.Execute(aspx, sw, true);
                return Content(sw.ToString());
            }
            //return View();
        }

        public ActionResult ZrrListJson(string ptid)
        {
            DataTable ListData = pep_bll.GetZrrList(ptid);
            return Content(ListData.ToJson());
        }

 

    }
}