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
    /// OA_ProjectReport[OA_ProjectReport]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.10.09 09:31</date>
    /// </author>
    /// </summary>
    public class OA_ProjectReportBll : RepositoryFactory<OA_ProjectReport>
    {
        public DataTable GetMsPjData(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from OA_ProjectReport where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Reportcontent like '%{0}%' or Reportprogress like '%{0}%' or Reportperson like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}