//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;
using System;
namespace LeaRun.Business
{
    /// <summary>
    /// task
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.14 10:36</date>
    /// </author>
    /// </summary>
    public class PM_MonthlyPlanExecuteReportBll : RepositoryFactory<PM_MonthlyPlanExecuteReport>
    {

        public List<PM_MonthlyPlanExecuteReport> GetMonthlyPlanExecuteReport(string projectid, string taskdate, string zrr, string StartTime, string EndTime)
        {
            //StringBuilder WhereSql = new StringBuilder();
            //WhereSql.Append(@"and pid='" + id + "' ORDER BY indexsort ASC");
            //return Repository().FindList(WhereSql.ToString());

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"                            SELECT     a.[ppid]
                                      ,a.[id]
                                      ,a.[end_date]
                                      ,a.[percent_done]
                                      ,a.[name]
                                      ,a.[priority]
                                      ,a.[baseline_start_date]
                                      ,a.[baseline_end_date]
                                      ,a.[parent_id]
                                      ,a.[duration]
                                      ,a.[duration_unit]
                                      ,a.[other_field]
                                      ,a.[pid]
                                      ,a.[start_date]
                                      ,a.[indexsort]
                                      ,a.[warning_type]
                                      ,a.[warning_days]
                                      ,a.[warning_important]
                                      ,a.[wbs]
                                      ,a.[zrr]
                                      ,a.[realname]
	                                  ,b.[reportcontent]									  
                                FROM taskPlan a 
                                left join 
                                (select  reportcontent,ppid from PM_PlanReportMonth
                                where createdate in(
                                select max(createdate) from PM_PlanReportMonth group by ppid)) as b 
                                on a.ppid=b.ppid
								inner join PM_PlanMonth c on c.planid=a.pid
                                where 1=1 ");
            //strSql.Append(" AND ModuleId = @ModuleId ");
            //strSql.Append(" AND Category = @Category ");
            //strSql.Append(" AND pid = @Id and id not in (select distinct parent_id from task where pid = @Id  ) ");
            if (!String.IsNullOrEmpty(zrr))
            {
                strSql.Append(" AND a.zrr=@zrr ");
                parameter.Add(DbFactory.CreateDbParameter("@zrr", zrr));
            }

            if (!String.IsNullOrEmpty(projectid))
            {
                strSql.Append(" AND c.ptid=@ptid ");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", projectid));
            }

            if (!String.IsNullOrEmpty(taskdate))
            {
                strSql.Append(" AND c.planyear+c.planmonth = @taskdate ");
                parameter.Add(DbFactory.CreateDbParameter("@taskdate", taskdate));
            }


            if (!String.IsNullOrEmpty(StartTime))
            {
                StartTime = StartTime.Replace("年", "-").Replace("月", "-").Replace("日", "");
            }
            if (!String.IsNullOrEmpty(EndTime))
            {
                EndTime = EndTime.Replace("年", "-").Replace("月", "-").Replace("日", "");
            }
            if (!String.IsNullOrEmpty(StartTime) && !String.IsNullOrEmpty(EndTime))
            {
                strSql.Append(" AND ((start_date>=@start_date AND end_date<=@end_date) OR (start_date<=@start_date AND end_date>=@start_date) OR (start_date<=@end_date AND end_date>=@end_date)) ");
                parameter.Add(DbFactory.CreateDbParameter("@start_date", StartTime));
                parameter.Add(DbFactory.CreateDbParameter("@end_date", EndTime));

            }
            if (!String.IsNullOrEmpty(StartTime) && String.IsNullOrEmpty(EndTime))
            {
                strSql.Append(" AND ((start_date>=@start_date AND end_date<=@start_date) OR (start_date>=@start_date)) ");
                parameter.Add(DbFactory.CreateDbParameter("@start_date", StartTime));
            }
            if (String.IsNullOrEmpty(StartTime) && !String.IsNullOrEmpty(EndTime))
            {
                strSql.Append(" AND ((start_date<=@end_date AND end_date>=@end_date) OR (end_date<=@end_date)) ");
                parameter.Add(DbFactory.CreateDbParameter("@end_date", EndTime));
            }
            strSql.Append(" ORDER BY id ASC ");

            
            return Repository().FindListBySql(strSql.ToString(), parameter.ToArray());
        }



        public DataTable GetZrrList(string ptid)
        {
            StringBuilder strSql = new StringBuilder();
            //strSql.Append(@"SELECT  * FROM  PM_Plan WHERE DeleteMark=1");
            strSql.Append(@"SELECT distinct
                           a.[zrr]
                          ,b.[realname]
                          FROM taskPlan a 
                          left join Base_User b on a.zrr = b.UserId  
						  inner join  PM_PlanMonth c on a.pid = c.planid
                          where a.zrr  is not null and len(a.zrr)>0  and c.ptid=@ptid ");
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}