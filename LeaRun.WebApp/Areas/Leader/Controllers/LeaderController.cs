
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.Leader.Controllers
{
    /// <summary>
    /// 关于软件
    /// </summary>
    public class LeaderController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.table = GetSalesOrderInfo();
            return View();
        }

        public string GetSalesOrderInfo()
        {
            string sql = "select * from SalesOrderMonitoring where FinanRuleTime = '' or FinanRuleTime is null or FinanRuleTime='&nbsp;'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            string tableStyle = @"style='border:1px solid black;border-collapse:collapse; margin-top: 200px;'";
            string headStyle = @"style='vertical-align: middle;border:1px solid black;text-align:center; background-color:#77DDFF;padding: 0 5px;'";
            string tdStyle = @"style='border:1px solid black;text-align:center;padding: 0 5px;'";
            StringBuilder strTable = new StringBuilder();
           
            strTable.AppendFormat("<table heigth='5000px' {0}>", tableStyle);
            strTable.Append("<tr>");
            strTable.AppendFormat("<td {0}>SO</td>", headStyle);
            strTable.AppendFormat("<td {0}>P/N</td>", headStyle);
            strTable.AppendFormat("<td {0}>客户名称</td>", headStyle);
            strTable.AppendFormat("<td {0}>物件名</td>", headStyle);
            strTable.AppendFormat("<td {0}>交期</td>", headStyle);
            strTable.AppendFormat("<td {0}>订单下达</br>开始时刻和至今耗时</br>（单位：时）</td>", headStyle);
            strTable.AppendFormat("<td {0}>订单评审</br>开始时刻和至今耗时</br>（单位：时）</td>", headStyle);
            strTable.AppendFormat("<td {0}>订单进入OA销售提交</br>开始时刻和至今耗时</br>（单位：时）</td>", headStyle);
            strTable.AppendFormat("<td {0}>订单进入QAD财务提交</br>开始时刻和至今耗时</br>（单位：时）</td>", headStyle);
            

            strTable.Append("</tr>");
           
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //str.substring(str.length-4,4);
                    strTable.Append("<tr>");
                    string name = dt.Rows[i]["SalesOrNumber"].ToString();
                    string strPartCode = dt.Rows[i]["PartCode"].ToString();
                    string strCustomerShortName = dt.Rows[i]["CustomerShortName"].ToString();
                    string strObjectName = dt.Rows[i]["ObjectName"].ToString();
                    strTable.AppendFormat("<td {0}>"+ name.Substring(name.Length-3,3) + "</td>", tdStyle);
                    strTable.AppendFormat("<td {1}>{0}</td>", strPartCode, tdStyle);
                    strTable.AppendFormat("<td {1}>{0}</td>", strCustomerShortName, tdStyle);
                    strTable.AppendFormat("<td {1}>{0}</td>", strObjectName, tdStyle);
                    string LeadTimeDate = dt.Rows[i]["LeadTime"].ToString();
                    if (LeadTimeDate != "" && LeadTimeDate != "&nbsp;")
                    {
                        strTable.AppendFormat("<td {1}>{0}</td>", Convert.ToDateTime(LeadTimeDate).ToString("yyMMdd"), tdStyle);
                    }
                    else
                    {
                        strTable.AppendFormat("<td {1}>{0}</td>", "", tdStyle);
                    }
                    DateTime StartingTime;
                    DateTime OrderTime;
                    if (dt.Rows[i]["StartingTime"].ToString() == "" || dt.Rows[i]["StartingTime"].ToString() == "&nbsp;")
                    {
                        StartingTime = DateTime.Now;
                    }
                    else
                    {
                        StartingTime = Convert.ToDateTime(dt.Rows[i]["StartingTime"].ToString());
                    }
                    if (dt.Rows[i]["StartingTime"].ToString() == "" || dt.Rows[i]["StartingTime"].ToString() == "&nbsp;")
                    {
                        OrderTime = DateTime.Now;
                    }
                    else
                    {
                        OrderTime = Convert.ToDateTime(dt.Rows[i]["OrderTime"].ToString());
                    }
                   
                    TimeSpan tsStar1 = new TimeSpan(8, 30, 0);
                    TimeSpan tsEnd1 = new TimeSpan(12, 0, 0);

                    TimeSpan tsStar2 = new TimeSpan(12, 30, 0);
                    TimeSpan tsEnd2 = new TimeSpan(17, 0, 0);
                    string time = "0";
                    string time2 = "0";
                    string time3 = "0";
                    string time4 = "0";

                    if (dt.Rows[i]["OrderTime"].ToString() == "" || dt.Rows[i]["OrderTime"].ToString() == "&nbsp;")
                    {
                        time4 = DateTimeHelper.GetDateTimeSpan(OrderTime, DateTime.Now, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                        strTable.AppendFormat("<td {0}>开始时刻：" + OrderTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time4 + "；</br>进行中</td>", tdStyle);
                    }
                    else
                    {
                        time4 = DateTimeHelper.GetDateTimeSpan(OrderTime, StartingTime,tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                        strTable.AppendFormat("<td {0}>开始时刻：" + OrderTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time4 + "；</br>已结束</td>", tdStyle);
                    }
                    if (dt.Rows[i]["ClosingTime"].ToString() == "" || dt.Rows[i]["ClosingTime"].ToString() == "&nbsp;")
                    {
                        time = DateTimeHelper.GetDateTimeSpan(StartingTime, DateTime.Now, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                        strTable.AppendFormat("<td {0}>1开始时刻：" + StartingTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time + "；</br>进行中</td>", tdStyle);
                    }
                    else
                    {
                        DateTime ClosingTime = Convert.ToDateTime(dt.Rows[i]["ClosingTime"].ToString());
                       
                        time = DateTimeHelper.GetDateTimeSpan(StartingTime, ClosingTime, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                        strTable.AppendFormat("<td {0}>1开始时刻：" + StartingTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time + "；</br>已结束</td>", tdStyle);
                    }

                    if (dt.Rows[i]["ClosingTime"].ToString() == "" || dt.Rows[i]["ClosingTime"].ToString() == "&nbsp;")
                    {
                        strTable.AppendFormat("<td {0}>--</td>", tdStyle);
                        strTable.AppendFormat("<td {0}>--</td>", tdStyle);
                    }
                    else
                    {
                        DateTime ClosingTime = Convert.ToDateTime(dt.Rows[i]["ClosingTime"].ToString());
                        
                        if (dt.Rows[i]["SalesApproveTime"].ToString() == "" || dt.Rows[i]["SalesApproveTime"].ToString() == "&nbsp;")
                        {
                            time2 = DateTimeHelper.GetDateTimeSpan(ClosingTime, DateTime.Now, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                            strTable.AppendFormat("<td {0}>开始时刻2：" + ClosingTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time2 + "；</br>进行中</td>", tdStyle);
                            strTable.AppendFormat("<td {0}>--</td>", tdStyle);
                        }
                        else
                        {
                            DateTime FinanRuleTime=DateTime.Now;
                            if (dt.Rows[i]["FinanRuleTime"].ToString() == "" || dt.Rows[i]["FinanRuleTime"].ToString() == "&nbsp;")
                            {

                            }
                            else
                            {
                                 FinanRuleTime = Convert.ToDateTime(dt.Rows[i]["FinanRuleTime"].ToString());
                            }
                            DateTime SalesApproveTime = Convert.ToDateTime(dt.Rows[i]["SalesApproveTime"].ToString());
                            time2 = DateTimeHelper.GetDateTimeSpan(ClosingTime, SalesApproveTime, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                            strTable.AppendFormat("<td {0}>开始时刻：" + ClosingTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time2 + "；</br>已结束</td>", tdStyle);
                           

                            
                            time3 = DateTimeHelper.GetDateTimeSpan(SalesApproveTime, DateTime.Now, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalHours.ToString("0.00");
                            strTable.AppendFormat("<td {0}>开始时刻：" + SalesApproveTime.ToString("yy-MM-dd HH:mm") + "；</br>耗时：" + time3 + "；</br>进行中</td>", tdStyle);
                            
                        }
                    }
        
                    strTable.Append("</tr>");
                }
            }
           
            strTable.Append(@"</table>");
            return strTable.ToString();
        }


        
    }
}
