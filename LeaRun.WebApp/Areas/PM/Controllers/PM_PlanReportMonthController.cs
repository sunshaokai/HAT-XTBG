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
    /// PM_PlanReportMonth控制器
    /// </summary>
    public class PM_PlanReportMonthController : PublicController<PM_PlanReportMonth>
    {
        public virtual ActionResult deleteFirstReport(PM_PlanReportMonth reportentity, string KeyValue, string ppid, string record, string zjhppid, string zjhtaskid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                string Message = "汇报成功";
                if (record != "1")
                {
                    strSql.Append(@"update taskplan set baseline_start_date=b.baseline_start_date,baseline_end_date=b.baseline_end_date,percent_done=b.percent_done from taskplan as a ,(select top 1 ppid,baseline_start_date,baseline_end_date,percent_done from PM_PlanReportMonth where id not in (select top 1 id  from PM_PlanReportMonth order by CreateDate desc)order by CreateDate desc) as b where a.ppid=b.ppid  and a.ppid='" + ppid + "'");
                }
                else
                {
                    strSql.Append(@"update taskplan set baseline_start_date=null,baseline_end_date=null,percent_done=0 where ppid='" + ppid + "'");
                }
                strSql.Append(@"delete PM_PlanReportMonth where id='" + KeyValue + "'");

                if (zjhtaskid != "" && zjhtaskid != null)
                {
                    if (record != "1")
                    {
                        strSql.Append(@"update task set baseline_start_date=b.baseline_start_date,baseline_end_date=b.baseline_end_date,percent_done=b.percent_done from task as a ,(select top 1 ppid,baseline_start_date,baseline_end_date,percent_done from PM_PlanReport where id not in (select top 1 id  from PM_PlanReport order by CreateDate desc)order by CreateDate desc) as b where a.ppid=b.ppid  and a.ppid='" + zjhppid + "'");
                    }
                    else
                    {
                        strSql.Append(@"update task set baseline_start_date=null,baseline_end_date=null,percent_done=0 where ppid='" + zjhppid + "'");
                    }
                    strSql.Append(@"delete PM_PlanReport where id='" + KeyValue + "'");
                }

                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, reportentity, null, ppid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, reportentity, null, ppid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}