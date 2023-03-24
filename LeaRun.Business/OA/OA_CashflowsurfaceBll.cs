//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_Cashflowsurface[OA_Cashflowsurface]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 14:35</date>
    /// </author>
    /// </summary>
    public class OA_CashflowsurfaceBll : RepositoryFactory<OA_Cashflowsurface>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from OA_Cashflowsurface where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and CASH like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}