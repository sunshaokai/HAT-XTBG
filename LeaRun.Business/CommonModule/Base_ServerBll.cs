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
using System.Linq;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Base_Server[服务器数据]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.17 09:22</date>
    /// </author>
    /// </summary>
    public class Base_ServerBll : RepositoryFactory<Base_Server>
    {
        public DataTable GetPageList(string keywords,  ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
//            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc)
//from OA_BMGZLX a  LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue left join WF_GenerWorkFlow k on f.oid = k.workid left join base_department c on a.jsdwid=c.DepartmentId where 1=1 and (c.manager='" + UserId + @"'  or a.CreateUserId='" + UserId + @"')");
            strSql.Append(@"select *,FormId=(select top 1 id from flow_form where ExternalURL like '%Base_Server%') from Base_Server a where 1=1");
            //if (!string.IsNullOrEmpty(starttime) && starttime != "")
            //{
            //    strSql.Append(@" AND a.rq >= '" + starttime + "'");
            //}
            //if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            //{
            //    strSql.Append(@" AND a.rq <= '" + endtime + "'");
            //}
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  (servername like '%" + keywords + "%' or serverip like '%" + keywords + "%' or dbtype like '%" + keywords + "%' or username like '%" + keywords + "%' or remark like '%" + keywords + "%' ) ");
            }
           
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}