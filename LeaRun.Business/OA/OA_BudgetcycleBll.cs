//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data.Common;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_Budgetcycle[OA_Budgetcycle]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 16:00</date>
    /// </author>
    /// </summary>
    public class OA_BudgetcycleBll : RepositoryFactory<OA_Budgetcycle>
    {
        public System.Data.DataTable GetPageList(string Year, string Month, string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from OA_Budgetcycle where 1=1");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.Append(@" and StartYear='" + Year + "'");
            }
            if (!string.IsNullOrEmpty(Month))
            {
                sb.Append(@" and StartMonth='" + Month + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and Exchangerate like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}