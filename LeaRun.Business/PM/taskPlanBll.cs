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

namespace LeaRun.Business
{
    /// <summary>
    /// taskPlan
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.03.16 13:52</date>
    /// </author>
    /// </summary>
    public class taskPlanBll : RepositoryFactory<taskPlan>
    {
        public DataTable GetTaskList(string pid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT * FROM taskPlan where pid='" + pid + "' order by id asc");
            return Repository().FindTableBySql(strSql.ToString());
        }
    }
}