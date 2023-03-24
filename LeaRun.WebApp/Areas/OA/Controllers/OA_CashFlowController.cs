using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

using System.IO;
using LeaRun.Utilities.Base.Model;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_CashFlow[OA_CashFlow]控制器
    /// </summary>
    public class OA_CashFlowController : PublicController<OA_CashFlow>
    {
        OA_CashFlowBll OA_CashFlowbll = new OA_CashFlowBll();
        public ActionResult GridPageListJsonNew(string keywords, JqGridParam jqgridparam,int taskState)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                
                string currentYear = "";
                if (Request["currentYear"]!=null)
                {
                    currentYear = Request["currentYear"].ToString();
                }
                string currentMonth = "";
                if (Request["currentMonth"]!=null)
                {
                    currentMonth = Request["currentMonth"].ToString();
                }



                DataTable ListData = OA_CashFlowbll.GetPageList(currentYear, keywords, ref jqgridparam, currentMonth, taskState);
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

        #region 导出
        public void ExcelFz(string year)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select distinct  Largeclass from OA_CashFlow where 1=1");
            Dictionary<int[], double> di = new Dictionary<int[], double>();
            di.Add(new int[] { 1, 0 }, Convert.ToDouble(year));//年份赋值
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder sbe = new StringBuilder();
            sbe.Append(@"select distinct  Subclass from OA_CashFlow where 1=1");
            DataTable listdate = DataFactory.Database().FindTableBySql(sbe.ToString());
            for (int s = 0; s < listdate.Rows.Count; s++)
            {
                di.Add(new int[] { largeclassY(listdate.Rows[s]["subclass"].ToString()), 25 }, ZJ(listdate.Rows[s]["subclass"].ToString(), "实际", year));
                di.Add(new int[] { largeclassY(listdate.Rows[s]["subclass"].ToString()), 26 }, ZJ(listdate.Rows[s]["subclass"].ToString(), "预测", year));
                di.Add(new int[] { largeclassY(listdate.Rows[s]["subclass"].ToString()), 27 }, ZJ(listdate.Rows[s]["subclass"].ToString(), "实际", year) - ZJ(listdate.Rows[s]["subclass"].ToString(), "预测", year));
            }
            for (int i = 0; i < list.Rows.Count; i++)
            {
                #region
                for (int k = 1; k < 13; k++)
                {
                    #region
                    string ked = "";
                    ked = "Cash Inflow";
                    di.Add(new int[] { largeclassY(ked), 1 + monthX(k.ToString()) }, Sum(ked, "实际", k.ToString(), year));
                    di.Add(new int[] { largeclassY(ked), 2 + monthX(k.ToString()) }, Sum(ked, "预测", k.ToString(), year));
                    ked = "Cash Outflow";
                    di.Add(new int[] { largeclassY(ked), 1 + monthX(k.ToString()) }, Sum(ked, "实际", k.ToString(), year));
                    di.Add(new int[] { largeclassY(ked), 2 + monthX(k.ToString()) }, Sum(ked, "预测", k.ToString(), year));
                    ked = "Cash Generated(Burned)";
                    di.Add(new int[] { largeclassY(ked), 1 + monthX(k.ToString()) }, Sum("Cash Inflow", "实际", k.ToString(), year) - Sum("Cash Outflow", "实际", k.ToString(), year));
                    di.Add(new int[] { largeclassY(ked), 2 + monthX(k.ToString()) }, Sum("Cash Inflow", "预测", k.ToString(), year) - Sum("Cash Outflow", "预测", k.ToString(), year));
                    for (int w = 0; w < 2; w++)
                    {
                        string kword = w == 1 ? "预测" : "实际";
                        ked = "Ending Balance";
                        StringBuilder der = new StringBuilder();
                        der.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0 else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow  where Largeclass = '{0}' and year='{3}' and month = '{1}'and Budgetactual = '{2}'", "Beginning Balance", k.ToString(), kword, year);
                        DataTable listdet = DataFactory.Database().FindTableBySql(der.ToString());
                        double b = 0;
                        if (DataHelper.IsExistRows(listdet))
                        {
                            if (!string.IsNullOrEmpty(listdet.Rows[0]["amount"].ToString()))
                            {
                                b = Convert.ToDouble(listdet.Rows[0]["amount"]);
                            }
                        }
                      
                        if (w != 1)
                        {
                            di.Add(new int[] { largeclassY(ked), 1 + monthX(k.ToString()) }, (b + Sum("Cash Inflow", "实际", k.ToString(), year) - Sum("Cash Outflow", "实际", k.ToString(), year)));
                        }
                        if (w == 1)
                        {
                            di.Add(new int[] { largeclassY(ked), 2 + monthX(k.ToString()) }, (b + Sum("Cash Inflow", "预测", k.ToString(), year) - Sum("Cash Outflow", "预测", k.ToString(), year)));
                        }
                    }
                    #endregion
                }
                #endregion  
                StringBuilder dt = new StringBuilder();
                dt.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0 else  CAST(isnull(replace(Amount,'&nbsp;',0),0) as decimal) end as amount  from OA_CashFlow  where Largeclass ='{0}' and year='{1}'", list.Rows[i]["largeclass"], year);
                DataTable listder = DataFactory.Database().FindTableBySql(dt.ToString());

                for (int j = 0; j < listder.Rows.Count; j++)
                {
                    double er = 0;
                    if (!string.IsNullOrEmpty(listder.Rows[j]["amount"].ToString()))
                    {
                        er = Convert.ToDouble(listder.Rows[j]["amount"]);
                    }
                    if (listder.Rows[j]["budgetactual"].ToString() == "实际")
                    {
                        di.Add(new int[] { largeclassY(listder.Rows[j]["subclass"].ToString()), 1 + monthX(listder.Rows[j]["month"].ToString()) }, er); //实际金额赋值
                    }
                    else
                    {
                        di.Add(new int[] { largeclassY(listder.Rows[j]["subclass"].ToString()), 2 + monthX(listder.Rows[j]["month"].ToString()) }, er); //预算金额赋值
                    }
                }
            }
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string filename = "";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\现金流量及预测表"+year+".xls");
            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelDouble(fileNewPath, di, null);
            filename = Server.UrlDecode(name + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public double Sum(string TotalS, string TotalY, string x, string year)
        {
            StringBuilder dt = new StringBuilder();
            dt.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0  when isnull(Amount,0)='&nbsp;' then 0 else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow where Largeclass ='{0}' and Budgetactual='{1}'and month = {2} and year='{3}'", TotalS, TotalY, x, year);
            DataTable listder = DataFactory.Database().FindTableBySql(dt.ToString());
            double a = 0;
            if (DataHelper.IsExistRows(listder))
            {
                for (int i = 0; i < listder.Rows.Count; i++)
                {
                    double b = 0;
                    if (!string.IsNullOrEmpty(listder.Rows[i]["amount"].ToString()))
                    {
                        b = Convert.ToDouble(listder.Rows[i]["amount"]);
                    }
                    a += b;
                }
            }
            return a;
        }

        /// <summary>
        /// 每月累加
        /// </summary>
        /// <param name="TotalS"></param>
        /// <param name="TotalY"></param>
        /// <param name="x"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public double SumAnd(string TotalS, string TotalY, string x, string year)
        {
            StringBuilder dt = new StringBuilder();
            dt.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0  when isnull(Amount,0)='&nbsp;' then 0 else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow where Largeclass ='{0}' and Budgetactual='{1}'and month = '{2}' and year='{3}'", TotalS, TotalY, x, year);
            DataTable listder = DataFactory.Database().FindTableBySql(dt.ToString());
            double a = 0;
            if (DataHelper.IsExistRows(listder))
            {
                for (int i = 0; i < listder.Rows.Count; i++)
                {
                    double b = 0;
                    if (!string.IsNullOrEmpty(listder.Rows[i]["amount"].ToString()))
                    {
                        b = Convert.ToDouble(listder.Rows[i]["amount"]);
                    }
                    a += b;
                }
            }
            return a;
        }
        /// <summary>
        /// 总计
        /// </summary>
        /// <param name="xl"></param>
        /// <param name="amount"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public double ZJ(string xl, string amount, string year)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' then 0 when isnull(Amount,0)='&nbsp;' then 0 else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow  where Subclass = '{0}' and Budgetactual = '{1}' and year='{2}'", xl, amount, year);
            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
            double a = 0;
            if (DataHelper.IsExistRows(List))
            {
                for (int i = 0; i < List.Rows.Count; i++)
                {
                    double b = 0;
                    if (!string.IsNullOrEmpty(List.Rows[i]["amount"].ToString()))
                    {
                        b = Convert.ToDouble(List.Rows[i]["amount"]);
                    }
                    a += b;
                }
            }
            return a;
        }
        /// <summary>
        /// 计算Y轴坐标
        /// </summary>
        /// <param name="Keyble">小类</param>
        /// <returns></returns>
        public int largeclassY(string Keyble)
        {
            int a = 0;
            if (Keyble == "Beginning Balance")
            {
                a = 3;
            }
            if (Keyble == "Capital injection")
            {
                a = 5;
            }
            if (Keyble == "Sales")
            {
                a = 6;
            }
            if (Keyble == "Refund of tax")
            {
                a = 7;
            }
            if (Keyble == "Others_I")
            {
                a = 8;
            }
            if (Keyble == "Construction")
            {
                a = 12;
            }
            if (Keyble == "Equipment")
            {
                a = 13;
            }
            if (Keyble == "ITEquipment")
            {
                a = 14;
            }
            if (Keyble == "Tooling")
            {
                a = 15;
            }
            if (Keyble == "Intangible Assets")
            {
                a = 16;
            }
            if (Keyble == "Other Assets")
            {
                a = 17;
            }
            if (Keyble == "HR Cost")
            {
                a = 18;
            }
            if (Keyble == "Raw Material")
            {
                a = 19;
            }
            if (Keyble == "MFG Expense")
            {
                a = 20;
            }
            if (Keyble == "Sales Expense")
            {
                a = 21;
            }
            if (Keyble == "R&D Expense")
            {
                a = 22;
            }
            if (Keyble == "R&D Expense")
            {
                a = 22;
            }
            if (Keyble == "taxes")
            {
                a = 23;
            }
            if (Keyble == "Administrative Expenses")
            {
                a = 24;
            }
            if (Keyble == "Cash Inflow")
            {
                a = 9;
            }
            if (Keyble == "Cash Outflow")
            {
                a = 25;
            }
            if (Keyble == "Cash Generated(Burned)")
            {
                a = 27;
            }
            if (Keyble == "Ending Balance")
            {
                a = 29;
            }
            return a;
        }
        /// <summary>
        /// 计算X轴坐标
        /// </summary>
        /// <param name="KeyValue">月份</param>
        /// <returns></returns>
        public int monthX(string KeyValue)
        {
            int b = 0;
            if (KeyValue != "")
            {
                b = Convert.ToInt32(KeyValue) * 2 - 2;
            }
            return b;
        }
        #endregion
        public ActionResult Largeclass()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select distinct  Largeclass from OA_CashFlow where 1=1");
            DataTable Listdata = DataFactory.Database().FindTableBySql(sb.ToString());
            DataRow dr = Listdata.NewRow();
            dr["largeclass"] = "Ending Balance";
            Listdata.Rows.Add(dr);
            var JsonData = new
            {
                rows = Listdata,
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult Subclass(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select distinct Subclass from OA_CashFlow WHERE Largeclass = '{0}'", KeyValue);
            DataTable Listdata = DataFactory.Database().FindTableBySql(sb.ToString());
            if (KeyValue != "Beginning Balance" && KeyValue != "Ending Balance")
            {
                DataRow dr = Listdata.NewRow();
                dr["subclass"] = "Total";
                Listdata.Rows.Add(dr);
            }
            else if (KeyValue == "Ending Balance")
            {
                DataRow dr = Listdata.NewRow();
                dr["subclass"] = "Ending Balance";
                Listdata.Rows.Add(dr);
            }
            var JsonData = new
            {
                rows = Listdata,
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult GetSubclass(string KeyValue, string Largeclass, string Subclass)
        {
            try
            {
                List<EChartModel> li = new List<EChartModel>();
                if (Subclass == "Ending Balance")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        double ebValue = 0;
                        string ked = i == 1 ? "预测" : "实际";
                        for (int k = 1; k < 13; k++)
                        {
                            StringBuilder der = new StringBuilder();
                            der.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0 when isnull(Amount,0)='&nbsp;' then 0  else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow  where Largeclass = '{0}' and cast(month as int) = '{1}'and Budgetactual = '{2}' and year='{3}'", "Beginning Balance", k.ToString(), ked, KeyValue);
                            DataTable listdet = DataFactory.Database().FindTableBySql(der.ToString());
                            double b = 0;
                            if (DataHelper.IsExistRows(listdet))
                            {
                                if (!string.IsNullOrEmpty(listdet.Rows[0]["amount"].ToString()))
                                {
                                    b = Convert.ToDouble(listdet.Rows[0]["amount"]);
                                }
                            }
                            
                            EChartModel ecm = new EChartModel();
                            ecm.type = "bar"; 
                            ecm.otherA = (ebValue+b + Sum("Cash Inflow", ked, k.ToString(), KeyValue) - Sum("Cash Outflow", ked, k.ToString(), KeyValue)).ToString();
                            ecm.group = ked;
                            ecm.name = (k).ToString();    //x
                            ecm.value = Convert.ToDecimal((ebValue+b + Sum("Cash Inflow", ked, k.ToString(), KeyValue) - Sum("Cash Outflow", ked, k.ToString(), KeyValue)));  //y
                            li.Add(ecm);
                            ebValue += Convert.ToDouble((b + Sum("Cash Inflow", ked, k.ToString(), KeyValue) - Sum("Cash Outflow", ked, k.ToString(), KeyValue)));
                        }
                    }
                    return Content(li.ToJson());
                }
                else if (Subclass == "Total")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        string ked = i == 1 ? "预测" : "实际";
                        for (int k = 1; k < 13; k++)
                        {
                            EChartModel ecm = new EChartModel();
                            ecm.type = "bar";
                            ecm.otherA = (Sum(Largeclass, ked, k.ToString(), KeyValue)).ToString();
                            ecm.group = ked;
                            ecm.name = k.ToString();
                            ecm.value = Convert.ToDecimal(Sum(Largeclass, ked, k.ToString(), KeyValue));  //y
                            li.Add(ecm);
                        }
                    }
                    return Content(li.ToJson());
                }
                else {
                    if (KeyValue == "")
                    {
                        KeyValue = (DateTime.Now.ToString("yyyy")).ToString();
                    }
                    for (int i = 0; i < 2; i++)
                    {

                        string ked = i == 1 ? "预测" : "实际";
                        StringBuilder der = new StringBuilder();
                        der.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0 else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow   where year ='{0}' and Subclass='{1}' and Budgetactual='{2}' order by month", Convert.ToInt32(KeyValue), Subclass, ked);
                        DataTable ListData = DataFactory.Database().FindTableBySql(der.ToString());
                        for (int k = 0; k < ListData.Rows.Count; k++)
                        {
                            EChartModel ecm = new EChartModel();
                            ecm.type = "bar";
                            ecm.otherA = ListData.Rows[k]["month"].ToString();
                            ecm.group = ked;
                            ecm.name = (k + 1).ToString();    //x
                            ecm.value = Convert.ToDecimal(ListData.Rows[k]["amount"]);  //y
                            li.Add(ecm);
                        }
                    }
                    return Content(li.ToJson());
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        public ActionResult GetSubclassLine(string KeyValue, string Largeclass, string Subclass)
        {
            try
            {
                List<EChartModel> li = new List<EChartModel>();
                if (Subclass == "Ending Balance")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        decimal amount = 0;
                        string ked = i == 1 ? "预测" : "实际";
                        for (int k = 1; k < 13; k++)
                        {
                            StringBuilder der = new StringBuilder();
                            der.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0 when isnull(Amount,0)='&nbsp;' then 0  else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow  where Largeclass = '{0}' and cast(month as int) = '{1}'and Budgetactual = '{2}' and year='{3}'", "Beginning Balance", k.ToString(), ked, KeyValue);
                            DataTable listdet = DataFactory.Database().FindTableBySql(der.ToString());
                            double b = 0;
                            if (DataHelper.IsExistRows(listdet))
                            {
                                if (!string.IsNullOrEmpty(listdet.Rows[0]["amount"].ToString()))
                                {
                                    b = Convert.ToDouble(listdet.Rows[0]["amount"]);
                                }
                            }
                            amount += Convert.ToDecimal((b + Sum("Cash Inflow", ked, k.ToString(), KeyValue) - Sum("Cash Outflow", ked, k.ToString(), KeyValue)));
                           
                            EChartModel ecm = new EChartModel();
                            ecm.type = "line";
                            ecm.otherA = (b + SumAnd("Cash Inflow", ked, k.ToString(), KeyValue) - SumAnd("Cash Outflow", ked, k.ToString(), KeyValue)).ToString();
                            ecm.group = ked;
                            ecm.name = (k).ToString();    //x
                            ecm.value = amount;  //y
                            li.Add(ecm);
                        }
                    }
                    return Content(li.ToJson());
                }
                else if (Subclass == "Total")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        decimal amount = 0;
                        string ked = i == 1 ? "预测" : "实际";
                        for (int k = 1; k < 13; k++)
                        {
                            amount += Convert.ToDecimal(Sum(Largeclass, ked, k.ToString(), KeyValue));
                            EChartModel ecm = new EChartModel();
                            ecm.type = "line";
                            ecm.otherA = (SumAnd(Largeclass, ked, k.ToString(), KeyValue)).ToString();
                            ecm.group = ked;
                            ecm.name = k.ToString();
                            ecm.value = amount;  //y
                            li.Add(ecm);
                        }
                    }
                    return Content(li.ToJson());
                }
                else {
                    if (KeyValue == "")
                    {
                        KeyValue = (DateTime.Now.ToString("yyyy")).ToString();
                    }
                    for (int i = 0; i < 2; i++)
                    {

                        string ked = i == 1 ? "预测" : "实际";
                        StringBuilder der = new StringBuilder();
                        der.AppendFormat(@"select id, Largeclass, Subclass,Budgetactual,CAST(year as int) as year,CAST(month as int) as month,case when isnull(Amount,0)='' 
                    then 0 else  CAST(isnull(Amount,0) as decimal) end as amount  from OA_CashFlow   where year ='{0}' and Subclass='{1}' and Budgetactual='{2}' order by month", Convert.ToInt32(KeyValue), Subclass, ked);
                        DataTable ListData = DataFactory.Database().FindTableBySql(der.ToString());
                        decimal amount = 0;
                        for (int k = 0; k < ListData.Rows.Count; k++)
                        {
                            amount += Convert.ToDecimal(ListData.Rows[k]["amount"]);
                            EChartModel ecm = new EChartModel();
                            ecm.type = "line";
                            ecm.otherA = ListData.Rows[k]["month"].ToString();
                            ecm.group = ked;
                            ecm.name = (k + 1).ToString();    //x
                            ecm.value = amount;  //y
                            li.Add(ecm);
                        }
                    }
                    return Content(li.ToJson());
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        public ActionResult GetCostAccountViewChart(string KeyValue, string Largeclass, string Subclass, string ked)
        {
            try
            {
                List<EChartModel> li = new List<EChartModel>();
                if (Subclass == "Beginning Balance" || string.IsNullOrEmpty(Subclass) || Subclass == "Ending Balance")
                {
                    return Content(li.ToJson());
                }
                else
                {
                    StringBuilder st = new StringBuilder();
                    st.AppendFormat(@"select distinct  Subclass from OA_CashFlow where Largeclass ='{0}'", Largeclass);
                    DataTable table = DataFactory.Database().FindTableBySql(st.ToString());
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        EChartModel ecm = new EChartModel();
                        ecm.group = "Group";
                        ecm.type = "Pie";
                        ecm.name = table.Rows[i]["subclass"].ToString();
                        ecm.value = Convert.ToDecimal(ZJ(table.Rows[i]["subclass"].ToString(), ked, KeyValue));
                        li.Add(ecm);
                    }
                    return Content(li.ToJson());
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }

        }
        public ActionResult KBIndex()
        {
            return View();
        }
    }
}