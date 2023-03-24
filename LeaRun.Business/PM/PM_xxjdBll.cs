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
    /// PM_xxjd
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.03.12 14:08</date>
    /// </author>
    /// </summary>
    public class PM_xxjdBll : RepositoryFactory<PM_xxjd>
    {

        public DataTable GetPageList(string keyword, string ptid, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@" SELECT   c.*, u.pname
                             FROM      PM_xxjd c INNER JOIN
                             PM_ProjecInfo u ON c.ptid = u.ptid ");


            strSql.Append(@"where u.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@") ");
            if (!string.IsNullOrEmpty(ptid))
            {
                strSql.Append(@" AND c.ptid = @ptid ");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (ptheme LIKE @keyword
                                    OR pcontent LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}