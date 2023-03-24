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
    /// 计划任务BLL
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.14 10:36</date>
    /// </author>
    /// </summary>
    public class taskBll : RepositoryFactory<task>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT * FROM task");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public List<task> GetList(string id)
        {
            StringBuilder WhereSql = new StringBuilder();
            WhereSql.Append(@"and pid='" + id + "' ORDER BY id ASC");//indexsort
            return Repository().FindList(WhereSql.ToString());
        }
    }
}