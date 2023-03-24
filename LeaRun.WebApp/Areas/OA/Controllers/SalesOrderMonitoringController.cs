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

using LeaRun.WebApp.Areas.OA.Models;
using System.Web;
using LeaRun.Entity.EntityModel;
using Aspose.Pdf.Drawing;
using System.IO;
using LeaRun.Entity.OA;
using LeaRun.Business.OA;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// SalesOrderMonitoring[SalesOrderMonitoring]控制器
    /// </summary>
    public class SalesOrderMonitoringController : PublicController<SalesOrderMonitoring>
    {
        SalesOrderMonitoringBll SalesOrbll = new SalesOrderMonitoringBll();


        public ActionResult SaIndex()
        {
            return View();
        }
        public ActionResult SaForm()
        {
            return View();
        }
        public ActionResult upForm()
        {
            return View();
        }
        /// <summary>
        /// 加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = SalesOrbll.SalesOrdData(keywords, ref jqgridparam);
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
        public  ActionResult SubmitFormTo(SalesOrderMonitoring entity, string KeyValue)
        {
            try
            {
                //if (entity.sfsc=="是")
                //{
                //    Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-CCX'");
                //    if (bc.FileName==null)
                //    {
                //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" +"未上传报告，请先上传！" }.ToString());
                //    }
                //}
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    SalesOrderMonitoring Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.ID = KeyValue;
                    IsOk = repositoryfactory.Repository().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.ID = CommonHelper.GetGuid;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult DeleteFrom(SalesOrderMonitoring entity, string Salesid, string id)
        {
            string Message = "删除失败!";
            try
            {
                string Codenum = "";
                StringBuilder sbe = new StringBuilder();
                sbe.Append(string.Format(@"select * from SalesOrderMonitoring where SalesOrNumber='{0}' and ID='{1}'", Salesid, id));
                DataTable List = DataFactory.Database().FindTableBySql(sbe.ToString());
                if (DataHelper.IsExistRows(List))
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format(@" delete from SalesOrderMonitoring where SalesOrNumber='{0}' and ID='{1}'",
                                             Salesid,
                                             id));
                    int succesdate = DataFactory.Database().ExecuteBySql(sb);
                    if (succesdate > 0)
                    {
                        Codenum = "1";
                    }
                    Message = "删除成功!";
                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult Email()
        {
            string strJson = "";
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("<div>");
                sb.AppendFormat("<h2><b>新订单！！！请勿拖延，造成COPD</b></h2></br>");
                sb.AppendFormat("<h3>详情页面</h3>http://localhost:8083//Leader/Leader/Index");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com", "Allan.zhu@herm-archer.com", "lingxian.shen@herm-archer.com", "kelly.ye@herm-archer.com","qing.wang@herm-archer.com","Judy.Sheng@Herm-Archer.com","liufu.pan@herm-archer.com","DongFei.Cai@herm-archer.com","tianxiao.wu@herm-archer.com","kyle.sun@herm-archer.com"}, null, null, null, null+ ManageProvider.Provider.Current().UserName + "完成了一个任务内容，请注意查收！",
                                              //sb.ToString());
                sb.Append("</div>");
            }
            catch (Exception )
            {
                return null;
            }
            return Content(strJson);
        }

        public ActionResult FsEmail(string KeyValue)
        {
            try
            {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string sql = string.Format(@"select *,case when datediff(day, CreateDate,GETDATE()) <= 1 then '最新' else '' end as 是否最新 from SalesOrderMonitoring where state='1' ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("<table  style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>销售订单号</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷件码</th>");
                sb.Append("<th style='" + thStyle + "'>客户名称</th>");
                sb.Append("<th style='" + thStyle + "'>物件名</th>");
                sb.Append("<th style='" + thStyle + "'>尺寸报告</th>");
                sb.Append("<th style='" + thStyle + "'>材质报告</th>");
                sb.Append("<th style='" + thStyle + "'>扫描报告</th>");
                sb.Append("<th style='" + thStyle + "'>交期</th>");
                sb.Append("<th style='" + thStyle + "'>客户要求</th>");
                sb.Append("</tr>");
                sb.Append("</tr>");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                        if (dt.Rows[i]["是否最新"].ToString() == "最新")
                        {
                            tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                        }
                        else
                        {
                            tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:black;
                        background-color: #ffffff;";
                        }

                        sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["SalesOrNumber"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["PartCode"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["CustomerShortName"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["ObjectName"].ToString() + "</td>");
                    if (dt.Rows[i]["CCBG"].ToString() == "1")
                    {
                        sb.Append("<td style='" + tdStyle + "'>√</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["CZBG"].ToString() == "1")
                    {
                        sb.Append("<td style='" + tdStyle + "'>√</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["SMBG"].ToString() == "1")
                    {
                        sb.Append("<td style='" + tdStyle + "'>√</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["LeadTime"].ToString()).ToString("yyyy-MM-dd") + "</td>");
                    sb.Append("<td width='55%' style='" + tdStyle + "'>" + dt.Rows[i]["CKHWNT"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> {"Liufu.Pan@herm-archer.com",   "mike.wang@herm-archer.com",  "Judy.Sheng@herm-archer.com", "allan.zhu@herm-archer.com", "lingxian.shen@herm-archer.com", "bing.xie@herm-archer.com",  "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "Kyle.Sun@herm-archer.com" }, null, "【客户要求定时通知】", "<span style='color:red;background-color:yellow; font-size:20px';> 以下是客户要求、请慎重对待！红字为新加项或更改项。</span></br>" + sb.ToString());
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" },null, null, null, "【客户要求定时通知】", "<span style='color:red;background-color:yellow; font-size:20px';> 以下是客户要求、请慎重对待！</span></br>" + sb.ToString());
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已发送" }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "发送失败" }.ToString());
            }

        }


        public ActionResult updatexg(string KeyValue)
        {
            string sql = string.Format(@" update SalesOrderMonitoring set ModifyUserName='2'where id='{0}' ",KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "移除成功!" }.ToString());
        }
    }
}
