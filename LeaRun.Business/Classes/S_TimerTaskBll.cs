//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;
namespace LeaRun.Business
{
   
    
    /// <summary>
    /// S_TimerTask[定时任务表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.14 11:31</date>
    /// </author>
    /// </summary>
    public class S_TimerTaskBll : RepositoryFactory<S_TimerTask>
    {
        public DataTable GetPageList(string keywords, int taskState, string methodName, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select *,lastState=(select top 1 RunState from s_timerTask_Run where taskid=a.id order by starttime desc) from S_TimerTask a where 1=1");
            if (!string.IsNullOrEmpty(keywords.Trim()))
            {
                strSql.Append(" and taskname like '%"+ keywords.Trim() + "%'");
            }
            if (taskState!=0)
            {
                if (taskState==1)
                {
                    strSql.Append(" and taskState= '启用'");
                }
                if (taskState==2)
                {
                    strSql.Append(" and taskState= '已停用'");
                }

            }
            if (!methodName.Trim().Equals("0"))
            {
                strSql.Append("  and methodName='"+ methodName.Trim()+"'");
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
         
        public DataTable GetPageRunList(string keywords, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from S_TimerTask_Run where 1=1");
            strSql.AppendFormat(@" and TaskId = '{0}'", keywords);
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}