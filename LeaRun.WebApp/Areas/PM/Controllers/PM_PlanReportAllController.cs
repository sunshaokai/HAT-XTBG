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
    public class PM_PlanReportAllController : PublicController<PM_PlanReport>
    {
        //
        // GET: /PM/PM_PlanReportAll/

        //public ActionResult Index()
        //{
        //    return View();
        //}

        public virtual ActionResult deleteFirstReport(PM_PlanReport reportentity, string KeyValue, string ppid, string record)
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
                    DataTable dt = database.FindTableBySql("select * from taskplan where zjhppid='" + ppid + "'");
                    if (dt.Rows.Count > 0)
                    {
                        strSql.Append(@"update taskPlan set baseline_start_date=b.baseline_start_date,baseline_end_date=b.baseline_end_date,percent_done=b.percent_done from taskPlan as a ,(select top 1 ppid,baseline_start_date,baseline_end_date,percent_done from PM_PlanReportMonth where id not in (select top 1 id  from PM_PlanReportMonth order by CreateDate desc)order by CreateDate desc) as b where a.ppid=b.ppid  and a.ppid='" + dt.Rows[0]["ppid"] + "'");
                    }
                    strSql.Append(@"update task set baseline_start_date=b.baseline_start_date,baseline_end_date=b.baseline_end_date,percent_done=b.percent_done from task as a ,(select top 1 ppid,baseline_start_date,baseline_end_date,percent_done from PM_PlanReport where id not in (select top 1 id  from PM_PlanReport order by CreateDate desc)order by CreateDate desc) as b where a.ppid=b.ppid  and a.ppid='" + ppid + "'");//查询倒数第二条汇报记录数据，更新task表完成率、实际开始、结束时间
                }
                else
                {
                    DataTable dt = database.FindTableBySql("select * from taskplan where zjhppid='" + ppid + "'");
                    if (dt.Rows.Count > 0)
                    {
                        strSql.Append(@"update taskPlan set baseline_start_date=null,baseline_end_date=null,percent_done=0 where ppid='" + dt.Rows[0]["ppid"] + "'");
                    }
                    strSql.Append(@"update task set baseline_start_date=null,baseline_end_date=null,percent_done=0 where ppid='" + ppid + "'");
                }
                strSql.Append(@"delete PM_PlanReport where id='" + KeyValue + "'");
                strSql.Append(@"delete PM_PlanReportMonth where id='" + KeyValue + "'");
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
