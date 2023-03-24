//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_Mpointmgt[OA_Mpointmgt]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.10 10:25</date>
    /// </author>
    /// </summary>
    public class OA_MpointmgtBll : RepositoryFactory<OA_Mpointmgt>
    {
        public DataTable JKDGL(string keywords,string monitorType, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            if(monitorType ==null)
            {
                sb.Append(@"select * from OA_Mpointmgt where 1=1");
            }
            else if(monitorType == "")
            {
                sb.Append(@"select * from OA_Mpointmgt where 1=1");
            }
            else
                sb.Append(string.Format(@"select * from OA_Mpointmgt where MonitorType ='{0}'", monitorType));

            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (PTname like '%{0}%' or PTIP like '%{0}%' or PTsize like '%{0}%' or XPoint like '%{0}%' or YPoint like '%{0}%' or PTColor like '%{0}%')", keywords);
            }
            return DataFactory.Database().FindTableBySql(sb.ToString());
        }
    }
}