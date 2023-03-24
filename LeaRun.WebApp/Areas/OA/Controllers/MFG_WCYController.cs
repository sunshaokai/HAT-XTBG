using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Text;
using LeaRun.Repository;

using LeaRun.Entity.OA;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// MFG_QXY[MFG-切削液管理]控制器
    /// </summary>
    public class MFG_WCYController : PublicController<MFG_WCY>
    {
        MFG_WCYBll mfg_qxybll = new MFG_WCYBll();
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mfg_qxybll.GetPageList(keywords, ref jqgridparam);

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
        public ActionResult STGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mfg_qxybll.OAGetPageList(keywords, ref jqgridparam);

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
        public ActionResult ReportSBForm()
        {
            return View("");
        }

        public ActionResult OA_FromSL()
        {
            return View();
        }
          public ActionResult OA_FromSLX()
        {
            return View();
        }
        public ActionResult SDDelete(string KeyValue)
        {
            string sql = string.Format(@" delete from 协同_保养记录表 where id='{0}'",KeyValue);
            DataFactory.Database().FindTableBySql(sql);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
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
                    string val = dr[cl.ColumnName].ToString();
                    if (dr[cl.ColumnName].ToString().Contains("0:00:00"))
                    {
                        val = Convert.ToDateTime(dr[cl.ColumnName].ToString()).ToShortDateString();
                    }
                    xmlstring += "<" + cl.ColumnName + ">" + val + "</" + cl.ColumnName + ">" + '\n';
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


        public ActionResult GetQXYReportData(string year, string reportname)
        {
            DataTable dt = mfg_qxybll.GetPageListByYear();
            ActionResult url = GetCommonXMLData(dt, reportname);
            return url;
        }
        /// <summary>
        /// 调取工艺工装数据
        /// </summary>
        /// <param name="ListData"></param>
        /// <param name="reportname"></param>
        /// <returns></returns>
        /// 
        public ActionResult GetSBReportData(string indistinct, string reportname)
        {
            DataTable da = mfg_qxybll.GetSbList(indistinct);

            foreach (DataRow item in da.Rows)
            {
                string[] strArr = item["ToolCode"].ToString().Split('(');
                if (strArr != null && strArr.Length >= 1)
                {
                    item["ToolCode"] = strArr[0];
                }
            }

            DataTable dt = new DataTable("cart");
            dt.Columns.Add(new DataColumn("TemplateName", typeof(string)));
            dt.Columns.Add(new DataColumn("MeCode", typeof(string)));
            dt.Columns.Add(new DataColumn("MeNum", typeof(string)));
            dt.Columns.Add(new DataColumn("MeNumDesc", typeof(string)));
            dt.Columns.Add(new DataColumn("ToolCode", typeof(string)));
            dt.Columns.Add(new DataColumn("Comments", typeof(string)));
            dt.Columns.Add(new DataColumn("FormatSpecification", typeof(string)));
            dt.Columns.Add(new DataColumn("CellFormat", typeof(string)));
            if (da.Rows.Count > 0)
            {
                for (int i = 0; i < da.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    if (i == 0)
                    {
                        DataRow dd = dt.NewRow();
                        dd["TemplateName"] = da.Rows[i]["TemplateName"];
                        dd["MeCode"] = da.Rows[i]["MeCode"];
                        dd["MeNum"] = da.Rows[i]["MeNum"];
                        dd["MeNumDesc"] = da.Rows[i]["MeNumDesc"];
                        dd["ToolCode"] = da.Rows[i]["DeviceDesc"];
                        dd["FormatSpecification"] = da.Rows[i]["Ggxh"];
                        dd["CellFormat"] = da.Rows[i]["Sbbh"];
                        dt.Rows.Add(dd);
                        string a = da.Rows[i]["ToolCode"].ToString();
                        if (da.Rows[i]["ToolCode"].ToString() != "" && da.Rows[i]["ToolCode"].ToString() != null)
                        {
                            dr["TemplateName"] = da.Rows[i]["TemplateName"];
                            dr["MeCode"] = da.Rows[i]["MeCode"];
                            dr["MeNum"] = da.Rows[i]["MeNum"];
                            dr["MeNumDesc"] = da.Rows[i]["MeNumDesc"];
                            dr["ToolCode"] = da.Rows[i]["ToolCode"];
                            dr["Comments"] = da.Rows[i]["Comments"];
                            dr["FormatSpecification"] = da.Rows[i]["FormatSpecification"];
                            dr["CellFormat"] = da.Rows[i]["CellFormat"];
                            dt.Rows.Add(dr);
                        }
                    }
                    else if (da.Rows[i]["MeNumDesc"].ToString() != da.Rows[i - 1]["MeNumDesc"].ToString())
                    {
                        DataRow dd = dt.NewRow();
                        dd["TemplateName"] = da.Rows[i]["TemplateName"];
                        dd["MeCode"] = da.Rows[i]["MeCode"];
                        dd["MeNum"] = da.Rows[i]["MeNum"];
                        dd["MeNumDesc"] = da.Rows[i]["MeNumDesc"];
                        dd["ToolCode"] = da.Rows[i]["DeviceDesc"];
                        dd["FormatSpecification"] = da.Rows[i]["Ggxh"];
                        dd["CellFormat"] = da.Rows[i]["Sbbh"];
                        dt.Rows.Add(dd);
                        string a = da.Rows[i]["ToolCode"].ToString();
                        if (da.Rows[i]["ToolCode"].ToString() != "" && da.Rows[i]["ToolCode"].ToString() != null)
                        {
                            dr["TemplateName"] = da.Rows[i]["TemplateName"];
                            dr["MeCode"] = da.Rows[i]["MeCode"];
                            dr["MeNum"] = da.Rows[i]["MeNum"];
                            dr["MeNumDesc"] = da.Rows[i]["MeNumDesc"];
                            dr["ToolCode"] = da.Rows[i]["ToolCode"];
                            dr["Comments"] = da.Rows[i]["Comments"];
                            dr["FormatSpecification"] = da.Rows[i]["FormatSpecification"];
                            dr["CellFormat"] = da.Rows[i]["CellFormat"];
                            dt.Rows.Add(dr);
                        }
                    }
                    else if (da.Rows[i]["MeNumDesc"].ToString() == da.Rows[i - 1]["MeNumDesc"].ToString())
                    {
                        dr["TemplateName"] = da.Rows[i]["TemplateName"];
                        dr["MeCode"] = da.Rows[i]["MeCode"];
                        dr["MeNum"] = da.Rows[i]["MeNum"];
                        dr["MeNumDesc"] = da.Rows[i]["MeNumDesc"];
                        dr["ToolCode"] = da.Rows[i]["ToolCode"];
                        dr["Comments"] = da.Rows[i]["Comments"];
                        dr["FormatSpecification"] = da.Rows[i]["FormatSpecification"];
                        dr["CellFormat"] = da.Rows[i]["CellFormat"];
                        dt.Rows.Add(dr);
                    }
                }
            }
            ActionResult url = GetCommonXMLData(dt, reportname);
            return url;
        }

        public ActionResult download(string KeyValue)
        {
            string filepath = "";//文件虚拟路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select FileSaveName,FilePath,FileName from [10.2.50.27].MYOA.dbo.S_File where ObjId = '{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                filepath = "http://oa.herm-archer.com" + list.Rows[0]["filepath"].ToString() + list.Rows[0]["filesavename"].ToString();
            }
            var josn = new
            {
                rows = filepath
            };
            return Content(josn.ToJson());
        }

        public ActionResult FormNew()
        {
            ViewBag.userid = ManageProvider.Provider.Current().UserId;
            ViewBag.username = ManageProvider.Provider.Current().UserName;
            return View("Form");
        }

        public ActionResult Email()
        {
            string strJson = "";
            try
            {

                StringBuilder sb = new StringBuilder();
                sb.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                sb.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"2\"{0}><b>Hi Team,当你（妳）看到以下数据时，交办任务已完成请核实！</b></td></tr>", " style='border:1 solid;color:red'");
                sb.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>XXX件号生产工艺相关绿灯已经准备好，请自行进入协同办公-MFG管理-设备工装清单中下载</td></tr>", " style='border:1 solid;'");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Allan.zhu@herm-archer.com","liufu.pan@herm-archer.com"
                        }, null, null, null, "【任务反馈】" + ManageProvider.Provider.Current().UserName + "完成了一个任务内容，请注意查收！",
                                              sb.ToString());
                sb.Append("</table>");
                //    }
                //}
            }
            catch (Exception)
            {

            }
            finally
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("update oa_swjb set isemail = 1 where id = '123'"));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                strJson = success.ToJson();

            }
            return Content(strJson);
        }

        public ActionResult WDIndex()
        {
            return View();
        }
        public ActionResult BindShow()
        {
            string sql = string.Format(@"SELECT DeviceName ,COUNT(*) as num FROM rsmonitor.dbo.[tbalarm] GROUP BY DeviceName");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }
        public ActionResult BindShowTo(string type, string time, string tj, string px)
        {
            //recordtime >= dateadd(hh,-2,getdate())
            string sql = string.Format(@" select {2} *,
   case when LAG(Tem) OVER(ORDER BY RecordTime) > Tem then '下降'
   when LAG(Tem) OVER(ORDER BY RecordTime) < Tem then '上升'
   when LAG(Tem) OVER(ORDER BY RecordTime) = Tem then '平稳'
   else ''
   end as 'state'
   ,
   DATEADD(SECOND, case when LAG(Tem) OVER(ORDER BY RecordTime) > Tem then (Tem-19.00)/((LAG(Tem) OVER(ORDER BY RecordTime)) - Tem) * 300
   when LAG(Tem) OVER(ORDER BY RecordTime) < Tem then (25.00-Tem)/(Tem - (LAG(Tem) OVER(ORDER BY RecordTime))) * 300
   when LAG(Tem) OVER(ORDER BY RecordTime) = Tem then 0
   else 0
   end , RecordTime)as 'yc' from rsmonitor.dbo.tbhistory where    CONVERT(varchar(10),RecordTime,120)>='{0}' and  DeviceName='{1}'  order by RecordTime {3} ", time, type, tj, px);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }

        public ActionResult BindShowNew(string type, string player, string tj, string px)
        {
            string sql = string.Format(@" select {2} * from rsmonitor.dbo.tbhistory where    CONVERT(varchar(10),RecordTime,120)>='{0}' and  CONVERT(varchar(10),RecordTime,120)<dateadd(day, 1, '{0}')    ", player, tj, px);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }
        public ActionResult BindShowToo()
        {
            //sql 先分组在排序
            string sql = string.Format(@"select  DeviceName from rsmonitor.dbo.tbhistory where DeviceName is not null group by DeviceName");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFormPMCJHJH(string KeyValue)
        {
            协同_保养记录表 entity = DataFactory.Database().FindEntity<协同_保养记录表>(KeyValue);
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult SubmitFormZKData(协同_保养记录表 entity, string KeyValue,string sid)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
             
                if (!string.IsNullOrEmpty(KeyValue) && KeyValue != "null")
                {
                    协同_保养记录表 Oldentity = DataFactory.Database().FindEntity<协同_保养记录表>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    entity.bid = Oldentity.bid;
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.bid = sid;
                    IsOk = DataFactory.Database().Insert(entity);
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SysLogBll.Instance.WriteLog(null, entity, OperationType.Update, IsOk.ToString(), Message);
                }
                else
                {
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}