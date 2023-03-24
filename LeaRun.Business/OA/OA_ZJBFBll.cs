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
    /// OA_ZJBF[OA_ZJBF]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.01.10 13:59</date>
    /// </author>
    /// </summary>
    public class OA_ZJBFBll : RepositoryFactory<OA_ZJBF>
    {
        public DataTable GetPageList(string lclb, string bfzt, string skzt, string htbh, string sjqk, string starttime, string endtime, string keyword, string FlowID, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from OA_ZJBF a LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
" left join WF_GenerWorkFlow k on f.oid = k.workid where 1=1 and a.CreateUserId='" + UserId + "'");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.rq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND a.rq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(lclb))
            {
                strSql.Append(@" AND  a.lclb like '%" + lclb + "%'");
            }
            if (!string.IsNullOrEmpty(bfzt))
            {
                strSql.Append(@" AND  a.bfzt like '%" + bfzt + "%'");
            }
            if (!string.IsNullOrEmpty(skzt))
            {
                strSql.Append(@" AND  a.skzt like '%" + skzt + "%'");
            }
            if (!string.IsNullOrEmpty(htbh))
            {
                strSql.Append(@" AND  a.htbh like '%" + htbh + "%'");
            }
            if (!string.IsNullOrEmpty(sjqk))
            {
                strSql.Append(@" AND  a.sjqk like '%" + sjqk + "%'");
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND  (a.lclb like '%" + keyword + "%' or a.bfzt like '%" + bfzt + "%' or  a.skzt like '%" + skzt + "%' or a.htbh like '%" + htbh + "%' or a.sjqk like '%" + sjqk + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListPrint(string lclb, string bfzt, string skzt, string htbh, string sjqk, string starttime, string endtime, string keyword, string FlowID, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID from OA_ZJBF a LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
" left join WF_GenerWorkFlow k on f.oid = k.workid where f.wfsta=1 ");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.rq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND a.rq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(lclb))
            {
                strSql.Append(@" AND  a.lclb like '%" + lclb + "%'");
            }
            if (!string.IsNullOrEmpty(bfzt))
            {
                strSql.Append(@" AND  a.bfzt like '%" + bfzt + "%'");
            }
            if (!string.IsNullOrEmpty(skzt))
            {
                strSql.Append(@" AND  a.skzt like '%" + skzt + "%'");
            }
            if (!string.IsNullOrEmpty(htbh))
            {
                strSql.Append(@" AND  a.htbh like '%" + htbh + "%'");
            }
            if (!string.IsNullOrEmpty(sjqk))
            {
                strSql.Append(@" AND  a.sjqk like '%" + sjqk + "%'");
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND  (a.lclb like '%" + keyword + "%' or a.bfzt like '%" + bfzt + "%' or  a.skzt like '%" + skzt + "%' or a.htbh like '%" + htbh + "%' or a.sjqk like '%" + sjqk + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}