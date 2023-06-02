//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Flow_Form[Flow_Form]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 11:21</date>
    /// </author>
    /// </summary>
    public class Flow_FormBll : RepositoryFactory<Flow_Form>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,usingdepName=(select FullName from Base_Roles where RoleId=a.usingdep) from Flow_Form a where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND a.Name like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

      
    }
}