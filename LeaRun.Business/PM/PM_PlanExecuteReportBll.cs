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
    public class PM_PlanExecuteReportBll : RepositoryFactory<PM_PlanExecuteReport>
    {
       
        public List<PM_PlanExecuteReport> GetPlanExecuteReport(string planid,string taskdate,string zrr)
        {
            //StringBuilder WhereSql = new StringBuilder();
            //WhereSql.Append(@"and pid='" + id + "' ORDER BY indexsort ASC");
            //return Repository().FindList(WhereSql.ToString());

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT     a.*
                                      ,c.[realname]
	                                  ,b.[reportcontent]
                                FROM task a 
                                left join 
                                (select  reportcontent,ppid from PM_PlanReport
                                where createdate in(
                                select max(createdate) from PM_PlanReport group by ppid)) as b 
                                on a.ppid=b.ppid
                                left join Base_User c on a.zrr = c.UserId  
                                where 1=1 ");
            //strSql.Append(" AND ModuleId = @ModuleId ");
            //strSql.Append(" AND Category = @Category ");
            strSql.Append(" AND pid = @Id "); //and id not in (select distinct parent_id from task where pid = @Id  )
            

            if (!String.IsNullOrEmpty(taskdate))
            {
                DateTime dfirst = new DateTime( Convert.ToInt32( taskdate.Substring(0,4)) ,Convert.ToInt32( taskdate.Substring(5,2)), 1);
                string sfirst = dfirst.ToString();
                string slast = dfirst.AddMonths(1).AddDays(-1).ToString();
                strSql.Append(" AND ((start_date>=@sfirst AND end_date<=@slast) OR (start_date<=@sfirst AND end_date>=@sfirst) OR (start_date<=@slast AND end_date>=@slast)) ");
                parameter.Add(DbFactory.CreateDbParameter("@sfirst", sfirst));
                parameter.Add(DbFactory.CreateDbParameter("@slast", slast));
            }


            if (!String.IsNullOrEmpty(zrr))
            {
                strSql.Append(@" AND a.zrr=@zrr 
                                union all select 
                                task.*  ,null,null    
                                from mytask , task where mytask.parent_id= task.id and task.pid = @Id)
                                select distinct *  from mytask ");
                strSql.Insert(0,"with mytask as( ");
                parameter.Add(DbFactory.CreateDbParameter("@zrr", zrr));

            }



            strSql.Append(" ORDER BY id ASC");
            
            parameter.Add(DbFactory.CreateDbParameter("@Id", planid));
            //parameter.Add(DbFactory.CreateDbParameter("@Category", Category));
            //return Repository().FindListBySql(strSql.ToString());
            return Repository().FindListBySql(strSql.ToString(), parameter.ToArray());
        }

        public List<PM_PlanExecuteReport> GetmonthlyPlanExecuteReport(string planid, string taskdate, string zrr)
        {
            //StringBuilder WhereSql = new StringBuilder();
            //WhereSql.Append(@"and pid='" + id + "' ORDER BY indexsort ASC");
            //return Repository().FindList(WhereSql.ToString());

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT     a.[ppid]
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
                                FROM task a 
                                left join 
                                (select  reportcontent,ppid from PM_PlanReport
                                where createdate in(
                                select max(createdate) from PM_PlanReport group by ppid)) as b 
                                on a.ppid=b.ppid
                                where 1=1 ");
            //strSql.Append(" AND ModuleId = @ModuleId ");
            //strSql.Append(" AND Category = @Category ");
            strSql.Append(" AND pid = @Id and id not in (select distinct parent_id from task where pid = @Id  ) ");
            if (!String.IsNullOrEmpty(zrr))
            {
                strSql.Append(" AND a.zrr=@zrr ");
                parameter.Add(DbFactory.CreateDbParameter("@zrr", zrr));
            }

            if (!String.IsNullOrEmpty(taskdate))
            {
                DateTime dfirst = new DateTime(Convert.ToInt32(taskdate.Substring(0, 4)), Convert.ToInt32(taskdate.Substring(5, 2)), 1);
                string sfirst = dfirst.ToString();
                string slast = dfirst.AddMonths(1).AddDays(-1).ToString();
                strSql.Append(" AND ((start_date>='" + sfirst + "' AND end_date<='" + slast + "') OR (start_date<='" + sfirst + "' AND end_date>='" + sfirst + "') OR (start_date<='" + slast + "' AND end_date>='" + slast + "')) ");
                //parameter.Add(DbFactory.CreateDbParameter("@taskdate", taskdate));
            }

            strSql.Append(" ORDER BY id ASC");

            parameter.Add(DbFactory.CreateDbParameter("@Id", planid));
            //parameter.Add(DbFactory.CreateDbParameter("@Category", Category));
            //return Repository().FindListBySql(strSql.ToString());
            return Repository().FindListBySql(strSql.ToString(), parameter.ToArray());
        }

        //获取负责人信息
        public DataTable GetZrrList(string planid)
        {
            StringBuilder strSql = new StringBuilder();
            //strSql.Append(@"SELECT  * FROM  PM_Plan WHERE DeleteMark=1");
            strSql.Append(@"SELECT distinct
                           a.[zrr]
                          ,b.[realname]
                          FROM task a 
                          left join Base_User b on a.zrr = b.UserId  
                          where zrr  is not null and len(zrr)>0 and pid=@pid ");
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@pid", planid));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}