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

namespace LeaRun.Business
{
    /// <summary>
    /// PM_PlanReportMonth
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.03.17 10:43</date>
    /// </author>
    /// </summary>
    public class PM_PlanReportMonthBll : RepositoryFactory<PM_PlanReportMonth>
    {
        public DataTable GetList(string taskid, string ppid, string planid)
        {
            StringBuilder strSql = new StringBuilder();
            //strSql.Append(@"SELECT * FROM PM_PlanReportMonth WHERE ppid='" + ppid + "' ");
            strSql.Append(@"SELECT * FROM PM_PlanReportMonth WHERE 1=1 ");
            strSql.Append("and taskid='" + taskid + "' ORDER BY CreateDate Desc");
            return Repository().FindTableBySql(strSql.ToString());
        }
    }
}