//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// PM_PlanReport
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.15 14:22</date>
    /// </author>
    /// </summary>
    public class PM_PlanReportBll : RepositoryFactory<PM_PlanReport>
    {
        public DataTable GetList(string taskid, string ppid, string planid, string ptid)
        {
            StringBuilder strSql = new StringBuilder();
            //strSql.Append(@"SELECT * FROM PM_PlanReport WHERE 1=1 ");
            //strSql.Append("and taskid='" + taskid + "' ORDER BY CreateDate Desc");
            if (ptid != "")
            {
                strSql.Append(@"select PM_PlanReport.* from PM_PlanReport,pm_plan,task where task.pid=pm_plan.planid and PM_PlanReport.ppid=task.ppid and pm_plan.ptid='" + ptid + "' and PM_PlanReport.taskid='" + taskid + "' order by CreateDate Desc");
            }
            else
            {
                strSql.Append(@"select PM_PlanReport.* from PM_PlanReport,pm_plan,task where task.pid=pm_plan.planid and PM_PlanReport.ppid=task.ppid and pm_plan.ptid in(select ptid from pm_plan where pm_plan.planid='" + planid + "') and PM_PlanReport.taskid='" + taskid + "' order by CreateDate Desc");
            }
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetTaskList(string planid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@" select task.* from task ,pm_plan,PM_PlanMonth
                             where task.pid=pm_plan.planid
                            and pm_plan.CurrentMark=1
                            and pm_plan.ptid=PM_PlanMonth.ptid
                            and task.id not in(select parent_id from task) 
                            and PM_PlanMonth.planid='" + planid + "' order by id asc");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetRemindList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT a.id,a.warningdays,b.ppid,b.name,b.start_date,b.end_date,d.pname
                              FROM PM_Warning as a,task as b,PM_Plan as c,PM_ProjecInfo as d  
                            where a.warningtype='任务开始前' 
                            and b.pid=c.planid 
                            and c.ptid=d.ptid 
                            and a.warninguserid='" + ManageProvider.Provider.Current().UserId
                            + @"' and a.ppid=b.ppid 
                            and ((select datediff(day,getdate(),b.start_date))between 0 and a.warningdays)                           
                            and a.id in(select max(id) from  PM_Warning where warninguserid='" + ManageProvider.Provider.Current().UserId
                            + @"' and warningtype='任务开始前' group by ppid) 
                            and not exists(select 1 from  PM_PlanReport where ppid=b.ppid) 
                            order by c.planid,b.id asc");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetLateRemindList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT a.id,a.warningdays,b.ppid,b.name,b.start_date,b.end_date,d.pname,b.percent_done
                               FROM PM_Warning as a,task as b,PM_Plan as c,PM_ProjecInfo as d  
                               where a.warningtype='任务结束后' 
                               and b.pid=c.planid 
                               and c.ptid=d.ptid 
                               and a.warninguserid='" + ManageProvider.Provider.Current().UserId + @"' 
                               and a.ppid=b.ppid                               
                               and ((select datediff(day,b.end_date,getdate()))>=a.warningdays)                              
                               and a.id in(select max(id) from  PM_Warning where warninguserid='" + ManageProvider.Provider.Current().UserId
                            + @"' and warningtype='任务结束后' group by ppid) 
                               and b.percent_done!=100 order by c.planid,b.id asc");
            return Repository().FindTableBySql(strSql.ToString());
        }
    }
}