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
    /// HR_HTQD[ºÏÍ¬Ç©¶©]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.19 08:36</date>
    /// </author>
    /// </summary>
    public class HR_HTQDBll : RepositoryFactory<HR_HTQD>
    {
        public DataTable GetPageList(string departid, string sfzh, string username, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,c.FullName as departname from HR_HTQD a left join base_user b on a.userid=b.userid left join Base_Department c on a.departid=c.DepartmentId where 1=1 ");
            if (!string.IsNullOrEmpty(departid) && departid != "null")
            {
                strSql.Append(@" AND a.departid = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND a.username like '%" + username + "%'");
            }
            if (!string.IsNullOrEmpty(sfzh))
            {
                strSql.Append(@" AND b.sfzh like '%" + sfzh + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}