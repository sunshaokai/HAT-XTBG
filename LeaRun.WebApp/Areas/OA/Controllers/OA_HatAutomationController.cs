
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Entity.OA;
using LeaRun.Redis;
using LeaRun.RedisCache;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using LeaRun.WebApp._01_Extension;
using Newtonsoft.Json;
using ServiceStack.Redis.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OA_HatAutomationController : PublicController<OA_HatAutomation>
    {
        /// <summary>
        /// 计算箱单号/送货单号
        /// </summary>
        /// <returns></returns>
        public ActionResult CalculationPL()
        {
            string year = DateTime.Now.Year.ToString(); //年份
            string month = DateTime.Now.Month.ToString(); //月份
            string str1 = year.Remove(0, 2); //取年后2位
            string PL = ""; //箱单号/送货单号
            if (Convert.ToInt32(month) < 10)
            {
                month = "0" + month;
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select PL from OA_HatAutomation where Time = '{0}' order by PL desc", year + month);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                PL = "H" + (Convert.ToInt32(list.Rows[0]["pl"].ToString().Remove(0, 4)) + 1).ToString();
            }
            else
            {
                PL = "H" + str1 + month + "001";
            }
            var json = new
            {
                rows = PL
            };
            return Content(json.ToJson());
        }
        public ActionResult GridPageJsonNew(string KeyValue, string KeWord)
        {
            try
            {
                if (string.IsNullOrEmpty(KeyValue))
                {
                    KeyValue = DateTime.Now.ToString("yyyy-MM-dd");
                }
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select * from OA_HatAutomation WHERE DeliveryDate = '{0}'", KeyValue);
                if (!string.IsNullOrEmpty(KeWord))
                {
                    sb.AppendFormat(@"and Client = '{0}'", KeWord);
                }
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                var Json = new
                {
                    rows = list
                };
                return Content(Json.ToJson());
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void selectFr(string id)
        {
            string sql = string.Format(@" select * from Base_CommonAccessory where CommonAccessoryId='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string filename = Server.UrlDecode(dt.Rows[0]["filename"].ToString());//返回客户端文件名称
            string filepath = Server.UrlDecode(dt.Rows[0]["filepath"].ToString());//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }

            //string sqls = string.Format(@"  select * from Base_CommonAccessory where CommonAccessoryId='{0}'", id);
            //DataTable std = DataFactory.Database().FindTableBySql(sqls);
            //string text = "";
            //if (std.Rows.Count > 0)
            //{
            //    text = "http://localhost:8083" + std.Rows[0]["FilePath"].ToString().Replace("/", "\\").Replace("~", "");
            //}
            //return Content(new JsonMessage { Success = true, Code = "1", Message = text }.ToString());
        }
        [StorageLogin]
        public ActionResult FsEmail(string KeyValue)
        {
            try
            {
                string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:12px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";

                string thStyle = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #57ecff;";

                string tdStyle = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

                string tdStyleNew = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #d0e99f;";
                string tdStyleList = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffff99;";


                StringBuilder se = new StringBuilder();

                se.Append("<table style=\"" + gridtableStyle + "\">");
                se.Append("<tr><td colspan='15' style='font-size:11px' ><h3>1、发货信息如下</br></br></h3></td></tr>");
                se.Append("<th style='" + tdStyleNew + "'>发货日期<br />Delivery Date</th>");
                se.Append("<th style='" + tdStyleNew + "'>快递单号<br />Tracking#</th>");
                se.Append("<th style='" + tdStyleList + "'>客户<br />Client</th>");
                se.Append("<th style='" + tdStyleList + "'>采购订单 <br /> PO #</th>");
                se.Append("<th style='" + tdStyleList + "'>销售订单号<br />SO #</th>");
                se.Append("<th style='" + tdStyleList + "'>产品名称<br />Item</th>");
                se.Append("<th style='" + tdStyleList + "'>客户件号<br />Customer P/N</th>");
                se.Append("<th style='" + thStyle + "'>产品件码<br />HAT P/C</th>");
                se.Append("<th style='" + thStyle + "'>发货数量<br /> Qty </th>");
                se.Append("<th style='" + thStyle + "'>发货单<br />Delivery #</th>");
                se.Append("<th style='" + thStyle + "'>箱单号/送货单号<br />PL#</th>");
                se.Append("<th style='" + thStyle + "'>总重量<br />Weight<br /> kg</th>");
                se.Append("<th style='" + thStyle + "'>总体积<br />Volume<br /> m³</th>");
                se.Append("<th style='" + thStyle + "'>物流/快递<br />Shipper/Express</th>");
                se.Append("</tr>");
                string picture = "";
                string YwFile = "";
                string[] strid = KeyValue.Split(',');
                for (int i = 0; i < strid.Length; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    string sqlSelect = string.Format(@"select CHNRQRUserName from OA_HatAutomation WHERE id='{0}'", strid[i]);
                    DataTable dtSelect = DataFactory.Database().FindTableBySql(sqlSelect);
                    if (dtSelect.Rows[0][0].ToString() != "")
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "已经确认，请勿重复操作！" }.ToString());
                    }
                    StringBuilder updateSql = new StringBuilder(string.Format(@"update OA_HatAutomation set CHNRQR1=1,CHNRQR2=1,CHNRQR3=1,CHNRQR4=1,CHNRQR5=1,CHNRQR6=1,CHNRQR7=1,CHNRQR8=1,CHNRQR9=1,CHNRQR10=1,CHNRQR11=1,CHNRQR12=1,CHNRQR13=1,CHNRQR14=1,CHNRQR15=1,CHNRQR16=1,CHNRQRUserName='{1}',CHNRQRDateTime=getdate() where id='{0}'", strid[i],ManageProvider.Provider.Current().UserName));
                    DataFactory.Database().ExecuteBySql(updateSql);
                    sb.AppendFormat(@"select * from OA_HatAutomation where id = '{0}'", strid[i]);
                    DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
                    if (DataHelper.IsExistRows(List))
                    {
                        for (int u = 0; u < List.Rows.Count; u++)
                        {
                            se.Append("<tr>");
                            se.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(List.Rows[u]["deliverydate"]).ToString("yyyy-MM-dd") + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["tracking"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["client"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["po"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["so"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["item"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["customerpn"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["hatpc"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["qty"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["delivery"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["pl"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["weightkg"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["volume"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["shipper"] + "</td>");
                            se.Append("</tr>");
                            YwFile += !string.IsNullOrEmpty(List.Rows[u]["ywfile"].ToString()) ? List.Rows[u]["ywfile"].ToString() + "," : "无,";
                            string[] str = List.Rows[u]["zp"].ToString().Split(',');
                            for (int k = 0; k < str.Length; k++)
                            {
                                if (str[k] != "")
                                {
                                    picture += "<a href=\"" + str[k] + "\"/>点击查看第"+(k)+"张发货图片</a>|";

                                    //picture += "<img src =\"" + str[k] + "\" width=\"200\"; height=\"180\"/>";
                                }
                            }
                        }
                    }
                    UploadPictures(strid[i]);//本地注释；发布到服务器需要取消注释
                }
                se.Append("</table>");

                List<string> mailsTo = new List<string>();//收件人员
                mailsTo.Add("allan.zhu@herm-archer.com");
                mailsTo.Add("Judy.Sheng@herm-archer.com");
                mailsTo.Add("andre.lin@herm-archer.com");
                List<string> mailsCs = new List<string>(); //抄送人员
                mailsCs.Add("Peter.Tang@herm-archer.com");
                mailsCs.Add("liufu.pan@herm-archer.com");
                mailsCs.Add("PMC@herm-archer.com");
                mailsCs.Add("lan.ji@herm-archer.com");
                mailsCs.Add("lingxian.shen@herm-archer.com");
                mailsCs.Add("yi.yang@herm-archer.com");

                List<string> attement = new List<string>();

                string sqls = string.Format(@"  select * from Base_CommonAccessory where CommonId='{0}-CCX'", KeyValue);
                DataTable std = DataFactory.Database().FindTableBySql(sqls);
                if (std.Rows.Count > 0)
                {
                    for (int i = 0; i < std.Rows.Count; i++)
                    {
                        attement.Add(AppDomain.CurrentDomain.BaseDirectory + std.Rows[i]["FilePath"].ToString().Replace("/", "\\").Replace("~", ""));
                    }

                }
                StringBuilder seNew = new StringBuilder();
             
                for (int i = 0; i < strid.Length; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"select * from OA_HatAutomation where id = '{0}'", strid[i]);
                    DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
                    if (DataHelper.IsExistRows(List))
                    {
                        seNew.Append("<table style=\"" + gridtableStyle + "\">");
                        seNew.Append("<tr><td colspan='15' style='font-size:11px' ><h3>4、出货确认清单(SO:" + List.Rows[0]["so"] + "P/C:" + List.Rows[0]["hatpc"] + "发货数量:" + List.Rows[0]["qty"] + ")</br></br></h3></td></tr>");
                        seNew.Append("<tr><th style='" + tdStyleNew + "'>序号</th>");
                        seNew.Append("<th style='" + tdStyleNew + "'>项目</th>");
                        seNew.Append("<th style='" + tdStyleList + "'>PMC确认情况</th>");
                        seNew.Append("<th style='" + tdStyleList + "'>QA确认情况</th>");
                        seNew.Append("</tr>");
                        int m = 1;
                        for (int u = 1; u < 17; u++)
                        {
                            if (List.Rows[0]["CHNR" + u.ToString()].ToString() != "")
                            {
                                seNew.Append("<tr>");
                                seNew.Append("<td style='" + tdStyle + "'>" + m.ToString() + "</td>");
                                seNew.Append("<td style='" + tdStyle + "'>" + List.Rows[0]["CHNR" + u.ToString()] + "</td>");
                                seNew.Append("<td style='" + tdStyle + "'>已确认</td>");
                                seNew.Append("<td style='" + tdStyle + "'>已确认</td>");
                                seNew.Append("</tr>");
                                m++;
                            }
                        }
                        seNew.Append("<tr>");
                        seNew.Append("<td style='" + tdStyle + "'></td>");
                        seNew.Append("<td style='" + tdStyle + "'></td>");
                        seNew.Append("<td style='" + tdStyle + "'>QA确认人(时间)：</td>");
                        seNew.Append("<td style='" + tdStyle + "'>" + List.Rows[0]["CHNRQRUserName"] + "(" + List.Rows[0]["CHNRQRDateTime"] + ")</td>");
                        seNew.Append("</tr>");
                    }
                }
                
                seNew.Append("</table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailsTo, mailsCs, new string[] { "kyle.sun@herm-archer.com" }, attement, "发货日报（" + DateTime.Now.ToString("yyyy-MM-dd") + "）", se.ToString() + "</br><tr><td colspan='15' style='font-size:11px' ><h3>2、顾客文件随货发运：" + YwFile + "</h3></td></tr>" + "<tr><td><h3>3、发货图片</h3></br>" + picture + "</td></tr>"+ seNew.ToString());
              
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null,null , null, "【PMC】发货信息（40）", se.ToString() + "</br><tr><td colspan='15' style='font-size:11px' ><h3>2,顾客文件随货发运：" + YwFile + "</h3></td></tr>" );
                changeState(strid);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已发送" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "发送失败" }.ToString());
            }

        }

        public ActionResult FsEmailQA(string KeyValue)
        {
            try
            {
                string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:12px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
                string thStyle = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #57ecff;";

                string tdStyle = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

                string tdStyleNew = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #d0e99f;";
                string tdStyleList = @"border-width: 1px;
                        padding: 5px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffff99;";
                StringBuilder se = new StringBuilder();
                se.Append("<table style=\"" + gridtableStyle + "\">");
                se.Append("<tr><td colspan='15' style='font-size:11px' ><h3>确认信息如下</br></br></h3></td></tr>");
                se.Append("<th style='" + tdStyleList + "'>销售订单号<br />SO #</th>");
                se.Append("<th style='" + tdStyleList + "'>产品名称<br />Item</th>");
                se.Append("<th style='" + thStyle + "'>产品件码<br />HAT P/C</th>");
                se.Append("<th style='" + thStyle + "'>发货数量<br /> Qty </th>");
                se.Append("</tr>");
                string[] strid = KeyValue.Split(',');
                for (int i = 0; i < strid.Length; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"select * from OA_HatAutomation where id = '{0}'", strid[i]);
                    DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
                    if (DataHelper.IsExistRows(List))
                    {
                        for (int u = 0; u < List.Rows.Count; u++)
                        {
                            se.Append("<tr>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["so"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["item"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["hatpc"] + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + List.Rows[u]["qty"] + "</td>");
                            se.Append("</tr>");
                        }
                    }
                }
                se.Append("</table>");

                List<string> mailsTo = new List<string>();//收件人员
                mailsTo.Add("yi.yang@herm-archer.com");
                mailsTo.Add("ANNA.ZHENG@herm-archer.com");
                List<string> mailsCs = new List<string>(); //抄送人员
                mailsCs.Add("PMC@herm-archer.com");
                mailsCs.Add("lan.ji@herm-archer.com");
                mailsCs.Add("peter.tang@herm-archer.com");
                StringBuilder seNew = new StringBuilder();
                
               
                for (int i = 0; i < strid.Length; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"select * from OA_HatAutomation where id = '{0}'", strid[i]);
                    DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
                    if (DataHelper.IsExistRows(List))
                    {
                        seNew.Append("<table style=\"" + gridtableStyle + "\">");
                        seNew.Append("<tr><td colspan='15' style='font-size:11px' ><h3>出货确认清单</br></br></h3></td></tr>");
                        seNew.Append("<tr><th style='" + tdStyleNew + "'>序号</th>");
                        seNew.Append("<th style='" + tdStyleNew + "'>项目(SO:" + List.Rows[0]["so"] + "|P/C:" + List.Rows[0]["hatpc"] + "|发货数量:" + List.Rows[0]["qty"] + ")</th>");
                        seNew.Append("<th style='" + tdStyleList + "'>PMC确认情况</th>");
                        seNew.Append("<th style='" + tdStyleList + "'>QA确认情况</th>");
                        seNew.Append("</tr>");
                        int m = 1;
                        for (int u = 1; u < 17; u++)
                        {
                            if (List.Rows[0]["CHNR" + u.ToString()].ToString() != "")
                            {
                                seNew.Append("<tr>");
                                seNew.Append("<td style='" + tdStyle + "'>" + m.ToString() + "</td>");
                                seNew.Append("<td style='" + tdStyle + "'>" + List.Rows[0]["CHNR" + u.ToString()] + "</td>");
                                seNew.Append("<td style='" + tdStyle + "'>已确认</td>");
                                seNew.Append("<td style='" + tdStyle + "'>未确认</td>");
                                seNew.Append("</tr>");
                                m++;
                            }
                        }
                        seNew.Append("<tr>");
                        seNew.Append("<td style='" + tdStyle + "'></td>");
                        seNew.Append("<td style='" + tdStyle + "'></td>");
                        seNew.Append("<td style='" + tdStyle + "'></td>");
                        seNew.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_HatAutomation/FsEmail?KeyValue=" + KeyValue + "'>请点击QA确认</a></td>");
                        //seNew.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_HatAutomation/FsEmail?KeyValue=" + KeyValue + "'>QA确认</a></td>");
                        seNew.Append("</tr>");
                        seNew.Append("</table>");
                    }
                }
               


                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailsTo, mailsCs, new string[] { "kyle.sun@herm-archer.com" }, null, "发货确认清单（" + DateTime.Now.ToString("yyyy-MM-dd") + "）", se.ToString() + "</br>"+seNew.ToString());

                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null,null , null, "【PMC】发货信息（40）", se.ToString() + "</br><tr><td colspan='15' style='font-size:11px' ><h3>2,顾客文件随货发运：" + YwFile + "</h3></td></tr>" );
                changeState(strid);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已发送" }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "发送失败" }.ToString());
            }

        }

        public void changeState(string[] strid)
        {
            for (int i = 0; i < strid.Length; i++)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"update OA_HatAutomation set state = '1' where id = '{0}'", strid[i]);
                int ISok = DataFactory.Database().ExecuteBySql(sb);
            }
        }

        /// <summary>
        /// 保存到本地然后同步到公共盘
        /// </summary>
        /// <param name="KeyValue"></param>
        public void UploadPictures(string KeyValue)
        {
            OA_HatAutomation entity = DataFactory.Database().FindEntity<OA_HatAutomation>(KeyValue);
            string path = "";
            string fielpath = "";
            string[] str = entity.zp.Split(',');
            for (int i = 0; i < str.Length; i++)
            {
                if (!string.IsNullOrEmpty(str[i]))
                {
                    string Year = DateTime.Now.Year.ToString();
                    string month = Convert.ToInt32(DateTime.Now.Month.ToString()) < 10 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
                    string day = Convert.ToInt32(DateTime.Now.Day.ToString()) < 10 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
                    path = "D:\\发货图片\\" + Year + "\\" + entity.Client + "\\" + entity.PL + "\\照片";
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    fielpath = AppDomain.CurrentDomain.BaseDirectory + str[i].Remove(0, 28).Replace('/', '\\');
                    path = path + @"\IMG_" + Year + month + day + "_" + entity.PO + ".jpg";
                    bool isrewrite = true;
                    System.IO.File.Copy(fielpath, path, isrewrite);
                }
            }

        }

        //发送客户满意度调查表
        public ActionResult Satisfaction()
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                IList<string> attachments = new List<string>();
                attachments.Add(basePath + @"Resource\Template\Customer Satisfaction Survey.xls");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Esther@hermarcher.com" }, null, null, attachments, "【汉捷机械】客户满意度调查", "以上附件为顾客满意度调查表");
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已发送" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "发送失败" }.ToString());
                throw;
            }
        }

        public ActionResult SubmitFormBc(string KeyValue, string AccessoryJson)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_HatAutomation Oldentity = null;
                List<OA_HatAutomation> postDataList = AccessoryJson.JonsToList<OA_HatAutomation>();
                OA_HatAutomation entity = new OA_HatAutomation();
                entity.id = postDataList[0].id;
                entity.PL = postDataList[0].PL;
                entity.Delivery = postDataList[0].Delivery;
                entity.Client = postDataList[0].Client;
                entity.SO = postDataList[0].SO;
                entity.PO = postDataList[0].PO;
                entity.HATPC = postDataList[0].HATPC;
                entity.Item = postDataList[0].Item;
                entity.Qty = postDataList[0].Qty;
                entity.Time = postDataList[0].Time;
                entity.DeliveryDate = postDataList[0].DeliveryDate;
                entity.CustomerPN = postDataList[0].CustomerPN;
                entity.Tracking = postDataList[0].Tracking;
                entity.sfile = postDataList[0].sfile;
                entity.WeightKg = postDataList[0].WeightKg;
                entity.Volume = postDataList[0].Volume;
                entity.Shipper = postDataList[0].Shipper;
                entity.YwFile = postDataList[0].YwFile;
                entity.zp = postDataList[0].zp;
                entity.CHNR1 = postDataList[0].CHNR1;
                entity.CHNR2 = postDataList[0].CHNR2;
                entity.CHNR3 = postDataList[0].CHNR3;
                entity.CHNR4 = postDataList[0].CHNR4;
                entity.CHNR5 = postDataList[0].CHNR5;
                entity.CHNR6 = postDataList[0].CHNR6;
                entity.CHNR7 = postDataList[0].CHNR7;
                entity.CHNR8 = postDataList[0].CHNR8;
                entity.CHNR9 = postDataList[0].CHNR9;
                entity.CHNR10 = postDataList[0].CHNR10;
                entity.CHNR11 = postDataList[0].CHNR11;
                entity.CHNR12 = postDataList[0].CHNR12;
                entity.CHNR13 = postDataList[0].CHNR13;
                entity.CHNR14 = postDataList[0].CHNR14;
                entity.CHNR15 = postDataList[0].CHNR15;
                entity.CHNR16 = postDataList[0].CHNR16;
                if (!string.IsNullOrEmpty(entity.id))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                string sdsql = string.Format(@"update Base_FolwGL set 状态='{0}',预计交期='{3}' where 汉捷PC='{1}' and 销售订单='{2}' and 是否关闭 <>'是' ", "交付完成", entity.HATPC, entity.SO, DateTime.Now.ToString());
                //DataFactory.Database().FindTableBySql(sdsql);
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception)
            {

                throw;
            }


        }
        public ActionResult UploadFile(HttpPostedFileBase Filedata)
        {
            try
            {
                FileProperty fileproperty = new FileProperty();
                //没有文件上传，直接返回
                if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
                {
                    return HttpNotFound();
                }
                //获取文件完整文件名(包含绝对路径)
                //文件存放路径格式：/Resource/Document/InformationPublish/{日期}/{guid}.{后缀名}
                //例如：/Resource/Document/InformationPublish/20130913/43CA215D947F8C1F1DDFCED383C4D706.jpg
                string fileGuid = CommonHelper.GetGuid;
                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string uploadDate = DateTime.Now.ToString("yyyyMMdd");
                string virtualPath = string.Format(ConfigHelper.AppSettings("BaseUrl") + "/Resource/tx/rlzy/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
                string virtualPathTemp = string.Format("~/Resource/tx/rlzy/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPathTemp);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    Filedata.SaveAs(fullFileName);
                    fileproperty.Id = fileGuid;
                    fileproperty.Name = Filedata.FileName;
                    fileproperty.Eextension = FileEextension;
                    fileproperty.CreateDate = DateTime.Now;
                    fileproperty.Path = virtualPath;
                    fileproperty.Size = SizeHelper.CountSize(filesize);
                }
                return Content(fileproperty.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

    }
}
