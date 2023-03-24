using LeaRun.Business;
using LeaRun.Business.MFG;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    public class SBstateController : PublicController<设备状态>
    {
        //
        // GET: /MFG/SBstate/

        public ActionResult StateIndex()
        {
            return View();
        }

        public ActionResult StatetwoIndex()
        {
            return View();
        }
        public ActionResult SBZT()
        {
            return View();
        }
        #region  一版本
        public static DataTable fun_工单号()
        {
            try
            {

                //                string year = DateTime.Now.ToShortDateString();
                //                string sql = string.Format(@"
                //select a.*,( select count(*) from MFG_ProductInfo where dateTime >=(
                //  select top 1 b.starttime from OA_PMCSCPGTo b 
                //  where b.mainid=a.id
                //  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
                //  and ( jobNum = a.ControlCode or jobNum=a.HCodek))*isnull(REPLACE(a.zz,'&nbsp;','1'),1) sssl,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,
                //			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
                //			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
                //         ( select count(*) from MFG_ProductInfo where dateTime >=(
                // select top 1 b.starttime from OA_PMCSCPGTo b 
                //  where b.mainid=a.id
                //  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
                //  and jobNum=a.HCodek) bhgsl,( (
                //						  select COUNT(*)
                // from[dbo].[MFG_ProductInfo] where ( jobNum = a.ControlCode or jobNum=a.HCodek) and  dateTime >='{0} '+f.Starttime
                // and dateTime <='{0} '+f.Endtime
                // ) /3600.0) hs,isnull(
                //			 (select sum(CONVERT(DECIMAL(5,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs,
                //( select count(*) from MFG_ProductInfo where dateTime >=(
                // select top 1 b.starttime from OA_PMCSCPGTo b 
                //  where b.mainid=a.id
                //  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
                //  and  jobNum = a.ControlCode ) aglls ,
                //            				totalNumber = 0
                //                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
                //            			 where 1=1     and Datework >= '{0}' and Datework<='{1}'    ", year, year);
                //                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                //                return dt;
                string sql = string.Format(@"   select * from MFG_SCLHSub where mainid =(select top 1 id  from MFG_SCLH  order by sarttime desc)");
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public ActionResult bindSeriesJson(string starttime, string stoptime)
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: pink;
                       width:25%;
                 height25px;

                       '";
            string thStyle222 = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: pink;
                       width:25%;
                 height:50px;

                       '";

            string thStyle1hui = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: LightSlateGray;
                        width:1%;'";

            // 
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                        font-size: 8px;
                        border-style: solid;
                        word-wrap:break-word;
                        word-break:break-all;
                        border-color: 666666;
                        width:75%;

                        '";
            string thStyle1 = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;
                        width:1%;'";
            string thStyle12 = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;
                        width:1%;'";

            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 5px;
                          font-size:20px;
                          color:#333333;
                          border-width: 1px;
                          width=100% ;
                          height =100% ;
                          border -color: #666666;
                          table-layout:fixed;
                          border-collapse: collapse;'";


            string sql = string.Format(@"select top 20 DeviceDesc,Sbbh,* from   [10.2.50.27].[MYOA].[dbo].[T_Me_Device] where marks=1 
	 and  Sbbh<>'' and  Sbbh<>'无' and px is not null order by px");
            DataTable dt_机台 = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            DataTable dt_工单号 = fun_工单号();


            sb.Append(" <div class=\"row\">");
            if (DataHelper.IsExistRows(dt_工单号))
            {

                string s_当天 = DateTime.Now.ToShortDateString();
                string s_nextday = DateTime.Now.AddDays(1).ToShortDateString();


                for (int i = 0; i < dt_机台.Rows.Count; i++)
                {
                    DataRow dr = dt_机台.Rows[i];
                    string s_异常 = "";

                    string s_wrong = string.Format(" select * from  OA_PMCSCPGToWrongto  where  worker='{0}'  and stoptime is null ", dr["Sbbh"].ToString());
                    DataTable dt_worng = DataFactory.Database().FindTableBySql(s_wrong);
                    //异常节点
                    if (dt_worng.Rows.Count > 0) { s_异常 = "异常"; }
                    else
                    { s_异常 = "正常"; }
                    string s_工单号 = "";
                    DataRow[] dr_gd = dt_工单号.Select(string.Format("scxap='{0}'", dr["DeviceDesc"].ToString()));
                    if (dr_gd.Length > 0)
                    {
                        int kk = 0;
                        foreach (DataRow dr_工单 in dr_gd)
                        {
                            if (kk < 2)
                            {
                                if (kk < 1)
                                {
                                    s_工单号 = s_工单号 + dr_工单["szdid"].ToString();
                                }
                                else
                                {
                                    s_工单号 = s_工单号 + "/" + dr_工单["szdid"].ToString();
                                }
                            }
                            else
                            {
                                s_工单号 = s_工单号 + "</br>" + dr_工单["szdid"].ToString();
                                kk = 0;
                            }
                            kk++;
                        }
                    }
                    else if (dr_gd.Length <= 0 && dt_worng.Rows.Count <= 0)
                    {
                        //无节点
                        s_异常 = "无";
                    }
                    if (i > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("</tr>");
                    }

                    sb.Append(" <div class=\"col-xs-2\"> ");
                    sb.AppendFormat("<table {0}        class=\"btn - toolbar\">", gridtableStyle);
                    sb.Append("<tr>");
                    sb.AppendFormat("<th {0}  >设备名称</th>", thStyle);
                    sb.AppendFormat("<td {0} >" + dr["DeviceDesc"].ToString() + "</td>", thStyleTo);
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.AppendFormat("<th {0} >编码</th>", thStyle);
                    sb.AppendFormat("<td {0} >" + dr["Sbbh"].ToString() + "</td>", thStyleTo);
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.AppendFormat("<th {0} >今日工单</th>", thStyle222);
                    sb.AppendFormat("<td {0} >" + s_工单号 + "</td>", thStyleTo);
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.AppendFormat("<th {0}  >设备状态</th>", thStyle);
                    if (s_异常.ToString() == "异常")
                    {
                        sb.AppendFormat("<td {0} ><span style='color:red'>{1}</td>", thStyle1, s_异常.ToString());
                    }
                    else if (s_异常.ToString() == "正常")
                    {
                        sb.AppendFormat("<td {0} ><span style='color:green'>{1}</td>", thStyle12, s_异常.ToString());
                    }
                    else
                    {
                        sb.AppendFormat("<td {0} ><span style='color:LightSlateGray'>{1}</td>", thStyle1hui, "");

                    }

                    sb.AppendFormat("</tr>");
                    sb.AppendFormat("</table>");
                    sb.Append(" </div> ");
                }
            }
            sb.Append(" </div> ");

            return Content(sb.ToString());
        }

        public ActionResult bindSeriesJsontwo(string starttime, string stoptime)
        {



            string thStyle1hui = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:#C0C0C0;
                        width:1%;'";
            // 
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                        font-size:23px;
                        font-weight: bold;
                     font-color= yellow;
                        border-style: solid;
                        word-wrap:break-word;
                        word-break:break-all;
                        border-color: 666666;
                        width=100%;

                        '";
            string thStyle1 = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;
                        width:1%;'";
            string thStyle12 = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #00FF00;
                        width:1%;'";

            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 10px;
                          font-size:20px;
                          color:#333333;
                          border-width: 1px;
                          width=100% ;
                          height =100% ;
                          border -color: #666666;
                          table-layout:fixed;
                          border-collapse: collapse;'";


            string sql = string.Format(@"select top 20 DeviceDesc,Sbbh,* from   [10.2.50.27].[MYOA].[dbo].[T_Me_Device] where marks=1 
	 and  Sbbh<>'' and  Sbbh<>'无' and px is not null order by px ");
            DataTable dt_机台 = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            DataTable dt_工单号 = fun_工单号();
            sb.Append(" <div class=\"row\">");

            string s_当天 = DateTime.Now.ToShortDateString();
            string s_nextday = DateTime.Now.AddDays(1).ToShortDateString();


            for (int i = 0; i < dt_机台.Rows.Count; i++)
            {
                DataRow dr = dt_机台.Rows[i];
                string s_异常 = "";
                //
                string s_wrong = string.Format(" select * from  OA_PMCSCPGToWrongto  where  worker='{0}'  and stoptime is null ", dr["Sbbh"].ToString());
                DataTable dt_worng = DataFactory.Database().FindTableBySql(s_wrong);
                //异常节点
                if (dt_worng.Rows.Count > 0) { s_异常 = "异常"; }
                else
                { s_异常 = "正常"; }

                DataRow[] dr_gd = dt_工单号.Select(string.Format("scxap='{0}'", dr["DeviceDesc"].ToString()));
                if (dr_gd.Length <= 0 && dt_worng.Rows.Count <= 0)
                {
                    s_异常 = "无";
                }

                if (i > 0)
                {
                    sb.Append("<tr>");
                    sb.Append("</tr>");
                }

                sb.Append(" <div class=\"col-xs-3\"> ");
                sb.AppendFormat("<table {0}        class=\"btn - toolbar\">", gridtableStyle);
                sb.Append("<tr>");
                //sb.AppendFormat("<th {0}  >设备名称</th>", thStyle);
                sb.AppendFormat("<th {0} >" + dr["DeviceDesc"].ToString() + "</th>", thStyleTo);
                sb.Append("</tr>");
                sb.Append("<tr>");
                //sb.AppendFormat("<th {0}  >设备状态</th>", thStyle);
                if (s_异常.ToString() == "异常")
                {
                    sb.AppendFormat("<th {0} ><span >{1}</th>", thStyle1, s_异常.ToString());
                }
                else if (s_异常.ToString() == "正常")
                {
                    sb.AppendFormat("<th {0} ><span >{1}</th>", thStyle12, s_异常.ToString());
                }
                else
                {
                    sb.AppendFormat("<th {0} ><span >{1}</th>", thStyle1hui, s_异常.ToString());

                }

                sb.AppendFormat("</tr>");
                sb.AppendFormat("</table>");
                sb.Append(" </div> ");
            }
            sb.Append(" </div> ");
            return Content(sb.ToString());
        }

        #endregion

        #region  二版本

        设备状态Bll bll = new 设备状态Bll();
        public ActionResult GridPageListJson(string keywords, string monitorType, JqGridParam jqgridparam)
        {
            try
            {
                //Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, monitorType, ref jqgridparam);
                var JsonData = new
                {
                    //total = jqgridparam.total,
                    //page = jqgridparam.page,
                    //records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }


        public ActionResult PingServerIp(string ipStr)
        {

            string sql = @"select * from  设备状态 ";
            DataTable dt_sbzt = DataFactory.Database().FindTableBySql(sql);
            DataTable dt_工单号 = fun_工单号();
            string s_当天 = DateTime.Now.ToShortDateString();
            string s_nextday = DateTime.Now.AddDays(1).ToShortDateString();
            for (int i = 0; i < dt_sbzt.Rows.Count; i++)
            {
                DataRow dr = dt_sbzt.Rows[i];

                string s_wrong = string.Format(" select * from  OA_PMCSCPGToWrongto  where  worker='{0}'  and stoptime is null ", dr["设备编码"].ToString());
                DataTable dt_worng = DataFactory.Database().FindTableBySql(s_wrong);
                if (dt_worng.Rows.Count > 0) { dr["PTColor"] = "red"; }
                else
                { dr["PTColor"] = "green"; }

                DataRow[] dr_gd = dt_工单号.Select(string.Format("Devicename='{0}'", dr["设备名称"].ToString()));
                if (dr_gd.Length <= 0 && dt_worng.Rows.Count <= 0)
                {
                    //无节点
                    dr["PTColor"] = "yellow";
                }
            }
            var JsonData = new
            {
                row = dt_sbzt
            };
            return Content(JsonData.ToJson());
        }
        #endregion


    }
}
