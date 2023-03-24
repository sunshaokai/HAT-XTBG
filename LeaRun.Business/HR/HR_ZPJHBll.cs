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
    /// HR_ZPJH[ÕÐÆ¸¼Æ»®]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.14 08:50</date>
    /// </author>
    /// </summary>
    public class HR_ZPJHBll : RepositoryFactory<HR_ZPJH>
    {
        public DataTable GetPageList(string departid, string zwmc, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName from HR_ZPJH a left join Base_Department b on a.departid=b.DepartmentId  where 1=1 ");
            if (!string.IsNullOrEmpty(departid))
            {
                strSql.Append(@" AND departid = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(zwmc))
            {
                strSql.Append(@" AND zwmc like '%" + zwmc + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}