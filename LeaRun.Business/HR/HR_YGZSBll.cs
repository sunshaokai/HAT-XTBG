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
    /// HR_YGZS[员工证书管理]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.17 16:29</date>
    /// </author>
    /// </summary>
    public class HR_YGZSBll : RepositoryFactory<HR_YGZS>
    {
        public DataTable GetPageList(string departid, string username, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.code from HR_YGZS a left join base_user b on a.userid=b.userid where 1=1 ");
            if (!string.IsNullOrEmpty(departid) && departid != "null")
            {
                strSql.Append(@" AND departmentID = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND a.username like '%" + username + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}