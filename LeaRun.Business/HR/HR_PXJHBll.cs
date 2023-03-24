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
    /// ≈‡—µº∆ªÆ
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 10:48</date>
    /// </author>
    /// </summary>
    public class HR_PXJHBll : RepositoryFactory<HR_PXJH>
    {
        public DataTable GetPageList(string year, string month, string pxlb, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.* from HR_PXJH a where 1=1 ");
            if (!string.IsNullOrEmpty(pxlb) && pxlb != "null")
            {
                strSql.Append(@" AND pxlb = '" + pxlb + "'");
            }
            if (!string.IsNullOrEmpty(year) && year != "null")
            {
                strSql.Append(@" AND year = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(month) && month != "null")
            {
                strSql.Append(@" AND pxsj = '" + month + "'");
            }
          
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}