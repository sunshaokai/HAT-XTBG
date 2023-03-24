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
    /// OA_OfficeSupplySQMain[OA_OfficeSupplySQMain]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.30 09:27</date>
    /// </author>
    /// </summary>
    public class OA_OfficeSupplySQMainBll : RepositoryFactory<OA_OfficeSupplySQMain>
    {
        public DataTable GetPageList(string FlowID, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate
,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from [dbo].[OA_OfficeSupplySQMain] a
LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
                            " left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1 and a.CreateUserId = '" + ManageProvider.Provider.Current().UserId + "' ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND OSDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND OSDate<= '" + EndTime + "'");
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}