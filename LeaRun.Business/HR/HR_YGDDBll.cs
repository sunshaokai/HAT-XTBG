//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// HR_YGDD[员工调动]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.18 09:08</date>
    /// </author>
    /// </summary>
    public class HR_YGDDBll : RepositoryFactory<HR_YGDD>
    {
        public DataTable GetPageList(string starttime, string endtime, string username, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.* from HR_YGDD a where 1=1 ");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND ddsj >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND ddsj <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND  username like '%" + username + "%'");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}