//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
namespace LeaRun.Business
{
    /// <summary>
    /// OA_GYSCPXX[OA_GYSCPXX]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.10 09:50</date>
    /// </author>
    /// </summary>
    public class OA_GYSCPXXBll : RepositoryFactory<OA_GYSCPXX>
    { 

        public DataTable GetGYSXXData(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from OA_GYSCPXX where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (SupplierName like '%{0}%' or SupplierCode like '%{0}%' or ItemName like '%{0}%' or LeadTime like '%{0}%' or Fuel like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}