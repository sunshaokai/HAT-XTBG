//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_CPSJGL[产品件码升级表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.05.27 17:44</date>
    /// </author>
    /// </summary>
    public class OA_CPSJGLBll : RepositoryFactory<OA_CPSJGL>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from OA_CPSJGL where 1=1 ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (So LIKE @keyword
                                  or  CustomerPo like @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}