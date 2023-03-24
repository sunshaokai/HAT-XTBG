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
    /// PM_zblx
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.16 13:52</date>
    /// </author>
    /// </summary>
    public class PM_zblxBll : RepositoryFactory<PM_zblx>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT   PM_zblx.*, PM_ProjecInfo.pname
                            FROM      PM_zblx INNER JOIN
                           PM_ProjecInfo ON PM_zblx.ptid = PM_ProjecInfo.ptid WHERE 1=1");


            strSql.Append(@" AND PM_zblx.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}