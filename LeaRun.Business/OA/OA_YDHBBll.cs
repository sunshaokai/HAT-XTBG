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
    /// OA_YDHB[OA_YDHB]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.03.16 09:39</date>
    /// </author>
    /// </summary>
    public class OA_YDHBBll : RepositoryFactory<OA_YDHB>
    {
        public DataTable GetPageList(string FlowID, string hbyf, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from [dbo].[OA_YDHB] a
LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
                            " left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1 and a.CreateUserId = '" + userId + "' ");
            if (!string.IsNullOrEmpty(hbyf))
            {
                strSql.Append(@" AND a.hbyf= '" + hbyf + "'");
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public DataTable GetYDHBReportData(string year, string month)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select hbdl=(select m.FullName from Base_DataDictionaryDetail m where b.parentid=m.DataDictionaryDetailId),
b.hbfl,xh=identity(int,1,1),iszd='',b.hbnr,a.zrld,a.zrks into #temp from OA_YDHB a
left join OA_YDHBSub b on a.id=b.mainid
left join Base_DataDictionaryDetail c on b.hbflid=c.DataDictionaryDetailId
where a.hbyf='" + year+"-"+month+ @"'
group by a.zrks,b.parentid,b.hbfl,b.hbnr,a.zrld,c.SortCode
order by c.SortCode
select * from #temp
drop table #temp");
           
            DataTable ListData = Repository().FindTableBySql(strSql.ToString());
            return ListData;
        }
    }
}