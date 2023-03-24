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

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using Spire.Xls;
using System.Data.OleDb;
using HAWebMvc.DaoNAdo;
using System.Text.RegularExpressions;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// </summary>
    /// 
    public class Base_PurchaseController : PublicController<Base_Saler>
    {
        Base_PurchaseBll pb = new Base_PurchaseBll();

        public override ActionResult Index()
        {
            return View();
        }

        

        public ActionResult TbExcelData()
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(@"\\10.2.50.67\Prototype\lzx\PR");
                
                List<Base_Purchase> list = new List<Base_Purchase>();
                DirectoryInfo[] dirs = dir.GetDirectories();
                foreach (DirectoryInfo ds in dirs)
                {
                    DirectoryInfo[] directs=ds.GetDirectories();
                    foreach (DirectoryInfo info in directs)
                    {
                        var path = "";
                        foreach (FileInfo file in info.GetFiles("*.xlsx"))
                        {
                            if (file.Name.Length >= 3)
                            {
                                if(file.Name.Substring(0, 3) != "SPR")
                                {
                                    continue;
                                }
                            }
                            var full = file.DirectoryName;
                            var l = file.ToString();
                            path = file.DirectoryName;
                            path = path + "\\" + l;
                            DataAccessManager dam = DataAccessFactory.Create();
                            DataTable dtExport = new DataTable();
                            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, path);
                            try
                            {
                                string sql = "SELECT * FROM [采购申请单$]";
                                DataTable dt = damExcel.ExecuteQueryTable(sql);
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    for (var i = 0; i < dt.Rows.Count; i++)
                                    {
                                        if (dt.Rows[i]["F2"].ToString() == "供应商" || dt.Rows[i]["F2"].ToString() == "选择的供应商")
                                        {
                                            for (var k = i + 1; k < dt.Rows.Count; k++)
                                            {
                                                Base_Purchase pc = new Base_Purchase();
                                                if (dt.Rows[k]["F13"].ToString() == "Currency")
                                                {
                                                    break;
                                                }
                                                pc.name = dt.Rows[6]["F3"].ToString();
                                                pc.PRCode = dt.Rows[3]["F13"].ToString();
                                                pc.applyDate = dt.Rows[10]["F13"].ToString();
                                                pc.xm = dt.Rows[k][0].ToString();
                                                pc.gys = dt.Rows[k]["F2"].ToString();
                                                pc.sl = dt.Rows[k]["F4"].ToString();
                                                pc.dw = dt.Rows[k]["F5"].ToString();
                                                pc.hwms = dt.Rows[k]["F6"].ToString();
                                                pc.yqfq = dt.Rows[k]["F8"].ToString();
                                                pc.kmh1 = dt.Rows[k]["F9"].ToString();
                                                if (!string.IsNullOrEmpty(pc.kmh1))
                                                {
                                                    if (pc.kmh1.Contains(" "))
                                                    {
                                                        pc.kmh2 = pc.kmh1.Split(new char[] { ' ' })[1];
                                                        pc.kmh1 = pc.kmh1.Split(new char[] { ' ' })[0];
                                                    }
                                                }
                                                pc.cbzx = dt.Rows[k]["F11"].ToString();
                                                pc.xmh = dt.Rows[k]["F12"].ToString();
                                                pc.dj = dt.Rows[k]["F13"].ToString();
                                                pc.je = dt.Rows[k]["F14"].ToString().Replace(",", "");
                                                pc.year = ds.Name;
                                                if (!string.IsNullOrEmpty(pc.gys.ToString()))
                                                {
                                                    list.Add(pc);
                                                }
                                            }
                                            break;
                                        }
                                    }
                                }
                            }
                            catch (Exception )
                            {
                                continue;
                            }
                           
                           
                        }
                    }
                }

                StringBuilder sb = new StringBuilder();
                foreach (var entity in list)
                {
                    bool dj = false, je = false;
                    if (Regex.IsMatch(entity.dj.ToString(), @"^[\d]+[\.]?[\d]*$"))
                    {
                        dj = true;
                    }
                    if (Regex.IsMatch(entity.je, @"^[\d]+[\.]?[\d]*$"))
                    {
                        je = true;
                    }
                    sb.Clear();
                    sb.Append(@" declare @count int set @count=(select count(*) from [YZDB_LJQXTBGZS].[dbo].[Base_Purchase] where name='" + entity.name + "' and [PRCode]='" + entity.PRCode + "' and [gys]='" + entity.gys + "' and hwms='" + entity.hwms + "' ");
                    if (je)
                    {
                        sb.Append(@" and je=" + entity.je + "");
                    }
                    sb.AppendFormat(@") if (@count = 0) insert into Base_Purchase([name],[PRCode],[xm],[gys],[sl],[dw],[hwms],[kmh1],[kmh2],[cbzx],[xmh],[year],[applyDate]");
                    if (Regex.IsMatch(entity.dj.ToString(), @"^[\d]+[\.]?[\d]*$"))
                    {
                        dj = true;
                        sb.Append(@",[dj]");
                    }
                    if (Regex.IsMatch(entity.je, @"^[\d]+[\.]?[\d]*$"))
                    {
                        je = true;
                        sb.Append(@",[je]");
                    }
                    //if (IsDateTime(entity.yqfq))
                    //{
                    //    sb.Append(",[yqfq]");
                    //}
                    if (true)
                    {
                        sb.Append(",[yqfq]");
                    }
                    sb.Append(") values (");
                    sb.AppendFormat(@" '{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}'", entity.name, entity.PRCode, entity.xm, entity.gys, entity.sl, entity.dw, entity.hwms, entity.kmh1, entity.kmh2, entity.cbzx, entity.xmh,entity.year,entity.applyDate);
                    if (dj)
                    {
                        sb.AppendFormat(@",{0}", entity.dj);
                    }
                    if (je)
                    {
                        sb.AppendFormat(@",{0}", entity.je);
                    }
                    //if (IsDateTime(entity.yqfq))
                    //{
                    //    sb.Append(",'" + entity.yqfq + "'");
                    //}
                    if (true)
                    {
                        sb.Append(",'" + entity.yqfq + "'");
                    }
                    sb.Append(@") else select count(*) from [YZDB_LJQXTBGZS].[dbo].[Base_Purchase] ");
                    int row = DataFactory.Database().ExecuteBySql(sb);
                }
            }
            catch (Exception )
            {
                //return Content("生成失败");
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "生成失败" }.ToString());
            }
            return Content(new JsonMessage { Success = true, Code = "2", Message = "生成成功" }.ToString());
        }

        public static bool IsDateTime(string StrSource)
        {
            return Regex.IsMatch(StrSource, @"^(((((1[6-9]|[2-9]\d)\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\d|3[01]))|(((1[6-9]|[2-9]\d)\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\d|30))|(((1[6-9]|[2-9]\d)\d{2})-0?2-(0?[1-9]|1\d|2[0-8]))|(((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-)) (20|21|22|23|[0-1]?\d):[0-5]?\d:[0-5]?\d)$ ");
        }

        public ActionResult FindPurchaseData(string keywords,string year, string StartTime, string EndTime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pb.FindPurchaseData(keywords,year, StartTime, EndTime, ref jqgridparam);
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

        public ActionResult ReportForm()
        {
            return View("");
        }


        /// 清空指定的文件夹，但不删除文件夹
        /// </summary>
        /// <param name="dir"></param>
        public static void DeleteFolder(string dir)
        {
            foreach (string d in Directory.GetFileSystemEntries(dir))
            {
                if (System.IO.File.Exists(d))
                {
                    FileInfo fi = new FileInfo(d);
                    if (fi.Attributes.ToString().IndexOf("ReadOnly") != -1)
                        fi.Attributes = FileAttributes.Normal;
                    System.IO.File.Delete(d);//直接删除其中的文件  
                }
                else
                {
                    DirectoryInfo d1 = new DirectoryInfo(d);
                    if (d1.GetFiles().Length != 0)
                    {
                        DeleteFolder(d1.FullName);////递归删除子文件夹
                    }
                    Directory.Delete(d);
                }
            }
        }

        /// <summary>
        /// 公用方法，根据datatable生成锐浪报表所需的xml数据
        /// </summary>
        /// <param name="ListData"></param>
        /// <param name="reportname"></param>
        /// <returns></returns>
        public ActionResult GetCommonXMLData(DataTable ListData, string reportname)
        {
            DeleteFolder(Server.MapPath("~") + "\\Content\\Report\\RLBB");

            string xmlstring = "";
            xmlstring = "<xml>" + '\n';
            int row = 1;
            foreach (DataRow dr in ListData.Rows)
            {
                xmlstring += "<" + reportname + ">" + '\n';
                foreach (DataColumn cl in ListData.Columns)
                {
                    xmlstring += "<" + cl.ColumnName + ">" + dr[cl.ColumnName].ToString() + "</" + cl.ColumnName + ">" + '\n';
                }
                xmlstring += "</" + reportname + ">" + '\n';

                row += 1;
            }
            xmlstring += "</xml>" + '\n';
            xmlstring = xmlstring.Replace("&", "&amp;");
            string xmlFilePath = Server.MapPath("~") + "/Content/Report/RLBB/";

            //Random ran = new Random();
            //int RandKey = ran.Next(1, 999);
            //reportname += RandKey.ToString();

            using (StreamWriter sw = new StreamWriter(xmlFilePath + reportname + ".xml", false, System.Text.Encoding.UTF8))
            {
                sw.Write(xmlstring);
            }
            var JsonData = new
            {
                rows = xmlFilePath + reportname + ".xml",
                repname = reportname
            };
            return Content(JsonData.ToJson());
        }


        public ActionResult GetPurchaseReportData(string indistinct, string year, string StartTime, string EndTime, string reportname)
        {
            DataTable dt = pb.GetPageListPurchase(indistinct,year, StartTime, EndTime);
            ActionResult url = GetCommonXMLData(dt, reportname);
            return url;
        }


    }
}