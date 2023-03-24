using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using LeaRun.WebApp.Classes;
using System.Text;
using LeaRun.Repository;
using NPOI.Util;
using System.Collections;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class SBkaController : Controller
    {
        //
        // GET: /OA/SBka/

        public ActionResult SBIndex()
        {
            return View();
        }

        public ActionResult bindLegendJson()
        {
            string mmSQL = "  select wrong from OA_PMCSCPGToWrongto where wrong <> ''    group by wrong order by wrong";
            DataTable mmDT_故障 = DataFactory.Database().FindTableBySql(mmSQL);
            StringBuilder sb_故障 = new StringBuilder();
            sb_故障.Append("[");
            for (int i = 0; i < mmDT_故障.Rows.Count; i++)
            {
                sb_故障.Append("\"" + mmDT_故障.Rows[i]["wrong"].ToString() + "\"");
                if (i < mmDT_故障.Rows.Count - 1)
                {
                    sb_故障.Append(",");
                }
            }
            sb_故障.Append("]");

            return Content(sb_故障.ToString());
        }



        private string DateDiff(string DateTime1, string DateTime2)
        {
            string sss = "";
            //DateTime ts1 = DateTime.Parse(DateTime1);
            //DateTime ts2 = DateTime.Parse(DateTime2);

            DateTime ts1 = DateTime.Parse("2020/5/14 8:30:00");
            DateTime ts2 = DateTime.Parse("2020/5/14 7:30:00");

            try
            {

                int compNum = DateTime.Compare(ts1, ts2);
                if (compNum < 0)
                {

                    DateTime d1 = ts1;
                    DateTime d2 = ts2.AddDays(1);
                    TimeSpan d3 = d2.Subtract(d1);
                    sss = d3.Minutes.ToString();
                }
                else
                {

                    TimeSpan d3 = ts2.Subtract(ts1);
                    sss = d3.Minutes.ToString();
                }
            }
            catch
            {
            }
            return sss;
        }



        public ActionResult bind_提示框(string s_机台, string s_wrong, string starttime, string stoptime)
        {



            string mmSQL = @"select * from (
select (select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh=worker)  Devicename ,wrong, starttime,name, clbz feedback,stoptime ,ABS(DATEDIFF(MINUTE,starttime,stoptime) ) as time    from OA_PMCSCPGToWrongto pw  
) s   where wrong <> ''   ";
            if (!string.IsNullOrEmpty(starttime))
            {
                mmSQL = string.Format(mmSQL + "and   starttime>='{0}'  ", starttime);
            }
            if (!string.IsNullOrEmpty(stoptime))
            {
                mmSQL = string.Format(mmSQL + "and   stoptime<='{0}' ", stoptime);
            }


            if (!string.IsNullOrEmpty(s_机台))
            {
                mmSQL = string.Format(mmSQL + "and   Devicename='{0}'", s_机台);
            }


            if (!string.IsNullOrEmpty(s_wrong))
            {
                mmSQL = string.Format(mmSQL + "and   wrong='{0}' ", s_wrong);
            }
            string tsql = "";
            if (!string.IsNullOrEmpty(starttime))
            {
                tsql += " and lasttime>'" + starttime + "'";
            }

            if (!string.IsNullOrEmpty(stoptime))
            {
                tsql += " and stoptime>'" + stoptime + "'";
            }
            mmSQL += string.Format(@"union 

	 select Devicename,wrong,'','','','',times from (
	 select (select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device] where sbbh=a.device ) Devicename,'正常时间' wrong, 
	 SUM(DATEDIFF(MINUTE,lasttime,stoptime)) as times  from OA_DeviceUserInfo a where 1=1 {0}
	 group by device
	 ) t where     Devicename='{1}'", tsql,s_机台);
            

            DataTable mmDT_提示框 = DataFactory.Database().FindTableBySql(mmSQL);
            mmDT_提示框.Columns.Add("分钟");

            StringBuilder sb_提示框 = new StringBuilder();
            //sb_提示框.Append("<br/> ");



            for (int i = 0; i < mmDT_提示框.Rows.Count; i++)
            {
                if (i > 0)
                {
                    sb_提示框.Append("</br> ");

                }


                sb_提示框.Append("机台：" + "\"" + mmDT_提示框.Rows[i]["Devicename"].ToString() + "\"" + "  ");
                sb_提示框.Append("问题：" + "\"" + mmDT_提示框.Rows[i]["wrong"].ToString() + "\"");
                sb_提示框.Append("开始时间：" + "\"" + mmDT_提示框.Rows[i]["starttime"].ToString() + "\"" + "  ");
                sb_提示框.Append("结束时间：" + "\"" + mmDT_提示框.Rows[i]["stoptime"].ToString() + "\"" + "  ");
                sb_提示框.Append("员工：" + "\"" + mmDT_提示框.Rows[i]["name"].ToString() + "\"" + "  ");
                sb_提示框.Append("耗时/min：" + "\"" + mmDT_提示框.Rows[i]["time"].ToString() + "\"" + "  ");

                sb_提示框.Append("备注：" + "\"" + mmDT_提示框.Rows[i]["feedback"].ToString() + "\"" + "  ");
                if (i < mmDT_提示框.Rows.Count - 1)
                {
                    sb_提示框.Append(",");
                }
            }
            //sb_提示框.Append("/span");
            //sb_提示框.Append("br/");

            return Content(sb_提示框.ToString());
        }

        public ActionResult bindSeriesJson(string starttime, string stoptime)
        {
            DataTable dt_all = new DataTable();


            string mmSQL = string.Format(@"  select wrong from (
     select wrong,starttime from OA_PMCSCPGToWrongto   
	 union select '正常时间',CONVERT(varchar(100), GETDATE(), 20)) t  where wrong <> ''  ");
            if (!string.IsNullOrEmpty(starttime))
            {
                mmSQL = string.Format(mmSQL + "and   starttime>='{0}'  ", starttime);
            }
            if (!string.IsNullOrEmpty(stoptime))
            {
                mmSQL = string.Format(mmSQL + "and   stoptime<='{0}' ", stoptime);
            }
            mmSQL = mmSQL + "group by wrong order by wrong";




            DataTable mmDT_故障 = DataFactory.Database().FindTableBySql(mmSQL);
            StringBuilder sb_数据 = new StringBuilder();
            sb_数据.Append("[");
            for (int i = 0; i < mmDT_故障.Rows.Count; i++)
            {
                sb_数据.Append("\"" + mmDT_故障.Rows[i]["wrong"].ToString() + "\"");
                if (i < mmDT_故障.Rows.Count - 1)
                {
                    sb_数据.Append(",");
                }
            }
            sb_数据.Append("]");
            sb_数据.Append("~");


            mmSQL = "";
            //list.Add(sb_故障.ToString());
            mmSQL = @"select distinct (select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh=worker) sb   from OA_PMCSCPGToWrongto a where 1=1 ";



            if (!string.IsNullOrEmpty(starttime))
            {
                mmSQL = string.Format(mmSQL + "and   a.starttime>='{0}'  ", starttime);
            }
            if (!string.IsNullOrEmpty(stoptime))
            {
                mmSQL = string.Format(mmSQL + "and   a.stoptime<='{0}' ", stoptime);
            }
            //  mmSQL = mmSQL + "order by worker";





            DataTable mmDT_机台 = DataFactory.Database().FindTableBySql(mmSQL);
            //StringBuilder sb_机台 = new StringBuilder();
            sb_数据.Append("[");
            for (int i = 0; i < mmDT_机台.Rows.Count; i++)
            {
                sb_数据.Append("\"" + mmDT_机台.Rows[i]["sb"].ToString() + "\"");
                if (i < mmDT_机台.Rows.Count - 1)
                {
                    sb_数据.Append(",");
                }
            }
            sb_数据.Append("]");
            sb_数据.Append("~");


            mmSQL = "";
            //list.Add(sb_机台.ToString());
            string sjsql = "";
            if (!string.IsNullOrEmpty(starttime))
            {
                sjsql = string.Format(@" and   pw.starttime>='{0}'", starttime);
            }
            if (!string.IsNullOrEmpty(starttime))
            {
                sjsql += string.Format(@" and   pw.stoptime>='{0}'", stoptime);
            }

            string tds = "";
            if (!string.IsNullOrEmpty(starttime))
            {
                tds = string.Format(@" and   lasttime>='{0}'", starttime);
            }
            if (!string.IsNullOrEmpty(starttime))
            {
                tds += string.Format(@" and   stoptime>='{0}'", stoptime);
            }
            mmSQL = string.Format(@" select Devicename,wrong,times from (
	 select  (select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh=worker)  Devicename,pw.wrong, 
	 SUM(DATEDIFF(MINUTE,pw.starttime,pw.stoptime)) as times from OA_PMCSCPGToWrongto pw  where pw.wrong<>''{0}
	 group by worker,pw.wrong  ) s

	 union
	 select Devicename,wrong,times from (
	 select (select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device] where sbbh=a.device ) Devicename,'正常时间' wrong, 
	 SUM(DATEDIFF(MINUTE,lasttime,stoptime)) as times  from OA_DeviceUserInfo a where 1=1 {1}
	 group by device
	 ) t ", sjsql, tds);



            //if (!string.IsNullOrEmpty(starttime))
            //{
            //    mmSQL = string.Format(mmSQL + "and   pw.starttime>='{0}'  ", starttime);
            //}
            //if (!string.IsNullOrEmpty(stoptime))
            //{
            //    mmSQL = string.Format(mmSQL + "and   pw.stoptime<='{0}' ", stoptime);
            //}
            //mmSQL = mmSQL + "group by worker,pw.wrong  order by worker,wrong";








            DataTable mmDT_数据 = DataFactory.Database().FindTableBySql(mmSQL);
            //StringBuilder sb_数据 = new StringBuilder();
            sb_数据.Append("[");
            for (int i = 0; i < mmDT_故障.Rows.Count; i++)
            {
                sb_数据.Append("{");
                sb_数据.Append("\"name\":\"" + mmDT_故障.Rows[i]["wrong"].ToString() + "\"");
                sb_数据.Append(",");
                sb_数据.Append("\"type\":\"bar\"");
                sb_数据.Append(",");
                sb_数据.Append("\"stack\":\"总量\"");
                sb_数据.Append(",");
                sb_数据.Append("\"label\":{\"show\":true,\"position\":\"insideRight\"}");
                sb_数据.Append(",");
                sb_数据.Append("\"data\":");
                sb_数据.Append("[");
                for (int j = 0; j < mmDT_机台.Rows.Count; j++)
                {
                    DataRow[] mmDR = mmDT_数据.Select(" Devicename = '" + mmDT_机台.Rows[j]["sb"].ToString() + "' and wrong = '" + mmDT_故障.Rows[i]["wrong"].ToString() + "'");
                    int times = 0;
                    if (mmDR.Length > 0)
                    {
                        if (mmDR[0]["times"].ToString() != "")
                        {
                            times = Math.Abs(Convert.ToInt32(mmDR[0]["times"]));
                        }


                    }
                    sb_数据.Append(times);
                    if (j < mmDT_机台.Rows.Count - 1)
                    {
                        sb_数据.Append(",");
                    }
                }
                sb_数据.Append("]");
                sb_数据.Append("}");
                if (i < mmDT_故障.Rows.Count - 1)
                {
                    sb_数据.Append(",");
                }
            }
            sb_数据.Append("]");
            //list.Add(sb_数据.ToString());
            return Content(sb_数据.ToString());
        }








    }
}
