//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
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
    public class OA_PMCSCPGBll : RepositoryFactory<OA_PMCSCPG>
    {
        /// <summary>
        /// 得到实时数量和合格数量
        /// </summary>
        /// <param name="keywords">工号</param>
        /// <param name="useyear">日期</param>
        /// <param name="isbf">机台</param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPMCData(string keywords, string jgdh, string opData, string useyear, string isbf, string year, string EndWork, string pc, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            if (useyear != "" || useyear != null)
            {
                year = useyear;
            }
            sb.AppendFormat(@"
select  ( select top 1 lasttime from (
		 select *,(select top 1 Code from Base_User s where s.ControlCode=a.controlcode and State <>'已离职' ) code from OA_DeviceUserInfo a 
		 where  CONVERT(varchar(100), lasttime, 23) ='{0}') t where code=Worknumber and device= Machineplatform ) lastime,
		 ( select top 1  stoptime from (
		 select *,(select top 1 Code from Base_User s where s.ControlCode=a.controlcode and State <>'已离职' ) code from OA_DeviceUserInfo a 
		 where  CONVERT(varchar(100), lasttime, 23) ='{0}' ) t where code=Worknumber and device= Machineplatform ) ssendtime ,a.*,( select count(*) from MFG_ProductInfo where dateTime >=(case when a.Shift='C' then DATEADD(DAY,1,'{0}')+' '+f.Starttime else  '{0} '+f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek))*isnull(REPLACE(a.zz,'&nbsp;','1'),1) sssl,( select count(*) from MFG_ProductInfo where dateTime >=(case when a.Shift='C' then DATEADD(DAY,1,'{0}')+' '+f.Starttime else  '{0} '+f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek))*isnull(REPLACE(a.zz,'&nbsp;','1'),1) yysl,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
        '0' as bhgsl,'8' as hs,isnull(
			 (select sum(CONVERT(DECIMAL(5,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs,
'0' as aglls ,
            				totalNumber = 0,'' brgy
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1   ", year, EndWork);


            if (!string.IsNullOrEmpty(pc))
            {
                sb.AppendFormat(@" and partnumber = '{0}'", pc);
            }
            else
            {
                sb.AppendFormat(@" and Datework >= '{0}' and Datework<='{1}' ", year, EndWork);
                if (!string.IsNullOrEmpty(jgdh))
                {
                    sb.AppendFormat(@" and Processingnumber = '{0}'", jgdh);
                }
                if (!string.IsNullOrEmpty(opData) && opData != "")
                {
                    sb.AppendFormat(@" and Processname = '{0}'", opData);
                }
                if (!string.IsNullOrEmpty(keywords))
                {
                    sb.AppendFormat(" and Worknumber like '%{0}%'", keywords);
                }
                if (!string.IsNullOrEmpty(isbf))
                {
                    sb.AppendFormat(" and Machineplatform like '%{0}%'", isbf);
                }
            }


            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }



        public DataTable HSGetPMCData(string cpxh, string gdh, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"select * from Base_HSXTGDB where 1=1");


            if (!string.IsNullOrEmpty(cpxh))
            {
                sb.AppendFormat(@" and cpxh like '%{0}%'", cpxh);
            }
            if (!string.IsNullOrEmpty(gdh))
            {
                sb.AppendFormat(@" and gdh like '%{0}%'", gdh);
            }


            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable HSGetPMCDataTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@" select * from PMC_核数库存 where 1=1 and bid='{0}'", keywords);
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        /// <summary>
        /// 得到实时数量和合格数量
        /// </summary>
        /// <param name="keywords">工号</param>
        /// <param name="useyear">日期</param>
        /// <param name="isbf">机台</param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPMCData(string keywords, string useyear, string isbf)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            //(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end)
            //(case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end)
            sb.Append(@"select a.*,(select count(*) from MFG_ProductInfo where workId = a.Worknumber and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end)) as sssl,
               (select count(*) from MFG_ProductInfo where workId = a.Worknumber and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end))-Scrapnumber as aglls 
             from OA_PMCSCPG a  left join OA_ABCBaiCitime b on a.Shift = b.Shift  where 1=1  and(1=1");
            if (!string.IsNullOrEmpty(useyear))
            {
                sb.AppendFormat(@" and Datework = '{0}'", useyear);
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" and Worknumber like '%{0}%'", keywords);
            }
            if (!string.IsNullOrEmpty(isbf))
            {
                sb.AppendFormat(" and Machineplatform like '%{0}%'", isbf);
            }
            sb.AppendFormat(")");
            DataTable dt = Repository().FindTableBySql(sb.ToString());
            return Repository().FindTableBySql(sb.ToString(), parameter.ToArray());
        }

        public DataTable GetSetformata(string KeyValue)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"
 update OA_PMCSCPG set Worknumber=NULL where Worknumber='&nbsp;'
select a.*,(select count(*) from MFG_ProductInfo where workNum = a.Worknumber 
and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + b.Starttime else  a.Datework+' ' + b.Starttime end) and
 dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+b.Endtime else  a.Datework+' '+b.Endtime end)) as sssl,
                (select count(*) from MFG_ProductInfo where workNum = a.Worknumber 
				and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + b.Starttime else  a.Datework+' ' + b.Starttime end)
				 and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+b.Endtime else  a.Datework+' '+b.Endtime end))-Scrapnumber as aglls 
             from OA_PMCSCPG a  left join OA_ABCBaiCitime b on a.Shift = b.Shift  where 1=1");
            if (!string.IsNullOrEmpty(KeyValue))
            {
                sb.AppendFormat(@" and (a.id like '%{0}%')", KeyValue);
            }
            return Repository().FindTableBySql(sb.ToString());
        }

        public DataTable GetPMCXZData(string KeyValue)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            string sql = string.Format(@"SELECT 
                a.WorkOrd,a.ID,a.ItemNum,a.QtyOrded,a.QtyCompleted,
                CASE WHEN a.QtyOrded-a.QtyCompleted<0 THEN 0 ELSE a.QtyOrded-a.QtyCompleted END AS Shortage,
                a.RoutingCode,CONVERT(VARCHAR(100),a.WOCloseDate,111) AS WOCloseDate,a.STATUS,b.Op,b.WorkCtr,b.Machine,b.StdMoveTime,
                b.QtyRework,b.StdRunTime,b.StdSetupTime,b.Descr
                FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.WorkOrdRouting b ON a.WorkOrd=b.WorkOrd  and a.STATUS <>'C' AND a.ItemNum = '{0}'",
                KeyValue);
            DataTable dt = Repository().FindTableBySql(sql.ToString());
            return Repository().FindTableBySql(sql.ToString());
        }


        public DataTable HJGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"SELECT a.ID,( select top 1 CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where QADCusID=b.Buyer) khbh,REF_Po,OrderNo,REF_No,HAT_Code,Quantity,ODate  FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1' ");
            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));

            if (!string.IsNullOrEmpty(keywords))
            {
                sql += string.Format(@" AND HAT_Code like '%{0}%'", keywords);
            }
            DataTable List = Repository().FindTablePageBySql(sql, parameter.ToArray(), ref jqgridparam);
            return List;
        }
        public DataTable HJGetPageListTo(string keywords, string sale, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"  select  distinct  SaleNum 工单号,SaleNum as id  from PMC_ProductionGreenLight where itemnum='{0}' and salesord='{1}' ", keywords, sale);
            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));

            DataTable List = Repository().FindTablePageBySql(sql, parameter.ToArray(), ref jqgridparam);
            return List;
        }
        public DataTable HJGetPageListToo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@" select * from Base_KFHJPlay  where jgd='{0}' ", keywords);


            DataTable List = DataFactory.Database().FindTableBySql(sql);
            return List;
        }

        public DataTable GetPMCBLCata(string KeyValue, string ter)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"SELECT 
                a.WorkOrd,a.ID,a.ItemNum,a.QtyOrded,a.QtyCompleted,a.SalesJob,
                CASE WHEN a.QtyOrded-a.QtyCompleted<0 THEN 0 ELSE a.QtyOrded-a.QtyCompleted END AS Shortage,
                a.RoutingCode,CONVERT(VARCHAR(100),a.WOCloseDate,111) AS WOCloseDate,a.STATUS,b.Op,b.WorkCtr,b.Machine,b.StdMoveTime,
                b.QtyRework,b.StdRunTime,b.StdSetupTime,b.Descr
                FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.WorkOrdRouting b ON a.WorkOrd=b.WorkOrd and a.STATUS <>'C'  AND b.Op = '{0}'and a.WorkOrd = '{1}' ",
                KeyValue, ter);
            DataTable dt = Repository().FindTableBySql(sql.ToString());
            return Repository().FindTableBySql(sql.ToString());
        }
        public DataTable GetXZGXCata(string KeyValue, string ter)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            //string sql = string.Format(@"SELECT 
            //    a.WorkOrd,a.ID,a.ItemNum,a.QtyOrded,a.QtyCompleted,a.SalesJob,
            //    CASE WHEN a.QtyOrded-a.QtyCompleted<0 THEN 0 ELSE a.QtyOrded-a.QtyCompleted END AS Shortage,
            //    a.RoutingCode,CONVERT(VARCHAR(100),a.WOCloseDate,111) AS WOCloseDate,a.STATUS,b.Op,b.WorkCtr,b.Machine,b.StdMoveTime,
            //    b.QtyRework,b.StdRunTime,b.StdSetupTime,b.Descr
            //    FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
            //    INNER JOIN [10.2.50.27].QADProd.dbo.WorkOrdRouting b ON a.WorkOrd=b.WorkOrd and a.STATUS <>'C'  AND b.ItemNum = '{0}'and a.WorkOrd = '{1}' ",
            //    KeyValue, ter);
            string sql = string.Format(@"
 SELECT 
                a.WorkOrd,a.ID,a.ItemNum,a.QtyOrded,a.QtyCompleted,a.SalesJob,
                CASE WHEN a.QtyOrded-a.QtyCompleted<0 THEN 0 ELSE a.QtyOrded-a.QtyCompleted END AS Shortage,
                a.RoutingCode,CONVERT(VARCHAR(100),a.WOCloseDate,111) AS WOCloseDate,a.STATUS,b.MENUM AS Op,b.gdh as WorkCtr,b.device as Machine,0 as StdMoveTime,
                0 as QtyRework,(b.mezjtime +b.prodtime) as StdRunTime,b.preptime as StdSetupTime,b.menumdesc as Descr
                FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                INNER JOIN [10.2.50.27].myoa.dbo.T_Me_ProcessingData b ON a.WorkOrd=b.gdh and a.STATUS <>'C'  AND b.MECODE = '{0}'and a.WorkOrd = '{1}' and b.marks=1
 ",
                KeyValue, ter);
            DataTable dt = Repository().FindTableBySql(sql.ToString());
            return Repository().FindTableBySql(sql.ToString());
        }

        public DataSet GetMFGChartData(string workId, string StartTime, string EndTime, string controlCode, string hcodek)
        {
            //查询数据并判断
            string sql = string.Format(@" 
 select   Row_Number() OVER (ORDER BY worknum) number,* from (
 
 select datetime, worknum, jobNum, (CASE when LAG(dateTime) OVER(ORDER BY dateTime) is null then '{1}'
 else LAG(dateTime) OVER(ORDER BY dateTime) end)
  as kssj, dateTime as jssj,isnull(datediff(second,
 (CASE when LAG(dateTime) OVER(ORDER BY dateTime) is null then '{1}'
 else LAG(dateTime) OVER(ORDER BY dateTime) end), dateTime), 0) as hs,id 
 
 from[dbo].[MFG_ProductInfo] where ( jobNum = '{0}' or jobNum='{4}') and  dateTime >= '{1}'
 and dateTime <= '{2}'  
 ) as t  ORDER BY dateTime 
 ", controlCode, StartTime, EndTime, controlCode, hcodek);
            string sqlAvg = string.Format(@" 
 select avg(hs) as avgValue,max(hs) as maxValue from (
 select datetime, worknum, jobNum, (CASE when LAG(dateTime) OVER(ORDER BY dateTime) is null then '{1}'
 else LAG(dateTime) OVER(ORDER BY dateTime) end)
  as kssj, dateTime as jssj,isnull(datediff(second,
 (CASE when LAG(dateTime) OVER(ORDER BY dateTime) is null then '{1}'
 else LAG(dateTime) OVER(ORDER BY dateTime) end), dateTime), 0) as hs,id 
 from[dbo].[MFG_ProductInfo] where ( jobNum = '{0}' or jobNum='{4}') and  dateTime >= '{1}'
 and dateTime <= '{2}'  
 
 ) as t 
 ", controlCode, StartTime, EndTime, controlCode, hcodek);

            DataSet ds = new DataSet();
            DataTable dtAll = Repository().FindTableBySql(sql);
            dtAll.TableName = "all";
            ds.Tables.Add(dtAll);
            DataTable dtAvg = Repository().FindTableBySql(sqlAvg);
            dtAvg.TableName = "avg";
            ds.Tables.Add(dtAvg);
            return ds;
        }
        public DataTable GetPMCYGData(string keywords, string useyear, string isbf, string worknum, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select a.*,(select count(*) from MFG_ProductInfo where workId = a.Worknumber and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end)) as sssl,
               (select count(*) from MFG_ProductInfo where workId = a.Worknumber and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end))-Scrapnumber as aglls 
             from OA_PMCSCPG a  left join OA_ABCBaiCitime b on a.Shift = b.Shift  where Worknumber = '{0}'", worknum);
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Datework = '{0}' and Machineplatform like '%{2}%')", useyear, isbf);
            }
            DataTable dt = Repository().FindTableBySql(sb.ToString());
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPMCDatagrfk(string useyear, string isbf, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select a.*,(select count(*) from MFG_ProductInfo where workId = a.Worknumber and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end)) as sssl,
               (select count(*) from MFG_ProductInfo where workId = a.Worknumber and dateTime >=(case when a.Shift = 'C' then DATEADD(DAY,1, a.Datework)+' ' + f.Starttime else  a.Datework+' ' + f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,a.Datework)+' '+f.Endtime else  a.Datework+' '+f.Endtime end))-Scrapnumber as aglls 
             from OA_PMCSCPG a  left join OA_ABCBaiCitime b on a.Shift = b.Shift  where 1=1  and(1=1");
            if (!string.IsNullOrEmpty(useyear))
            {
                sb.AppendFormat(@" and Datework = '{0}'", useyear);
            }
            if (!string.IsNullOrEmpty(isbf))
            {
                sb.AppendFormat(" and Machineplatform like '%{0}%'", isbf);
            }
            sb.AppendFormat(")");
            DataTable dt = Repository().FindTableBySql(sb.ToString());
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 得到实时数量和合格数量
        /// </summary>
        /// <param name="keywords">工号</param>
        /// <param name="useyear">日期</param>
        /// <param name="isbf">机台</param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPMCDataTo(string dateWork, string isbf, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
select a.*
,( select count(*) from MFG_ProductInfo where dateTime >=(case when a.Shift='C' then DATEADD(DAY,1,'{0}')+' '+f.Starttime else  '{0} '+f.Starttime end) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek))*isnull(REPLACE(a.zz,'&nbsp;','1'),1) sssl,

			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
             (
						  select COUNT(*)
 from[dbo].[MFG_ProductInfo] where jobNum=a.HCodek and  dateTime >= '{0} '+f.Starttime
 and dateTime <= '{0} '+f.Endtime
 ) bhgsl,

			 '0' as aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1     and Datework = '{0}' ", dateWork);

            if (!string.IsNullOrEmpty(isbf))
            {
                sb.AppendFormat(" and Machineplatform like '%{0}%'", isbf);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }



        public DataTable HJGetPMCData(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"	select * from Base_SN号  ");

            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" where (料盘号 like '%{0}%' or SN号 like '%{0}%')", keywords);
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public void SBBHSZ(string jm, string gdh)
        {
            string gcs = "";
            string cplx = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}' order by 计划日期 desc", gdh);
            DataTable cpdt = DataFactory.Database().FindTableBySql(cplx);
            string sqls1 = string.Format(" select * from Base_量产订单设备GY");
            DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);

            string gysql = string.Format(@"   select (select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device] s  where s.device=a.device) sbbh,(select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device] s  where s.device=a.device) sbmc  ,
 * from [10.2.50.27].[MYOA].[dbo].T_Me_ProcessingData a where marks=1  and mecode='{0}' and gdh='{1}' and menum <>'5' order by menum asc ", jm, gdh);

            DataTable gydt = DataFactory.Database().FindTableBySql(gysql);
            if (gydt.Rows.Count > 0)
            {
                for (int i = 0; i < gydt.Rows.Count; i++)
                {
                    if (cpdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        if (i == 0)
                        {
                            DataFactory.Database().FindTableBySql(string.Format(@"

insert into Base_量产订单设备GY values('10','','','10','1')
insert into Base_量产订单设备GY values('20','','','10','2')
insert into Base_量产订单设备GY values('30','','','10','3')
insert into Base_量产订单设备GY values('40','','','10','4')
insert into Base_量产订单设备GY values('50','','','10','5')
insert into Base_量产订单设备GY values('60','','','10','6')
insert into Base_量产订单设备GY values('70','','','10','7')"));
                        }

                        switch (gydt.Rows[i]["MeNum"].ToString())
                        {

                            case "10":
                                gcs = "1";
                                break;
                            case "20":
                                gcs = "2";
                                break;
                            case "30":
                                gcs = "3";
                                break;
                            case "40":
                                gcs = "4";
                                break;
                            case "50":
                                gcs = "5";
                                break;
                            case "60":
                                gcs = "6";
                                break;
                            case "70":
                                gcs = "7";
                                break;
                            default:
                                gcs = "0";
                                break;
                        }
                    }
                    else
                    {
                        switch (gydt.Rows[i]["MeNum"].ToString())
                        {
                            case "5":
                                gcs = "1";
                                break;
                            case "10":
                                gcs = "2";
                                break;
                            case "20":
                                gcs = "3";
                                break;
                            case "30":
                                gcs = "4";
                                break;
                            case "40":
                                gcs = "5";
                                break;
                            case "50":
                                gcs = "6";
                                break;
                            case "60":
                                gcs = "7";
                                break;
                            default:

                                break;
                        }
                        if (i == 0)
                        {
                            DataFactory.Database().FindTableBySql(string.Format(@"
delete from Base_量产订单设备GY
insert into Base_量产订单设备GY values('5','','','10','1')
insert into Base_量产订单设备GY values('10','','','10','2')
insert into Base_量产订单设备GY values('20','','','10','3')
insert into Base_量产订单设备GY values('30','','','10','4')
insert into Base_量产订单设备GY values('40','','','10','5')
insert into Base_量产订单设备GY values('50','','','10','6')
insert into Base_量产订单设备GY values('60','','','10','7')"));
                        }

                    }
                    if (gcs != "0")
                    {
                        DataFactory.Database().FindTableBySql(string.Format(@" update Base_量产订单设备GY set sbmc='{0}',sbbh='{1}',xzb='{3}' where gx ='{2}'", gydt.Rows[i]["sbmc"].ToString(), gydt.Rows[i]["sbbh"].ToString(), gydt.Rows[i]["MeNum"].ToString(), gcs));
                    }

                }
            }
        }
        public string LxBind(string dqgx, string qzgx, string gdh)
        {
            string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", gdh);
            DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);
            if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
            {
                switch (dqgx)
                {
                    case "10":
                        qzgx = "5";
                        break;
                    case "20":
                        qzgx = "10";
                        break;
                    case "50":
                        qzgx = "20";
                        break;
                    case "60":
                        qzgx = "50";
                        break;
                    case "70":
                        qzgx = "60";
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (dqgx)
                {
                    case "20":
                        qzgx = "5";
                        break;
                    case "30":
                        qzgx = "20";
                        break;
                    case "40":

                        if (CWdt.Rows[0]["产品类型"].ToString() == "ZJCW")
                        {
                            qzgx = "20";
                        }
                        else
                        {
                            qzgx = "30";
                        }
                        break;
                    case "50":
                        qzgx = "40";
                        break;
                    default:
                        break;
                }
            }


            return qzgx;
        }
        public DataTable ISGetPMCDataTo(string jm, string gdh, ref JqGridParam jqgridparam)
        {
            //      DataFactory.Database().FindTableBySql(sql);
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"    select *,(select top 1 devicedesc from  [10.2.50.27].MYOA.dbo.T_Me_Device  where a.sbbh=sbbh and sbbh <> '') sbs from PMC_SBLX a  where 1=1  ");

            if (!string.IsNullOrEmpty(jm) && !string.IsNullOrEmpty(gdh))
            {
                DataFactory.Database().FindTableBySql(string.Format(@" delete from PMC_SBLX where iteamnum='{0}' and gdh='{1}'", jm, gdh));
                sb.AppendFormat(" and iteamnum='{0}' and gdh='{1}'", jm, gdh);
                string sqlZz = "";

                SBBHSZ(jm, gdh);
                string sqls1 = string.Format(" select * from Base_量产订单设备GY");
                DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
                string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", gdh);
                DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);
                for (int u = 0; u < dtg.Rows.Count; u++)
                {
                    bool types = true;
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        if (dtg.Rows[u]["gx"].ToString() == "50")
                        {
                            types = false;
                        }

                    }
                    if (types && (dtg.Rows[u]["gx"].ToString() == "4" || dtg.Rows[u]["gx"].ToString() == "5" || dtg.Rows[u]["gx"].ToString() == "50" || dtg.Rows[u]["gx"].ToString() == "10"))
                    {
                        string gxs = dtg.Rows[u]["gx"].ToString();
                        if (dtg.Rows[u]["gx"].ToString() == "50")
                        {
                            gxs = "40";
                        }
                        if (dtg.Rows[u]["gx"].ToString() == "5")
                        {
                            gxs = "4";
                        }
                        if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                        {


                            if (dtg.Rows[u]["gx"].ToString() == "10")
                            {
                                gxs = "5";
                            }
                        }
                        else
                        {
                            if (dtg.Rows[u]["gx"].ToString() == "5")
                            {
                                gxs = "4";
                            }
                        }
                        sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) ce from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", jm, gdh, dtg.Rows[u]["gx"].ToString(), gxs);
                        DataTable cesl = DataFactory.Database().FindTableBySql(sqlZz);
                        string rks = string.Format(@"select isnull( sum(进出数量),0) as sl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'", jm, gdh, dtg.Rows[u]["gx"].ToString());
                        DataTable dtrk = DataFactory.Database().FindTableBySql(rks);
                        DataFactory.Database().FindTableBySql(string.Format("insert into PMC_SBLX values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", jm, gdh, dtrk.Rows[0]["sl"].ToString(), "入库", "", dtg.Rows[u]["gx"].ToString(), cesl.Rows[0]["sl"].ToString()));
                        string cks = string.Format(@"select  isnull( sum(进出数量),0) sl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}'  and 登记类型='出'", jm, gdh, gxs);
                        DataTable dtck = DataFactory.Database().FindTableBySql(cks);
                        DataFactory.Database().FindTableBySql(string.Format("insert into PMC_SBLX values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", jm, gdh, dtck.Rows[0]["sl"].ToString(), "出库", "", gxs, cesl.Rows[0]["sl"].ToString()));
                    }
                    else
                    {
                        string dqgx = dtg.Rows[u]["gx"].ToString();
                        string qzgx = "";
                        qzgx = LxBind(dqgx, qzgx, CWdt.Rows[0]["工单号"].ToString());
                        sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) ce from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select top 1  (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0) sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", jm, qzgx, gdh, dtg.Rows[u]["sbbh"].ToString(), dqgx);
                        DataTable cesl = DataFactory.Database().FindTableBySql(sqlZz);
                        string sqlr = string.Format(@" select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}' and 设备编号='{3}' ", jm, gdh, dqgx, dtg.Rows[u]["sbbh"].ToString());
                        DataTable dtcs = DataFactory.Database().FindTableBySql(sqlr);
                        DataFactory.Database().FindTableBySql(string.Format("insert into PMC_SBLX values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", jm, gdh, dtcs.Rows[0]["mpsl"].ToString(), "入库", dtg.Rows[u]["sbbh"].ToString(), dqgx, cesl.Rows[0]["sl"].ToString()));

                        string sqls = string.Format(@"select  isnull( sum(进出数量),0) sl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}' ", jm, qzgx, gdh, dtg.Rows[u]["sbbh"].ToString());
                        DataTable dtck = DataFactory.Database().FindTableBySql(sqls);
                        DataFactory.Database().FindTableBySql(string.Format("insert into PMC_SBLX values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", jm, gdh, dtck.Rows[0]["sl"].ToString(), "出库", dtg.Rows[u]["sbbh"].ToString(), qzgx, cesl.Rows[0]["sl"].ToString()));
                    }

                }


            }
            else
            {
                sb.AppendFormat(" and iteamnum='{0}'", jm);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public int SetSalerData(PMC_WIP进出IC卡 bs)
        {
            return 1;
        }

        public int SaveRowData(string id, string d2)
        {
            if (string.IsNullOrEmpty(d2))
            {
                return 0;
            }

            StringBuilder sb = new StringBuilder() { };
            sb.Append(@"update PMC_WIP进出IC卡 set ickh='' where ickh='" + d2 + "'");
            DataFactory.Database().ExecuteBySql(sb);
            sb.Clear();
            sb.Append(@"update PMC_WIP进出IC卡 set ickh='" + d2 + "' where ID='" + id + "'");
            return DataFactory.Database().ExecuteBySql(sb);
        }
        public DataTable GetPageList(string KeyValue, string ys, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append("select * from PMC_WIP进出IC卡 where 登记记录id='" + KeyValue + "'");
            DataTable dt = DataFactory.Database().FindTableBySql(strSql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string sql = string.Format(@" update PMC_WIP进出登记记录 set 颜色='{0}' where 料盘号='{1}'", ys, dt.Rows[i]["dbdlph"].ToString());
                    DataFactory.Database().FindTableBySql(sql);
                }
            }
            if (!DataHelper.IsExistRows(dt))
            {
                string mmSQL = @"select s.*,t.进出数量 from PMC_WIP进出登记记录 t
inner join PMC_WIP生产计划 s on s.生产计划ID = t.生产计划ID
where t.登记记录ID = '" + KeyValue + "'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                if (DataHelper.IsExistRows(mmDT))
                {
                    foreach (DataRow mmDR in mmDT.Rows)
                    {
                        string mm产品型号 = mmDR["产品型号"].ToString();
                        string mm工单号 = mmDR["工单号"].ToString();
                        int mm进出数量 = System.Math.Abs(int.Parse(mmDR["进出数量"].ToString()));
                        int mm标签个数 = 1;//留五个备用流转标签
                        string sqlmp = string.Format(@"select 每盘数量 from PMC_WIP生产计划 where 工单号='{0}' and 工序='5'", mm工单号);
                        DataTable mmMP = DataFactory.Database().FindTableBySql(sqlmp);
                        int mm盘数量 = 0;
                        if (DataHelper.IsExistRows(mmMP))
                        {
                            mm盘数量 = System.Math.Abs(int.Parse(mmMP.Rows[0][0].ToString()));
                        }
                        else
                        {
                            mm盘数量 = 42;
                        }

                        if (mm进出数量 > mm盘数量)
                        {
                            mm标签个数 = (mm进出数量 % mm盘数量 == 0 ? mm进出数量 / mm盘数量 : mm进出数量 / mm盘数量 + 1);
                        }

                        string mm标签字符 = "";
                        Dictionary<int[], string> dic_int = new Dictionary<int[], string>();//每一次新的空Excel时候，new 一个字典
                        string mmNumberVarchar = "";
                        StringBuilder str = new StringBuilder();
                        string mmSQLT = string.Format(@"select top 1 dbdlph from PMC_WIP进出IC卡 where dbdlph like '%{0}%'
	 and dbdlph < '{0}*990'
	 order by dbdlph desc", mm产品型号 + "*" + mm工单号);
                        DataTable mmDTt = DataFactory.Database().FindTableBySql(mmSQLT);
                        int max = 1;
                        if (DataHelper.IsExistRows(mmDTt))
                        {
                            max = Convert.ToInt32(mmDTt.Rows[0][0].ToString().Split('*')[2]) + 1;
                        }
                        for (int i = max; i <= mm标签个数 + max - 1; i++)
                        {
                            if (i.ToString().Length == 1)
                            {
                                mmNumberVarchar = "00" + i.ToString();
                            }
                            else if (i.ToString().Length == 2)
                            {
                                mmNumberVarchar = "0" + i.ToString();
                            }
                            else
                            {
                                mmNumberVarchar = i.ToString();
                            }
                            mm标签字符 = mm产品型号 + "*" + mm工单号 + "*" + mmNumberVarchar;
                            str.Append(@" insert into PMC_WIP进出IC卡(id,登记记录id,dbdlph,ickh,createdate,createuserid,createusername) ");
                            str.AppendFormat(@" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", CommonHelper.GetGuid, KeyValue, mm标签字符, "", DateTime.Now, UserId, UserName);
                        }
                        //for (int i = 990; i <= 999; i++)
                        //{
                        //    mm标签字符 = mm产品型号 + "*" + mm工单号 + "*" + i;
                        //    str.Append(@" insert into PMC_WIP进出IC卡(id,登记记录id,dbdlph,ickh,createdate,createuserid,createusername) ");
                        //    str.AppendFormat(@" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", CommonHelper.GetGuid, KeyValue, mm标签字符, "", DateTime.Now, UserId, UserName);
                        //}
                        DataFactory.Database().ExecuteBySql(str);
                    }
                }
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListTo(string KeyValue, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append("select * from PMC_WIP进出IC卡 where 登记记录id='" + KeyValue + "'");
            DataTable dt = DataFactory.Database().FindTableBySql(strSql.ToString());
            if (!DataHelper.IsExistRows(dt))
            {
                string mmSQL = @"select * from PMC_WIP生产计划  where 生产计划ID='" + KeyValue + "'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);


                string mm标签字符 = "";
                Dictionary<int[], string> dic_int = new Dictionary<int[], string>();//每一次新的空Excel时候，new 一个字典
                string mm产品型号 = "";
                string mm工单号 = "";
                if (mmDT.Rows.Count > 0)
                {
                    mm产品型号 = mmDT.Rows[0]["产品型号"].ToString();
                    mm工单号 = mmDT.Rows[0]["工单号"].ToString();
                }
                StringBuilder str = new StringBuilder();
                for (int i = 990; i <= 999; i++)
                {
                    mm标签字符 = mm产品型号 + "*" + mm工单号 + "*" + i;
                    str.Append(@" insert into PMC_WIP进出IC卡(id,登记记录id,dbdlph,ickh,createdate,createuserid,createusername) ");
                    str.AppendFormat(@" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", CommonHelper.GetGuid, KeyValue, mm标签字符, "", DateTime.Now, UserId, UserName);
                }
                DataFactory.Database().ExecuteBySql(str);
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageList04(string KeyValue, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append("select * from PMC_WIP进出IC卡 where 登记记录id='" + KeyValue + "'");
            DataTable dt = DataFactory.Database().FindTableBySql(strSql.ToString());
            if (!DataHelper.IsExistRows(dt))
            {
                string mmSQL = @"select * from  PMC_WIP生产计划 s where 生产计划ID = '" + KeyValue + "'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                if (DataHelper.IsExistRows(mmDT))
                {
                    foreach (DataRow mmDR in mmDT.Rows)
                    {
                        string mm产品型号 = mmDR["产品型号"].ToString();
                        string mm工单号 = mmDR["工单号"].ToString();
                        int mm进出数量 = System.Math.Abs(int.Parse(mmDR["工单总量"].ToString()));
                        int mm标签个数 = 1;//留五个备用流转标签
                        int mm盘数量 = 500;
                        if (mm进出数量 > mm盘数量)
                        {
                            mm标签个数 = (mm进出数量 % mm盘数量 == 0 ? mm进出数量 / mm盘数量 : mm进出数量 / mm盘数量 + 1);
                        }

                        string mm标签字符 = "";
                        Dictionary<int[], string> dic_int = new Dictionary<int[], string>();//每一次新的空Excel时候，new 一个字典
                        string mmNumberVarchar = "";
                        StringBuilder str = new StringBuilder();
                        string mmSQLT = string.Format(@"select top 1 dbdlph from PMC_WIP进出IC卡 where dbdlph like '%{0}%'
	 and dbdlph < '{0}*990'
	 order by dbdlph desc", mm产品型号 + "*" + mm工单号);
                        DataTable mmDTt = DataFactory.Database().FindTableBySql(mmSQLT);
                        int max = 1;
                        if (DataHelper.IsExistRows(mmDTt))
                        {
                            max = Convert.ToInt32(mmDTt.Rows[0][0].ToString().Split('*')[2]) + 1;
                        }
                        for (int i = max; i <= mm标签个数 + max; i++)
                        {
                            if (i.ToString().Length == 1)
                            {
                                mmNumberVarchar = "00" + i.ToString();
                            }
                            else if (i.ToString().Length == 2)
                            {
                                mmNumberVarchar = "0" + i.ToString();
                            }
                            else
                            {
                                mmNumberVarchar = i.ToString();
                            }
                            mm标签字符 = mm产品型号 + "*" + mm工单号 + "*" + mmNumberVarchar;
                            str.Append(@" insert into PMC_WIP进出IC卡(id,登记记录id,dbdlph,ickh,createdate,createuserid,createusername) ");
                            str.AppendFormat(@" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", CommonHelper.GetGuid, KeyValue, mm标签字符, "", DateTime.Now, UserId, UserName);
                        }
                        for (int i = 990; i <= 999; i++)
                        {
                            mm标签字符 = mm产品型号 + "*" + mm工单号 + "*" + i;
                            str.Append(@" insert into PMC_WIP进出IC卡(id,登记记录id,dbdlph,ickh,createdate,createuserid,createusername) ");
                            str.AppendFormat(@" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", CommonHelper.GetGuid, KeyValue, mm标签字符, "", DateTime.Now, UserId, UserName);
                        }
                        DataFactory.Database().ExecuteBySql(str);
                    }
                }
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageList04To(string KeyValue, string val, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string sql = string.Format(@"select * from PMC_WIP进出IC卡 where 登记记录id='{0}'", KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sql);
            string isname = "";

            if (dts.Rows.Count > 0)
            {
                string text = "";

                if (val.Length == 1)
                {
                    text = "00" + val;
                }
                if (val.Length == 2)
                {
                    text = "0" + val;
                }
                if (val.Length == 3)
                {
                    text = val;
                }
                isname = dts.Rows[0]["dbdlph"].ToString().Split('*')[0] + "*" + dts.Rows[0]["dbdlph"].ToString().Split('*')[1] + "*" + text;
            }
            if (val == "")
            {
                strSql.Append("select * from PMC_WIP进出IC卡 where 登记记录id='" + KeyValue + "'");
            }
            else
            {
                strSql.Append("select * from PMC_WIP进出IC卡 where dbdlph='" + isname + "'");
            }

            DataTable dt = DataFactory.Database().FindTableBySql(strSql.ToString());
            if (dt.Rows.Count == 0)
            {
                StringBuilder str = new StringBuilder();
                str.Append(@" insert into PMC_WIP进出IC卡(id,登记记录id,dbdlph,ickh,createdate,createuserid,createusername) ");
                str.AppendFormat(@" values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", CommonHelper.GetGuid, KeyValue, isname, "", DateTime.Now, UserId, UserName);
                DataFactory.Database().FindTableBySql(str.ToString());
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable HSGetPMCData(string type, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" select * from HS_系统主表 where 1=1  ");

            if (!string.IsNullOrEmpty(type))
            {
                sb.AppendFormat(" and ( jm like '%{0}%' or gdh like '%{0}%')", type);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable SJSPMCData(string type, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select (case when InState='1' then '在库' else '已借出' end ) state,* from [10.2.50.27].MYOA.dbo.T_Crib_Tool where ToolCode like '%{0}%' and Marks='1' ", type);


            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
