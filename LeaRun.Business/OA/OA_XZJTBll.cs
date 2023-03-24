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
    /// OA_PMCSCPG[OA_PMCSCPG]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.15 14:08</date>
    /// </author> 
    /// </summary> 
    public class OA_XZJTBll : RepositoryFactory<OA_XZJT>
    {

        public DataTable GetPMCData(string keywords, string ids, string gxs, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append("select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,Ggxh,(select  isnull( sum( CONVERT(decimal, REPLACE( pbl,'%',''))),0)  pcs from MFG_SCLHSub where mainid='" + ids + "'  and scxap= DeviceDesc) pcs,'' sbsy  from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !=''  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Sbbh like '%{0}%' or DeviceDesc like '%{0}%' or WorkCenter like '%{0}%'or DeviceNumber like '%{0}%')", keywords);
            }
            if (!string.IsNullOrEmpty(gxs))
            {
                sb.AppendFormat(@" and devicebadnumber='{0}'", gxs);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPMCDataAD(string keywords, string gx, string cpxh,string gdh, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select  * from [10.2.50.27].myoa.dbo.T_Me_Device where device in(select device  from  [10.2.50.27].myoa.dbo.T_Me_ProcessingData a where  mecode='{0}' and gdh='{2}'  and marks='1' and menum='{1}' )", cpxh, gx,gdh);
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Sbbh like '%{0}%' or DeviceDesc like '%{0}%' or WorkCenter like '%{0}%'or DeviceNumber like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPMCDataTo(string keywords, string ids, string gxs, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"	  select * from (		SELECT DISTINCT          ins.ITEM8 value,ins.Item10 khdh,ins.Item13 bjm, ins.ITEM43 sl,ins.item7 as sqr,ins.ITEM9 as sqrq,   
			           ins.ITEM8 + '-' + CONVERT(VARCHAR(12), CAST(ins.item9 AS DATE), 101) [text],ins.ITEM9,ins.ITEM14,(select top 1 j.item144 from 流程优先级表 j where j.insid=ins.InsID ) item144 ,ins.InsID     FROM    [10.2.50.27].Flowprod.dbo.Task task   
					           INNER JOIN [10.2.50.27].Flowprod.dbo.Task tRoot ON tRoot.TskID = task.RootID                                   AND (tRoot.[State] = 'running')        
							    INNER JOIN [10.2.50.27].Flowprod.dbo.Task_ArtIns art ON art.TskID = task.TskID          INNER JOIN [10.2.50.27].Flowprod.dbo.ART00291456108776998_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM8 <> '' 
		 WHERE 1=1  AND DATEDIFF(day,CAST('2017-09-01 00:00:00' AS DATE),DATEADD(S, CAST(tRoot.StartTime AS BIGINT) / 1000 + 8 * 3600, '1970-01-01 00:00:00')) >= 0  AND DATEDIFF(day,DATEADD(S, CAST(tRoot.StartTime AS BIGINT) / 1000 + 8 * 3600,
		  '1970-01-01 00:00:00'),CAST('2023/5/10 15:49:23' AS DATE)) >= 0 
		  ) t ");
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}