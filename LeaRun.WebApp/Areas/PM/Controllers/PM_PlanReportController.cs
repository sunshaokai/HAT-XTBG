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
    public class PM_PlanReportController : PublicController<PM_PlanExecuteReport>
    {
        PM_PlanExecuteReportBll pep_bll = new PM_PlanExecuteReportBll();

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult PlanExecuteReport()
        {
            ViewBag.ReportUserName = ManageProvider.Provider.Current().UserName;
            return View();
        }

        public ActionResult PlanExecuteReportSub()
        {
            string aspx = "~/Content/Report/Plan/PlanExecuteReport.aspx";
            using (var sw = new StringWriter())
            {
                System.Web.HttpContext.Current.Server.Execute(aspx, sw, true);
                return Content(sw.ToString());
            }
            //return View();
        }

        public ActionResult ZrrListJson(string planid)
        {
            DataTable ListData = pep_bll.GetZrrList(planid);
            return Content(ListData.ToJson());
        }

        /// <summary>
        /// 总计划进度执行报表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult TreeGridListJson(string id,string taskdate,string zrr)
        {
            List<PM_PlanExecuteReport> ListData = pep_bll.GetPlanExecuteReport(id, taskdate, zrr);
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": [");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]}");
            return Content(sb.ToString());
        }
        //int lft = 1, rgt = 1000000;
        private string TreeGridJson(List<PM_PlanExecuteReport> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<PM_PlanExecuteReport> ChildNodeList = ListData.FindAll(t => t.parent_id == Convert.ToInt32(ParentId));
            if (ChildNodeList.Count > 0) { index++; }
            foreach (PM_PlanExecuteReport entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                bool isLeaf = ListData.Count<PM_PlanExecuteReport>(t => t.parent_id == Convert.ToInt32(entity.id)) == 0 ? true : false;
                strJson = strJson.Insert(1, "\"isLeaf\":" + isLeaf.ToString().ToLower() + ",");
                strJson = strJson.Insert(1, "\"expanded\":true,");
                //strJson = strJson.Insert(1, "\"lft\":" + lft++ + ",");
                //strJson = strJson.Insert(1, "\"rgt\":" + rgt-- + ",");
                ///0--进度进行中且未延误，1--进度按时完成，2--进度延迟完成，3--进度延误未完成
                string status = "0";

                if (entity.start_date.HasValue && entity.end_date.HasValue && entity.percent_done.HasValue)
                {
                    //进度进行中且未延误
                    if (DateTime.Today <= entity.end_date.Value.Date && entity.percent_done < 100)
                    {
                        status = "0";
                    }
                    //进度按时完成
                    else if (entity.baseline_end_date.HasValue && entity.baseline_end_date.Value.Date <= entity.end_date.Value.Date && entity.percent_done == 100)
                    {
                        status = "1";
                    }
                    //进度延迟完成
                    else if ((entity.baseline_end_date.HasValue && entity.baseline_end_date.Value.Date > entity.end_date.Value.Date && entity.percent_done == 100) || (!entity.baseline_end_date.HasValue && entity.percent_done == 100))
                    {
                        status = "2";
                    }
                    //3--进度延误未完成
                    else if (DateTime.Today > entity.end_date.Value.Date && entity.percent_done < 100)
                    {
                        status = "3";
                    }
                }
                strJson = strJson.Insert(1, "\"status\":" + status + ",");
                sb.Append(strJson);
                sb.Append(TreeGridJson(ListData, index, entity.id.ToString()));
            }
            return sb.ToString().Replace("}{", "},{");
        }

        
        [ManagerPermission(PermissionMode.Ignore)]
        public  ActionResult ReportDetail()
        {
            return View("../task/ReportDetail");
        }

        
        [ManagerPermission(PermissionMode.Ignore)]
        public override ActionResult Detail()
        {
            return View("../task/Detail");
        }

    }
}