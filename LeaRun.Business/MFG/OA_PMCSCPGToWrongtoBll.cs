using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Business.MFG
{
    public class OA_PMCSCPGToWrongtoBll : RepositoryFactory<OA_PMCSCPGToWrongto>
    {


        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select pr.id,pr.wrong as 错误类型 ,pr.starttime as 开始时间,pr.stoptime  as 结束时间,  '' as 耗时,     pr.state  as 状态 ,pr.clbz as 备注,pr.savetime  as 处理时间,pr. worker as 机台号,
pm.devicedesc as 机台名称 from  OA_PMCSCPGToWrongto  pr
inner join [10.2.50.27].[MYOA].[dbo].[T_Me_Device] pm on pm.sbbh = pr.worker
  where pr. worker<>'' ORDER BY  开始时间 desc");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND savetime = '{0}'", keywords);
            }
            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());

            foreach (DataRow dr in List.Rows)
            {
                if (dr["开始时间"].ToString() != "" && dr["结束时间"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["开始时间"].ToString());
                    DateTime t2 = DateTime.Parse(dr["结束时间"].ToString());
                    TimeSpan t3 = t2.Subtract(t1);
                    string time = t3.TotalMinutes.ToString("0.00");
                    dr["耗时"] = time;


                }


            }


            return List;
        }


        public DataTable GetPageListSt(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select pr.id,pr.wrong as 错误类型 ,pr.starttime as 开始时间,pr.stoptime  as 结束时间,  '' as 耗时,     pr.state  as 状态 ,pr.clbz as 备注,pr.savetime  as 处理时间,pr. worker as 机台号,
pm.devicedesc as 机台名称,'' gdh,'' jm,'' sbr, ''xcr,'' lph from  OA_PMCSCPGToWrongto  pr
inner join [10.2.50.27].[MYOA].[dbo].[T_Me_Device] pm on pm.sbbh = pr.worker
  where pr. worker<>''  and pr.wrong='调机调试' ORDER BY  开始时间 desc");
            //if (!string.IsNullOrEmpty(keywords))
            //{
            //    sb.AppendFormat(" AND CONVERT(varchar(100), starttime, 20) = '{0}'", keywords);
            //}
            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());

            foreach (DataRow dr in List.Rows)
            {
                if (dr["开始时间"].ToString() != "" && dr["结束时间"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["开始时间"].ToString());
                    DateTime t2 = DateTime.Parse(dr["结束时间"].ToString());
                    TimeSpan t3 = t2.Subtract(t1);
                    string time = t3.TotalMinutes.ToString("0.00");
                    dr["耗时"] = time;
                    string ert = string.Format(@"select top 1 工单号,产品型号,料盘号,经手人,登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 设备编号='{1}'
			and 登记时间<='{0}' order by 登记时间 desc", dr["结束时间"].ToString(), dr["机台号"].ToString());
                    DataTable sdts = DataFactory.Database().FindTableBySql(ert);
                    dr["xcr"] = sdts.Rows[0]["经手人"].ToString();
                }
                string tsql = string.Format(@"select top 1 工单号,产品型号,料盘号,经手人,登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 设备编号='{1}'
			and 登记时间<='{0}' order by 登记时间 desc", dr["开始时间"].ToString(), dr["机台号"].ToString());
                DataTable dts = DataFactory.Database().FindTableBySql(tsql);
                dr["gdh"] = dts.Rows[0]["工单号"].ToString();
                dr["jm"] = dts.Rows[0]["产品型号"].ToString();
               dr["lph"] = dts.Rows[0]["料盘号"].ToString();
                dr["sbr"] = dts.Rows[0]["经手人"].ToString();
            }


            return List;
        }
    }


}
