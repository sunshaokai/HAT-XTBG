//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_GWWC[公务外出]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.31 09:57</date>
    /// </author>
    /// </summary>
    public class OA_GWWCBll : RepositoryFactory<OA_GWWC>
    {
        public DataTable GetPageList(string keywords, string starttime, string endtime, string FlowID, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from OA_GWWC a LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
"  left join WF_GenerWorkFlow k on f.oid = k.workid where 1=1  ");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND wcksrq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND wcksrq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (bfgsmchxxdz like '%" + keywords + "%' or sqrusername like '%" + keywords + "%' or tbrxm like '%" + keywords + "%' or wccs like '%" + keywords + "%')");
            }
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(@" and createuserid='" + ManageProvider.Provider.Current().UserId + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}