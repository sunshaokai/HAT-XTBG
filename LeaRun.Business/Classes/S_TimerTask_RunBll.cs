//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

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
    /// S_TimerTask_Run[定时任务执行记录]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.10 12:39</date>
    /// </author>
    /// </summary>
    public class S_TimerTask_RunBll : RepositoryFactory<S_TimerTask_Run>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from S_TimerTask_Run where 1=1");
            strSql.AppendFormat(@" and (TaskId like '%{0}%')", keywords);
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}