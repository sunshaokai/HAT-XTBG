using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Text;
using System.IO;
namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 项目计划信息控制器
    /// </summary>
    public class PM_CostAnalysisReportController : PublicController<PM_CostAnalysisReport>
    {
        PM_PlanExecuteReportBll pep_bll = new PM_PlanExecuteReportBll();

        [ManagerPermission(PermissionMode.Enforce)]

        public virtual ActionResult PM_CostAnalysisReport()
        {
            ViewBag.ReportUserName = ManageProvider.Provider.Current().UserName;
            return View();
        }

        public ActionResult PM_CostAnalysisReportSub()
        {
            string aspx = "~/Content/Report/Cost/CostReport.aspx";
            using (var sw = new StringWriter())
            {
                System.Web.HttpContext.Current.Server.Execute(aspx, sw, true);
                return Content(sw.ToString());
            }
        }
        /// <summary>
        /// 成本查询报表
        /// </summary>
        /// <param name="id">项目id</param>
        /// <returns></returns>
        public ActionResult TreeGridListJson(string id)
        {
            PM_CostAnalysisReportBll pm_cibll = new PM_CostAnalysisReportBll();
            List<PM_CostAnalysisReport> ListData = pm_cibll.GetCostReport(id);
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": [");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]}");
            return Content(sb.ToString());
        }

        private string TreeGridJson(List<PM_CostAnalysisReport> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            //List<PM_CostItemTemplate_d> ChildNodeList = ListData.FindAll(t => t.citcode.Contains(t.citcode + "."));
            //if (ChildNodeList.Count > 0) { index++; }
            foreach (PM_CostAnalysisReport entity in ListData)
            {

                entity.level = entity.picode.Split('.').Length - 1;
                entity.isLeaf = ListData.Count<PM_CostAnalysisReport>(t => t.picode.StartsWith(entity.picode + ".")) == 0 ? true : false;

                if (entity.level > 0)
                {
                    string parentcode = entity.picode.Substring(0, entity.picode.LastIndexOf("."));
                    entity.parentid = ListData.Find(t => t.picode == parentcode).piid;

                }
                else
                {
                    entity.parentid = "";
                }
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"expanded\":true,");
                strJson = strJson.Insert(1, "\"kmname\":\"" + entity.piname + "\",");
                sb.Append(strJson);
                //sb.Append(TreeGridJson(entity, index, entity.did));
            }
            return sb.ToString().Replace("}{", "},{");
        }
        /// <summary>
        /// 合同列表
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTList(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_CostItem ci = database.FindEntity<PM_CostItem>(KeyValue);
            if (ci==null)
            {
                return View();
            }
            ViewBag.piid = ci.piid;
            ViewBag.piname = ci.piname;
            ViewBag.pibudget = ci.pibudget;            
            return View();
        }
        /// <summary>
        /// 成本查询报表合同列表json
        /// </summary>
        /// <param name="piid">科目id</param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult HTGridPageListJson(string piid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                PM_CostAnalysisReportBll pm_cibll = new PM_CostAnalysisReportBll();
                DataTable ListData = pm_cibll.HTGetPageList(piid, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 合同变更列表
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTBGList(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_CostItem ci = database.FindEntity<PM_CostItem>(KeyValue);
            if (ci == null)
            {
                return View();
            }
            ViewBag.piid = ci.piid;
            ViewBag.piname = ci.piname;
            ViewBag.pibudget = ci.pibudget;
            return View();
        }
        /// <summary>
        /// 成本查询报表合同变更列表json
        /// </summary>
        /// <param name="piid">科目id</param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult HTBGGridPageListJson(string piid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                PM_CostAnalysisReportBll pm_cibll = new PM_CostAnalysisReportBll();
                DataTable ListData = pm_cibll.HTBGGetPageList(piid, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTDJ(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_ProjecInfo pi = database.FindEntity<PM_ProjecInfo>(KeyValue);
            if (pi == null)
            {
                return View();
            }
            ViewBag.pname = pi.pname;
            return View();
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTBG(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_ProjecInfo pi = database.FindEntity<PM_ProjecInfo>(KeyValue);
            if (pi == null)
            {
                return View();
            }
            ViewBag.pname = pi.pname;
            return View();
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTJS(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_ProjecInfo pi = database.FindEntity<PM_ProjecInfo>(KeyValue);
            if (pi == null)
            {
                return View();
            }
            ViewBag.pname = pi.pname;
            return View();
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTSJ(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_ProjecInfo pi = database.FindEntity<PM_ProjecInfo>(KeyValue);
            if (pi == null)
            {
                return View();
            }
            ViewBag.pname = pi.pname;
            return View();
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult HTZF(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_ProjecInfo pi = database.FindEntity<PM_ProjecInfo>(KeyValue);
            if (pi == null)
            {
                return View();
            }
            ViewBag.pname = pi.pname;
            return View();
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult LeaderHTDJ(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            PM_ProjecInfo pi = database.FindEntity<PM_ProjecInfo>(KeyValue);
            if (pi == null)
            {
                return View();
            }
            ViewBag.pname = pi.pname;
            return View();
        }
    }
}