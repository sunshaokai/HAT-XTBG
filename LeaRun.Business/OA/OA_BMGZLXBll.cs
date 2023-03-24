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
    /// OA_BMGZLX[OA_BMGZLX]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.17 19:30</date>
    /// </author>
    /// </summary>
    public class OA_BMGZLXBll : RepositoryFactory<OA_BMGZLX>
    {
        public DataTable GetPageList(string starttime, string endtime, string username, string FlowID, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
           
            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc)
from OA_BMGZLX a  LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue left join WF_GenerWorkFlow k on f.oid = k.workid left join base_department c on a.jsdwid=c.DepartmentId where 1=1 and (c.manager='"+ UserId + @"'  or a.CreateUserId='" + UserId + @"')");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.rq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND a.rq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND  a.jbr like '%" + username + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}