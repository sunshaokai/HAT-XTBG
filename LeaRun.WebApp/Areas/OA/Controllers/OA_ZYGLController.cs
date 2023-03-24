using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using LeaRun.DataAccess;
using LeaRun.Repository;
using LeaRun.Utilities.Base.Model;
using Newtonsoft.Json;
using System.Data.Common;
using System.Diagnostics;
using System.Text;


namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ZYGL[OA_ZYGL]控制器
    /// </summary>
    public class OA_ZYGLController : PublicController<OA_ZYGL>
    {
        OA_ZYGLBll oa_zyglbll = new OA_ZYGLBll();
        public ActionResult GridPageListJson(string starttime, string endtime, string classification, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_zyglbll.GetPageList(starttime, endtime, classification, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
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
        #region PMC工作看板
        public ActionResult ZYGLReportFormsView()
        {
            return View();
        }
        public ActionResult GetSCXViewEChartData(string keywordsyear,string keywordsmounth ,string keywordstype,string jichuang)
        {
            try
            {
                
                string sql = string.Format(@"select date,tqrate,aqrate,'line' as type from [dbo].[OA_ZYGL] where year(date) = {0} and  month(date)={1} and classification='{2}' order by date ", keywordsyear, keywordsmounth, keywordstype,DateTime.Now.Year.ToString(),DateTime.Now.Month.ToString());
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);
                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[2] { "目标合格率", "实际合格率" };
                if(ListData.Rows.Count<=0 && keywordsyear!=null && keywordsyear != "" && keywordsmounth != null && keywordsmounth != "")
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "该月没有数据，请核实！"  }.ToString());
                }
                for (int k = 0; k < fl.Length; k++)
                {
                   
                    for (int i = 0; i < ListData.Rows.Count; i++)
                    {
                        string sqe = string.Format(@"select * from [dbo].[OA_PMCSCPG] where  Datework = '{0}'and producttype='{1}' ORDER BY Name", ListData.Rows[i]["date"], keywordstype);
                        DataTable ListDatae = DataFactory.Database().FindTableBySql(sqe);
                        string schbStr = "";
                        int num = 1;
                        for (int j = 0; j < ListDatae.Rows.Count; j++)
                        {
                            
                            if (ListDatae.Rows[j]["feedback"].ToString() != null && ListDatae.Rows[j]["feedback"].ToString() != "&nbsp;")
                            {
                                if (j == 0)
                                {
                                    schbStr += ListDatae.Rows[j]["name"].ToString() +":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【"+ ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                }
                                else {
                                    if (ListDatae.Rows[j]["name"].ToString() == ListDatae.Rows[j - 1]["name"].ToString())
                                    {
                                        num++;
                                        //schbStr += ListDatae.Rows[j]["feedback"].ToString();
                                        schbStr += ""+num+"、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                       
                                    }
                                    else {
                                        num = 1;
                                        schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                        // schbStr += "销售单号：" + ListDatae.Rows[j]["Saleno"].ToString() + " 工单号：" + ListDatae.Rows[j]["Processingnumber"].ToString() + " 件码：" + ListDatae.Rows[j]["Partnumber"].ToString() + " 产品类型：" + ListDatae.Rows[j]["producttype"].ToString() + " 工序：" + "OP" + ListDatae.Rows[j]["Processname"].ToString() + " 班次：" + ListDatae.Rows[j]["Shift"].ToString() + " 员工：" + ListDatae.Rows[j]["name"].ToString() + "<br/>生产汇报：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                    }
                                }

                            }
                            else {
                                break;
                            }
                        }
                        EChartModel ecm = new EChartModel();
                        ecm.group = fl[0];
                        ecm.type = ListData.Rows[i]["type"].ToString();
                        ecm.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm.value = Convert.ToDecimal(ListData.Rows[i]["tqrate"].ToString());
                        ecm.otherA = "";
                        li.Add(ecm);

                        EChartModel ecm2 = new EChartModel();
                        ecm2.group = fl[1];
                        ecm2.type = ListData.Rows[i]["type"].ToString();
                        ecm2.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm2.value = Convert.ToDecimal(ListData.Rows[i]["aqrate"].ToString());
                        ecm2.otherA = schbStr;
                        li.Add(ecm2);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        public ActionResult GetSCXLViewEChartData(string keywordsyear, string keywordsmounth, string keywordstype, string jichuang)
        {
            try
            {
                string sql = string.Format(@"select date,tgpe,atpe,'line' as type from [dbo].[OA_ZYGL] where year(date) = {0} and  month(date)={1} and classification='{2}' order by date ", keywordsyear, keywordsmounth, keywordstype, DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString());
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);

                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[2] { "目标生产效率", "实际生产效率" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 0; i < ListData.Rows.Count; i++)
                    {
                        string sqe = string.Format(@"select * from [dbo].[OA_PMCSCPG] where  Datework = '{0}'and producttype='{1}' ORDER BY Name", ListData.Rows[i]["date"], keywordstype);
                        DataTable ListDatae = DataFactory.Database().FindTableBySql(sqe);
                        string schbStr = ""; int num = 1;
                        for (int j = 0; j < ListDatae.Rows.Count; j++)
                        {
                            if (ListDatae.Rows[j]["feedback"].ToString() != null && ListDatae.Rows[j]["feedback"].ToString() != "&nbsp;")
                            {
                                if (j == 0)
                                {
                                    schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                }
                                else {
                                    if (ListDatae.Rows[j]["name"].ToString() == ListDatae.Rows[j - 1]["name"].ToString())
                                    {
                                        num++;
                                        //schbStr += ListDatae.Rows[j]["feedback"].ToString();
                                        schbStr += "" + num + "、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";

                                    }
                                    else {
                                        num = 1;
                                        schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                        // schbStr += "销售单号：" + ListDatae.Rows[j]["Saleno"].ToString() + " 工单号：" + ListDatae.Rows[j]["Processingnumber"].ToString() + " 件码：" + ListDatae.Rows[j]["Partnumber"].ToString() + " 产品类型：" + ListDatae.Rows[j]["producttype"].ToString() + " 工序：" + "OP" + ListDatae.Rows[j]["Processname"].ToString() + " 班次：" + ListDatae.Rows[j]["Shift"].ToString() + " 员工：" + ListDatae.Rows[j]["name"].ToString() + "<br/>生产汇报：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                    }
                                }

                            }
                            else {
                                break;
                            }
                        }
                        EChartModel ecm = new EChartModel();
                        ecm.group = fl[0];
                        ecm.type = ListData.Rows[i]["type"].ToString();
                        ecm.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm.value = Convert.ToDecimal(ListData.Rows[i]["tgpe"].ToString());
                        ecm.otherA = "";
                        li.Add(ecm);

                        EChartModel ecm2 = new EChartModel();
                        ecm2.group = fl[1];
                        ecm2.type = ListData.Rows[i]["type"].ToString();
                        ecm2.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm2.value = Convert.ToDecimal(ListData.Rows[i]["atpe"].ToString());
                        ecm2.otherA = schbStr;
                        li.Add(ecm2);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        public ActionResult GetJHWCViewEChartData(string keywordsyear, string keywordsmounth, string keywordstype, string jichuang)
        {
            try
            {
                string sql = string.Format(@"select date,tgpcr,atpcr,'line' as type from [dbo].[OA_ZYGL] where year(date) = {0} and  month(date)={1} and classification='{2}' order by date ", keywordsyear, keywordsmounth, keywordstype, DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString());
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);
              
                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[2] { "目标计划完成率", "实际计划完成率" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 0; i < ListData.Rows.Count; i++)
                    {
                        int num = 1;
                        string sqe = string.Format(@"select * from [dbo].[OA_PMCSCPG] where  Datework = '{0}'and producttype='{1}' ORDER BY Name", ListData.Rows[i]["date"], keywordstype);
                        DataTable ListDatae = DataFactory.Database().FindTableBySql(sqe);
                        string schbStr = "";
                        for (int j = 0; j < ListDatae.Rows.Count; j++)
                        {
                            if (ListDatae.Rows[j]["feedback"].ToString() != null && ListDatae.Rows[j]["feedback"].ToString() != "&nbsp;")
                            {
                                if (j == 0)
                                {
                                    schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                }
                                else {
                                    if (ListDatae.Rows[j]["name"].ToString() == ListDatae.Rows[j - 1]["name"].ToString())
                                    {
                                        num++;
                                        //schbStr += ListDatae.Rows[j]["feedback"].ToString();
                                        schbStr += "" + num + "、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";

                                    }
                                    else {
                                        num = 1;
                                        schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                        // schbStr += "销售单号：" + ListDatae.Rows[j]["Saleno"].ToString() + " 工单号：" + ListDatae.Rows[j]["Processingnumber"].ToString() + " 件码：" + ListDatae.Rows[j]["Partnumber"].ToString() + " 产品类型：" + ListDatae.Rows[j]["producttype"].ToString() + " 工序：" + "OP" + ListDatae.Rows[j]["Processname"].ToString() + " 班次：" + ListDatae.Rows[j]["Shift"].ToString() + " 员工：" + ListDatae.Rows[j]["name"].ToString() + "<br/>生产汇报：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                    }
                                }

                            }
                            else {
                                break;
                            }
                        }
                        EChartModel ecm = new EChartModel();
                        ecm.group = fl[0];
                        ecm.type = ListData.Rows[i]["type"].ToString();
                        ecm.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm.value = Convert.ToDecimal(ListData.Rows[i]["tgpcr"].ToString());
                        ecm.otherA = "";
                        li.Add(ecm);

                        EChartModel ecm2 = new EChartModel();
                        ecm2.group = fl[1];
                        ecm2.type = ListData.Rows[i]["type"].ToString();
                        ecm2.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm2.value = Convert.ToDecimal(ListData.Rows[i]["atpcr"].ToString());
                        ecm2.otherA = schbStr;
                        li.Add(ecm2);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }




        #region 工单数据
        public static DataTable fun_工单号( string year ,string mounth,string s_机台 )
        {

            string sql = "";
            if (year!="")
            {
                string xx = year + "/" + mounth + "/01";
                string xx2 = year + "/" + mounth + "/31";

         
            
             sql = string.Format(@"	  
select xxx. *from    (select tt.记录日期 ,SUM(间隔分钟) as 总和,tt.DeviceDesc from	 ( select    
 xx.* , convert(date,xx.lasttime) as 记录日期 ,bb.DeviceDesc, datediff(minute, xx.lasttime,xx.stoptime)  as  间隔分钟    from      OA_DeviceUserInfo      xx   	   
	   inner join  [10.2.50.27].[MYOA].[dbo].[T_Me_Device] bb on bb.sbbh = xx.device
	   where  lasttime>= '{0}' and   lasttime<= '{1}'  and stoptime <>'1900-01-01 00:00:00.000' and stoptime is not null ) tt  group by  tt.记录日期 , tt.DeviceDesc ) xxx where xxx.DeviceDesc='{2}' 
", xx, xx2,s_机台);
            }
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            //DataView dv = new DataView(dt);
            //dv.Sort = "id desc";

            foreach (DataRow dr in dt.Rows)
            {
                if (dr["总和"].ToString()=="" )
                {
                    dr["总和"] = "0";
                }

            }

            return dt;
        }




        #endregion




        public ActionResult GetSBSYXViewEChartData(string keywordsyear, string keywordsmounth, string keywordstype, string jichuang)
        {
            try
            {
                string sql = string.Format(@"select date,tgeu,ateue,'line' as type from [dbo].[OA_ZYGL] where year(date) = {0} and  month(date)={1} and classification='{2}' order by date ", keywordsyear, keywordsmounth, keywordstype, DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString());
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);

                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[2] { "目标设备使用率", "实际设备使用率" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 0; i < ListData.Rows.Count; i++)
                    {
                        int num = 1;
                        string sqe = string.Format(@"select * from [dbo].[OA_PMCSCPG] where  Datework = '{0}'and producttype='{1}' ORDER BY Name", ListData.Rows[i]["date"], keywordstype);
                        DataTable ListDatae = DataFactory.Database().FindTableBySql(sqe);
                        string schbStr = "";
                        for (int j = 0; j < ListDatae.Rows.Count; j++)
                        {
                            if (ListDatae.Rows[j]["feedback"].ToString() != null && ListDatae.Rows[j]["feedback"].ToString() != "&nbsp;")
                            {
                                if (j == 0)
                                {
                                    schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                }
                                else {
                                    if (ListDatae.Rows[j]["name"].ToString() == ListDatae.Rows[j - 1]["name"].ToString())
                                    {
                                        num++;
                                        //schbStr += ListDatae.Rows[j]["feedback"].ToString();
                                        schbStr += "" + num + "、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";

                                    }
                                    else {
                                        num = 1;
                                        schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                        // schbStr += "销售单号：" + ListDatae.Rows[j]["Saleno"].ToString() + " 工单号：" + ListDatae.Rows[j]["Processingnumber"].ToString() + " 件码：" + ListDatae.Rows[j]["Partnumber"].ToString() + " 产品类型：" + ListDatae.Rows[j]["producttype"].ToString() + " 工序：" + "OP" + ListDatae.Rows[j]["Processname"].ToString() + " 班次：" + ListDatae.Rows[j]["Shift"].ToString() + " 员工：" + ListDatae.Rows[j]["name"].ToString() + "<br/>生产汇报：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                                    }
                                }

                            }
                            else {
                                break;
                            }
                        }
                        EChartModel ecm = new EChartModel();
                        ecm.group = fl[0];
                        ecm.type = ListData.Rows[i]["type"].ToString();
                        ecm.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm.value = Convert.ToDecimal(ListData.Rows[i]["tgeu"].ToString());
                        ecm.otherA = "";
                        li.Add(ecm);

                        EChartModel ecm2 = new EChartModel();
                        ecm2.group = fl[1];
                        ecm2.type = ListData.Rows[i]["type"].ToString();
                        ecm2.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        ecm2.value = Convert.ToDecimal(ListData.Rows[i]["ateue"].ToString());
                        ecm2.otherA = schbStr;
                        li.Add(ecm2);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }


        public ActionResult BinDingItemsJsonToQuery(string queryName)
        {
            string sql = string.Format("select DeviceDesc  as value  from  [10.2.50.27].[MYOA].[dbo].[T_Me_Device]   where Sbbh<>'' and Marks=1");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }


        public static DataTable fun_ci(string year, string mounth, string s_机台)
        {

            string sql = "";
            if (year != "")
            {
                string xx = year + "/" + mounth + "/01";
                string xx2 = year + "/" + mounth + "/31";



                sql = string.Format(@"	  
select    
 xx.* , convert(date,xx.lasttime) as 记录日期 ,bb.DeviceDesc, datediff(minute, xx.lasttime,xx.stoptime)  as  间隔分钟    from      OA_DeviceUserInfo      xx   	   
	   inner join  [10.2.50.27].[MYOA].[dbo].[T_Me_Device] bb on bb.sbbh = xx.device
	   where  lasttime>= '{0}' and   lasttime<= '{1}'  and stoptime <>'1900-01-01 00:00:00.000' and stoptime is not null and DeviceDesc='{2}' 	   	    
", xx, xx2, s_机台);
            }
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            //DataView dv = new DataView(dt);
            //dv.Sort = "id desc";

   

            return dt;
        }

        public ActionResult GetSBYXViewEChartData(string keywordsyear, string keywordsmounth, string keywordstype,string jichuang)
        {
            try
            {
                DataTable ListData = fun_工单号(keywordsyear,keywordsmounth, jichuang);
                DataTable data_次数= fun_ci(keywordsyear, keywordsmounth, jichuang);

                List<EChartModel> li = new List<EChartModel>();

             
                ListData.Columns.Add("type");
                ListData.Columns.Add("date");
                ListData.Columns.Add("tgeu");
                ListData.Columns.Add("ateue");
                DataTable dt_zong = ListData.Clone();
                string s_实际 = "";
                DataView dv = ListData.DefaultView;
                decimal i_实际 = 0;
             DataTable ssss=   dv.ToTable(true, "记录日期");
            



                string[] fl = new string[2] { "目标设备使用率", "实际设备使用率" };
                //for (int k = 0; k < fl.Length; k++)
                //{


                    for (int i=0;i<ssss.Rows.Count;i++)
                    {
                        DataRow dr = ssss.Rows[i];

                       DataRow[] dr_all = ListData.Select(string.Format("记录日期='{0}'", dr["记录日期"].ToString()));
                    DataRow[] dr_all222 = data_次数.Select(string.Format("记录日期='{0}'", dr["记录日期"].ToString()));
                    i_实际 = 0;
                        if (dr_all.Length > 0)
                        {
                            foreach (DataRow dr1 in dr_all)
                            {
                                
                                i_实际 = i_实际 + decimal.Parse(dr1["总和"].ToString());

                            }
                        if (i_实际!=0)
                        {
                            s_实际 = ( i_实际 / (480 * dr_all222.Length) ).ToString("0.00");
                            s_实际 = (double.Parse(s_实际.ToString()) * 100).ToString();
                        }
                        else
                        {
                            s_实际 = "0";
                        }
                         
                        }

                        DataRow dr_ad = dt_zong.NewRow();
                        dt_zong.Rows.Add(dr_ad);
                        dr_ad["type"] = "line";
                        dr_ad["date"] = dr["记录日期"];
                        dr_ad["ateue"] = s_实际;
                        dr_ad["tgeu"] = 100;




                        EChartModel ecm = new EChartModel();
                        ecm.group = fl[0];
                        ecm.type = dr_ad["type"].ToString();
                        ecm.name = Convert.ToDateTime(dr_ad["date"].ToString()).Day.ToString();
                        ecm.value = Convert.ToDecimal(dr_ad["tgeu"].ToString());
                        ecm.otherA = "";
                        li.Add(ecm);

                        EChartModel ecm2 = new EChartModel();
                        ecm2.group = fl[1];
                        ecm2.type = dr_ad["type"].ToString();
                        ecm2.name = Convert.ToDateTime(dr_ad["date"].ToString()).Day.ToString();
                        ecm2.value = Convert.ToDecimal(dr_ad["ateue"].ToString());
                        ecm2.otherA = "";
                        li.Add(ecm2);




                    }














                    //for (int i = 0; i < ListData.Rows.Count; i++)
                    //{
                    //    #region

                    //    int num = 1;
                    //    string sqe = string.Format(@"select * from [dbo].[OA_PMCSCPG] where  Datework = '{0}'and producttype='{1}' ORDER BY Name", ListData.Rows[i]["date"], keywordstype);
                    //    DataTable ListDatae = DataFactory.Database().FindTableBySql(sqe);
                    //    string schbStr = "";
                    //    for (int j = 0; j < ListDatae.Rows.Count; j++)
                    //    {
                    //        if (ListDatae.Rows[j]["feedback"].ToString() != null && ListDatae.Rows[j]["feedback"].ToString() != "&nbsp;")
                    //        {
                    //            if (j == 0)
                    //            {
                    //                schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                    //            }
                    //            else {
                    //                if (ListDatae.Rows[j]["name"].ToString() == ListDatae.Rows[j - 1]["name"].ToString())
                    //                {
                    //                    num++;
                    //                    //schbStr += ListDatae.Rows[j]["feedback"].ToString();
                    //                    schbStr += "" + num + "、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";

                    //                }
                    //                else {
                    //                    num = 1;
                    //                    schbStr += ListDatae.Rows[j]["name"].ToString() + ":<br/>1、【" + ListDatae.Rows[j]["Processingnumber"].ToString() + "】【" + ListDatae.Rows[j]["Partnumber"].ToString() + "】【" + ListDatae.Rows[j]["Processname"].ToString() + "】生产情况：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                    //                    // schbStr += "销售单号：" + ListDatae.Rows[j]["Saleno"].ToString() + " 工单号：" + ListDatae.Rows[j]["Processingnumber"].ToString() + " 件码：" + ListDatae.Rows[j]["Partnumber"].ToString() + " 产品类型：" + ListDatae.Rows[j]["producttype"].ToString() + " 工序：" + "OP" + ListDatae.Rows[j]["Processname"].ToString() + " 班次：" + ListDatae.Rows[j]["Shift"].ToString() + " 员工：" + ListDatae.Rows[j]["name"].ToString() + "<br/>生产汇报：" + ListDatae.Rows[j]["feedback"].ToString() + "<br/>";
                    //                }
                    //            }

                    //        }
                    //        else {
                    //            break;
                    //        }
                    //    }

                        #endregion







                        //    EChartModel ecm = new EChartModel();
                        //    ecm.group = fl[0];
                        //    ecm.type = ListData.Rows[i]["type"].ToString();
                        //    ecm.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        //    ecm.value = Convert.ToDecimal(ListData.Rows[i]["tgeu"].ToString());
                        //    ecm.otherA = "";
                        //    li.Add(ecm);

                        //    EChartModel ecm2 = new EChartModel();
                        //    ecm2.group = fl[1];
                        //    ecm2.type = ListData.Rows[i]["type"].ToString();
                        //    ecm2.name = Convert.ToDateTime(ListData.Rows[i]["date"].ToString()).Day.ToString();
                        //    ecm2.value = Convert.ToDecimal(ListData.Rows[i]["ateue"].ToString());
                        //    ecm2.otherA = schbStr;
                        //    li.Add(ecm2);
                        //}
                    //}
                    return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
























    }
}