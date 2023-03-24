
using LeaRun.Business;
using LeaRun.Business.HR;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.Classes;
using LeaRun.Entity.HR;
using LeaRun.Entity.PMC;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Document.Excel;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    public class HR_ReportController : Controller
    {
        //
        // GET: /HR/HR_Report/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult SIndex()
        {
            return View();
        }

        public ActionResult QBIndex()
        {
            return View();
        }
        /// <summary>
        /// 合同到期提醒报表
        /// </summary>
        /// <returns></returns>
        public ActionResult HTDQReport()
        {
            return View();
        }

        /// <summary>
        /// 考勤统计报表
        /// </summary>
        /// <returns></returns>
        public ActionResult KQTJReport()
        {
            return View();
        }

        public ActionResult MFG_Index()
        {
            return View();
        }

        public ActionResult ImportExcelDialog()
        {
            return View();
        }
        public ActionResult OADR()
        {
            return View();
        }
        public ActionResult ImportData()
        {
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase file = files[0];
            string fullName = file.FileName;
            if (fullName.LastIndexOf(".xls") > 0)
            {
                string uploadName = Guid.NewGuid().ToString() + ".xls";
                if (Directory.Exists(Server.MapPath("/Resource/Jason/UploadFile/Questions")))
                {
                    Directory.CreateDirectory(Server.MapPath("/Resource/Jason/UploadFile/Questions"));
                }
                string msg = UploadHelper.FileUpload(file, Server.MapPath("/Resource/Jason/UploadFile/Questions"), uploadName);
            }
            return null;
        }



        public ActionResult DRExcelAS()
        {
            return View();
        }

        public ActionResult ImportExel()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        if (!System.IO.Directory.Exists(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel")))
                        {
                            System.IO.Directory.CreateDirectory(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel"));
                        }
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/"), filename);
                    }
                    DataTable mmDT = ImportExcel.ExcelToDtByNonTitle(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/") + filename);

                    string mmSQL = @"select RealName from Base_User";
                    DataTable mmDT_所有人员 = DataFactory.Database().FindTableBySql(mmSQL);
                    List<string> mmList_所有人员 = new List<string>();
                    foreach (DataRow mmDR in mmDT_所有人员.Rows)
                    {
                        mmList_所有人员.Add(mmDR["RealName"].ToString());
                    }
                    string mm调班班次 = "";
                    string mm调班人员 = "";
                    string mm调班日期 = "";
                    string Device = "";
                    string Manager = "";
                    string Catagory = "";
                    StringBuilder sb = new StringBuilder();
                    string start = Request["start"].ToString();
                    for (int i = 0; i < mmDT.Rows.Count; i++)
                    {
                        DateTime mm开始日期 = Convert.ToDateTime(start);//每一行重新定义开始时间
                        mm调班班次 = mmDT.Rows[i][0].ToString();
                        if (!(mm调班班次 == "白" || mm调班班次 == "中" || mm调班班次 == "夜" || mm调班班次 == "中夜"))
                        {
                            continue;//打包、清洗、包装等、默认白班，不导入
                        }
                        Device = mmDT.Rows[i][1].ToString();
                        Manager = mmDT.Rows[i][2].ToString();
                        Catagory = mmDT.Rows[i][3].ToString();
                        for (int j = 4; j < mmDT.Columns.Count; j++)
                        {
                            if (mmDT.Rows[i][j] != DBNull.Value && !string.IsNullOrWhiteSpace(mmDT.Rows[i][j].ToString()))
                            {
                                if (!mmDT.Rows[i][j].ToString().Contains("/"))
                                {
                                    mm调班人员 = mmDT.Rows[i][j].ToString();

                                    if (mmList_所有人员.Contains(mm调班人员))
                                    {
                                        mm调班日期 = mm开始日期.ToShortDateString();

                                        mmSQL = @"select * from MFG_调班倒班记录 where 调班人员 = '" + mm调班人员 + "' and 调班日期 = '" + mm调班日期 + "'";
                                        DataTable mmDT_旧数据 = DataFactory.Database().FindTableBySql(mmSQL);
                                        if (DataHelper.IsExistRows(mmDT_旧数据))
                                        {
                                            mmSQL = "UPDATE MFG_调班倒班记录 SET Catagory=Catagory+','+'" + Catagory + "',调班班次='" + mm调班班次 + "' WHERE 调班人员 = '" + mm调班人员 + "' and 调班日期 = '" + mm调班日期 + "'";
                                            //mmSQL = "delete from MFG_调班倒班记录 where 调班人员 = '" + mm调班人员 + "' and 调班日期 = '" + mm调班日期 + "' and Catagory='" + Catagory + "'";
                                            DataFactory.Database().ExecuteBySql(sb.Append(mmSQL));
                                            sb.Clear();
                                        }
                                        else
                                        {
                                            mmSQL = "insert into MFG_调班倒班记录 values('" + Guid.NewGuid().ToString() + "','" + mm调班人员 + "','" + mm调班班次 + "','" + mm调班日期 + "','" + Device + "','" + Manager + "','" + Catagory + "')";
                                            DataFactory.Database().ExecuteBySql(sb.Append(mmSQL));
                                            sb.Clear();
                                        }
                                    }
                                }
                                else
                                {
                                    string[] mmStringArrays = mmDT.Rows[i][j].ToString().Split('/');
                                    for (int r = 0; r < mmStringArrays.Length; r++)
                                    {
                                        mm调班人员 = mmStringArrays[r];
                                        if (mmList_所有人员.Contains(mm调班人员))
                                        {
                                            mm调班日期 = mm开始日期.ToShortDateString();

                                            mmSQL = @"select * from MFG_调班倒班记录 where 调班人员 = '" + mm调班人员 + "' and 调班日期 = '" + mm调班日期 + "'";
                                            DataTable mmDT_旧数据 = DataFactory.Database().FindTableBySql(mmSQL);
                                            if (DataHelper.IsExistRows(mmDT_旧数据))
                                            {
                                                mmSQL = "UPDATE MFG_调班倒班记录 SET Catagory=Catagory+','+'" + Catagory + "',调班班次='" + mm调班班次 + "' WHERE 调班人员 = '" + mm调班人员 + "' and 调班日期 = '" + mm调班日期 + "'";
                                                //mmSQL = "delete from MFG_调班倒班记录 where 调班人员 = '" + mm调班人员 + "' and 调班日期 = '" + mm调班日期 + "' and Catagory='" + Catagory + "'";
                                                DataFactory.Database().ExecuteBySql(sb.Append(mmSQL));
                                                sb.Clear();
                                            }
                                            else
                                            {
                                                mmSQL = "insert into MFG_调班倒班记录 values('" + Guid.NewGuid().ToString() + "','" + mm调班人员 + "','" + mm调班班次 + "','" + mm调班日期 + "','" + Device + "','" + Manager + "','" + Catagory + "')";
                                                DataFactory.Database().ExecuteBySql(sb.Append(mmSQL));
                                                sb.Clear();
                                            }
                                        }
                                    }
                                }
                            }
                            mm开始日期 = mm开始日期.AddDays(1);//下一列 加一天
                        }
                    }

                    IsOk = 1;
                }

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "MFG人员调班修改通知(" + DateTime.Now.ToString() + ")", "备注当前是导入Excel做出的、修改日期：" + DateTime.Now.ToString() + "<br/>操作人:" + ManageProvider.Provider.Current().UserName);
            return Content(JsonData.ToJson());
        }

        public ActionResult ImportExelOA()
        {
            string jma = "";
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                  
                }
                else
                {
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        if (!System.IO.Directory.Exists(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel")))
                        {
                            System.IO.Directory.CreateDirectory(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel"));
                        }
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/"), filename);
                    }
                    DataTable mmDT = ImportExcel.ExcelToDtByNonTitle(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/") + filename);
                    string gxs = "";
                    string gxms = "";
                    int num = 0;
                    string ids = "";
                    //string delsql = string.Format(@"delete from [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where mecode='{0}' and gdh='{1}' ", mmDT.Rows[2][4].ToString());
                    //DataFactory.Database().FindTableBySql(delsql);
                    jma = mmDT.Rows[2][4].ToString();
                    for (int i = 7; i < mmDT.Rows.Count; i++)
                    {
                        if (mmDT.Rows[i][0].ToString() != "" || mmDT.Rows[i][1].ToString() != "" || mmDT.Rows[i][2].ToString() != "" || mmDT.Rows[i][3].ToString() != "" || mmDT.Rows[i][4].ToString() != "" || mmDT.Rows[i][5].ToString() != "")
                        {
                            if (mmDT.Rows[i][0].ToString() == "OP04")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 1;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where   devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 1)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 1)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }

                                }
                            }

                            if (mmDT.Rows[i][0].ToString() == "OP05")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 2;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where   devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 2)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 2)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }
                                }
                            }

                            if (mmDT.Rows[i][0].ToString() == "OP10")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 3;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where  devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 3)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 3)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }

                                }
                            }

                            if (mmDT.Rows[i][0].ToString() == "OP20")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 4;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where   devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 4)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 4)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }

                                }
                            }

                            if (mmDT.Rows[i][0].ToString() == "OP30")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 5;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where   devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 5)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 5)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }

                                }
                            }

                            if (mmDT.Rows[i][0].ToString() == "OP40")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 6;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where  devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 6)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 6)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }

                                }
                            }

                            if (mmDT.Rows[i][0].ToString() == "OP50")
                            {
                                gxs = mmDT.Rows[i][0].ToString();
                                gxms = mmDT.Rows[i][1].ToString();
                                num = 7;
                                ids = GuidUtil.NewTimeTagGuid18();
                                string sqls = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Me_Device where  devicedesc like'%{0}%'", mmDT.Rows[i][2].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                                string bh = "";
                                string gzzx = "";
                                if (dt.Rows.Count > 0)
                                {
                                    bh = dt.Rows[0]["device"].ToString();
                                    gzzx = dt.Rows[0]["workcenter"].ToString();
                                }
                                string gx = "";
                                string s1s = string.Format(@"select * from [10.2.50.27].myoa.[dbo].S_Code where CodeGroup='2012' and Name='{0}'", mmDT.Rows[i][0].ToString());
                                DataTable td = DataFactory.Database().FindTableBySql(s1s);
                                if (td.Rows.Count > 0)
                                {
                                    gx = td.Rows[0]["code"].ToString();
                                }
                                string 生产id = "";
                                string gdh = "";
                                string hsql = string.Format(@" select * from PMC_WIP生产计划 where  产品型号='{0}' and (是否关闭<>'是' or 是否关闭 is null)", mmDT.Rows[2][4].ToString());
                                DataTable htd = DataFactory.Database().FindTableBySql(hsql);
                                if (htd.Rows.Count > 0)
                                {
                                    生产id = htd.Rows[0]["生产计划ID"].ToString();
                                    gdh = htd.Rows[0]["工单号"].ToString();
                                }
                                string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingData(ID,MeNumDesc,MeCode,MeNum,Device,AddUser,AddTime,Marks,menum,workcenter,mianid,gdh) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", ids, gxms, mmDT.Rows[2][4].ToString(), "", bh, "201908211530077301", DateTime.Now.ToString(), "1", gx, gzzx, 生产id, gdh);
                                DataFactory.Database().FindTableBySql(sql);
                            }
                            else
                            {
                                if (mmDT.Rows[i][0].ToString() == "" && num == 7)
                                {

                                    if (mmDT.Rows[i][2].ToString() != "" && num == 7)
                                    {
                                        if (mmDT.Rows[i][2].ToString() != "" && mmDT.Rows[i][4].ToString() != "")
                                        {
                                            string sql = string.Format(@"insert into [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail(ID,MeToolId,ToolCode,ToolType,AddUser,AddTime,Marks,Num) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", GuidUtil.NewTimeTagGuid18(), ids, mmDT.Rows[i][2].ToString() + "(" + mmDT.Rows[i][5].ToString() + ")", "2", "201908211530077301", DateTime.Now.ToString(), "1", "1.00");
                                            DataFactory.Database().FindTableBySql(sql);
                                        }
                                    }

                                }
                            }

                        }
                    }

                }
                string updatesql = string.Format(@"select  *  from [10.2.50.27].myoa.[dbo].T_Me_Tool where  mecode='{0}'", jma);
                DataTable sqjs = DataFactory.Database().FindTableBySql(updatesql);
                if (sqjs.Rows.Count > 0)
                {
                    for (int i = 0; i < sqjs.Rows.Count; i++)
                    {
                        updatesql = string.Format(@"update [10.2.50.27].myoa.[dbo].T_Me_ProcessingData set PrepTime='{0}',MeZJTime='{1}',ProdTime='{2}',ScrapRate='{3}'where mecode='{4}' and menum='{5}' ", sqjs.Rows[i]["PrepTime"].ToString(), sqjs.Rows[i]["MeZJTime"].ToString(), sqjs.Rows[i]["ProdTime"].ToString(), sqjs.Rows[i]["ScrapRate"].ToString(), sqjs.Rows[i]["mecode"].ToString(), sqjs.Rows[i]["menum"].ToString());
                        DataFactory.Database().FindTableBySql(updatesql);
                    }
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
              
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = "导入成功！" }.ToString());
        }



        public ActionResult THExcel()
        {
         
            DataTable Result = new DataTable();//导入错误记录表
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                }
                else
                {
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        if (!System.IO.Directory.Exists(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel")))
                        {
                            System.IO.Directory.CreateDirectory(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel"));
                        }
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/"), filename);
                    }

                    DataTable mmDT = ImportExcel.ExcelToDtByNonTitle(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/") + filename);
                    
                    string[] sp;
                    for (int i = 0; i < mmDT.Rows.Count; i++)
                    {
                        if (i > 0)
                        {
                            sp = mmDT.Rows[i][0].ToString().Split(',');
                            stringDic.Add(new int[] { 0 + i, 1 }, sp[1]);
                            stringDic.Add(new int[] { 0 + i, 2 }, sp[0].Trim() + sp[2].Split('.')[0].Trim());
                        }
                    }
                }
                try
                {


                    string filename = "MBOM文件" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称

                    string downFileNewPath = "";//最终下载的路径
                    string fileNewPath = ""; //文件拷贝的目标路径
                    string name = "MBOM文件" + DateTime.Now.ToString("yyyyMMddhhmmss");
                    StringBuilder sb = new StringBuilder();

                    FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\替换模板.xls");
                    downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                    fi1.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcelAutoSheet(fileNewPath, "MBOM", stringDic, null);
                    List<string> attement = new List<string>();
                    attement.Add(fileNewPath);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, attement, "MBOM文件（" + DateTime.Now.ToString("yyyyMMdd") + "）", "");
                    
                }
                catch (Exception )
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message); 
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = "导入成功！" }.ToString());
        }
        public ActionResult DownLoadModel()
        {
            return File(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\人员调班模板.xls", "application/vnd.ms-excel", Url.Encode("人员调班模板.xls"));
        }
        public ActionResult DownLoadModelTo()
        {
            return File(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\工装刀具模版.xls", "application/vnd.ms-excel", Url.Encode("工装刀具模版.xls"));
        }

        public ActionResult GetMFGChangeRecord(string ppStartDate, string ppEndDate, string ppUserName, JqGridParam jqgridparam)
        {
            try
            {
                MFG_调班倒班记录Bll bll = new MFG_调班倒班记录Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetJsonList(ppStartDate, ppEndDate, ppUserName, ref jqgridparam);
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


        public ActionResult MFGChangeRecordForm()
        {
            return View();
        }

        public ActionResult SetMFGChangeRecordForm(string KeyValue)
        {
            MFG_调班倒班记录 entity = DataFactory.Database().FindEntity<MFG_调班倒班记录>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }

        public ActionResult SaveMFGChangeRecordForm(MFG_调班倒班记录 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                StringBuilder sb = new StringBuilder();
                string mmSQL = "select * from MFG_调班倒班记录 where 调班人员 = '" + entity.调班人员 + "' and CONVERT(DATE,调班日期) = '" + entity.调班日期 + "'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                if (DataHelper.IsExistRows(mmDT))
                {
                    //string tsql = string.Format(@"select * from MFG_调班倒班记录 where 调班日期='{0}' and 调班人员='{1}' and Manager='{2}' and Catagory='{3}'", entity.调班日期, entity.调班人员, entity.Manager, entity.Catagory);
                    //DataTable sdt = DataFactory.Database().FindTableBySql(tsql);

                    //if (sdt.Rows.Count > 1)
                    //{
                    //    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：白中夜，此员工已有带班、请勿重复" }.ToString());
                    //}
                    mmSQL = "UPDATE MFG_调班倒班记录 SET Catagory='" + entity.Catagory + "',调班班次='" + entity.调班班次 + "',Manager='" + entity.Manager + "' WHERE 调班人员 = '" + entity.调班人员 + "' and 调班日期 = '" + entity.调班日期 + "'";
                    //mmSQL = "delete from MFG_调班倒班记录 where 调班人员 = '" + entity.调班人员 + "' and 调班日期 = '" + entity.调班日期 + "' and Catagory='" + entity.Catagory + "'";
                    IsOk = DataFactory.Database().ExecuteBySql(sb.Append(mmSQL));
                    sb.Clear();
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> {  "kyle.sun@herm-archer.com" }, null, null, null, "MFG人员调班修改通知(" + DateTime.Now.ToString() + ")", "修改内容：" + entity.调班人员 + "<br/>" + entity.调班日期 + "<br/>修改处" + entity.Catagory + "<br/>" + entity.调班班次 + "<br/>" + entity.Manager + "<br/>操作人:" + ManageProvider.Provider.Current().UserName);
                }
                else
                {

                    entity.Create();
                    IsOk = DataFactory.Database().Insert<MFG_调班倒班记录>(entity);
                }


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        //public ActionResult DeleteChangeRecord(string KeyValue)
        //{
        //    try
        //    {
        //        string mmSQL = "delete from MFG_调班倒班记录 where 调班记录ID= '" + KeyValue + "'";
        //        DataFactory.Database().ExecuteBySql(new StringBuilder(mmSQL));
        //        return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteChangeRecord(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                //直接删除
                IsOk = DataFactory.Database().Delete<MFG_调班倒班记录>(array);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult QbHtmlShow()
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
            StringBuilder sb = new StringBuilder();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>欠班日期</th>");
            sb.Append("<th style='" + thStyle + "'>还班日期</th>");
            sb.Append("<th style='" + thStyle + "'>还班人员</th>");
            sb.Append("</tr>");
            string sql = string.Format(@"select * from HR_QBJL where   ( enddate>=CONVERT(varchar(10),GETDATE(),120) or enddate is null)");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    if (dt.Rows[i]["startdate"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["startdate"]).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }


                    if (dt.Rows[i]["enddate"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["enddate"]).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["messageusersname"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult HtmlShow()
        {
            string sqlHeaders = @"SELECT a.ID,a.UserName,a.Email,a.DeptId,b.DeptName 
                FROM dbo.S_User a INNER JOIN dbo.S_Department b
                ON a.DeptId=b.ID
                WHERE a.Marks='1' AND a.State IN('1','2') AND a.IsHeader='1'";
            DateTime dat = DateTime.Now;
            int max = 0;
            while (max < 21)
            {
                dat = dat.AddDays(1);
                max++;
            }
            string word = dat.ToString("yyyy-MM-dd");
            string time = DateTime.Now.ToString("yyyy-MM-dd");
            string sqlData = @"select * from (
SELECT  dp.EDeptName , u.EUserName + ' ('+ u.UserName + ')' Name ,  dp.ID DeptId,   u.Header ,
                fp.item52 WorkNum , fp.item35 StartDay,  fp.item18 EndDay ,case when fp.item97<=8 then fp.item97 when  item97/(DATEDIFF(DAY,ITEM35,ITEM18)+1)=8 then  item97/(DATEDIFF(DAY,ITEM35,ITEM18)+1)
				else item97   end as item97 ,
				DATEDIFF(DAY, CAST(item35 AS DATE), CAST(item18 AS DATE)) + 1 AllRest , 
                CASE WHEN DATEDIFF(DAY, CAST(item35 AS DATE), GETDATE()) + 1 < 0 
                THEN 0
                ELSE DATEDIFF(DAY, CAST(item35 AS DATE), GETDATE()) + 1 
                END YetDays ,
                fp.item39 RestType , fp.ITEM82 ApprovalType
                FROM    FlowProd.dbo.ART00091374030279573_Ins fp
                INNER JOIN MYOA.dbo.S_User u ON u.WorkNum = fp.item52  AND ( u.[State] = '1'  OR u.[State] = '2' ) AND u.Marks = 1
                INNER JOIN MYOA.dbo.S_Department dp ON dp.ID = u.DeptId AND dp.Marks = 1 
                WHERE   ( ITEM82 in ('主管审批通过','人事确认通过','人事确定餐补完成','代理人确认通过')) 
                AND DATEDIFF(DAY, GETDATE(), CAST(item18 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(item35 AS DATE)) <= 21 
union all
select EDeptName=(select EDeptName from MYOA.dbo.S_Department where ID=(	select DeptId from MYOA.dbo.S_User where WorkNum=ITEM113 )),item54 Name,InsID DeptId,'' Header,ITEM113 WorkNum,ITEM33 StartDay,ITEM33 EndDay,item97,'' item99,'' allrest,'外公务外出' RestType,'人事餐补确认' ApprovalType  from(
SELECT a.item54,a.InsID,a.item55,a.item33,ITEM113,item97=(CONVERT(decimal, case when a.item63='' then CONVERT(decimal, datediff(hour,'2019-12-11 '+a.item46+':'+ a.item48  ,'2019-12-11 '+a.item50+':'+ a.item52 )) else a.item63  end)) from  FlowProd.dbo.ART00191428915005800_Ins a 
  left join  FlowProd.dbo.ART00361547694259986_Ins b on a.item6=b.item86 left join  FlowProd.dbo.ART00351547692453069_Ins c on a.item6=c.item102 
   where DATEDIFF(DAY, GETDATE(), CAST(a.ITEM33 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(a.item33 AS DATE)) <= 21 
   ) t
union all
select EDeptName=(select EDeptName from MYOA.dbo.S_Department where ID=(	select DeptId from MYOA.dbo.S_User where WorkNum=(select WorkNum from MYOA.dbo.S_User where FlowProd.DBO.GET_ZNSTR(Name)like UserName) )),Name,DeptId,Header,WorkNum=(select WorkNum from MYOA.dbo.S_User where FlowProd.DBO.GET_ZNSTR(Name)like UserName),StartDay,EndDay,item97,item99,allrest,RestType,ApprovalType from(

 select '' EDeptName,value1 Name,InsID DeptId,'' Header,ITEM113 WorkNum,ITEM33 StartDay,ITEM33 EndDay,item97,'' item99,'' allrest,'外公务外出' RestType,'人事餐补确认' ApprovalType  from  (
SELECT *
FROM(
    SELECT a.InsID,a.ITEM55,a.item33,a.item113,item97=(CONVERT(decimal, case when a.item63='' then CONVERT(decimal, datediff(hour,'2019-12-11 '+a.item46+':'+ a.item48  ,'2019-12-11 '+a.item50+':'+ a.item52 )) else a.item63  end)),[value] = CONVERT(xml,'<root><v>' + REPLACE(item122, ';', '</v><v>') + '</v></root>') FROM  FlowProd.dbo.ART00191428915005800_Ins a
	 left join  FlowProd.dbo.ART00361547694259986_Ins b on a.item6=b.item86 left join  FlowProd.dbo.ART00351547692453069_Ins c on a.item6=c.item102 
	 where item122!=''

)A
OUTER APPLY(
    SELECT value1 = N.v.value('.', 'varchar(100)') FROM A.[value].nodes('/root/v') N(v)
)B ) s  where DATEDIFF(DAY, GETDATE(), CAST(ITEM33 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(item33 AS DATE)) <= 21  ) t
union all
   select 
   dp.EDeptName , u.EUserName + ' ('+ u.UserName + ')' Name ,  dp.ID DeptId,   u.Header ,
    ITEM2 as WorkNum, ITEM11 as  StartDay,ITEM11 as EndDay,ITEM12 as item97,
	1 as AllRest, 1 as YetDays,
	'调休' as RestType,'人事确认通过' as ApprovalType
                                            from FlowProd.dbo.ART00421513684172713ITEM57 ins
											INNER JOIN MYOA.dbo.S_User u ON u.WorkNum = ins.item2  AND ( u.[State] = '1'  OR u.[State] = '2' ) AND u.Marks = 1
                INNER JOIN MYOA.dbo.S_Department dp ON dp.ID = u.DeptId AND dp.Marks = 1 
											 where (
          SELECT State FROM FlowProd.dbo.task c
  
          where tskid = (
          select TskID from FlowProd.dbo.task b where TskID = (
  
          select top 1 TskID from FlowProd.dbo.Task_ArtIns a where ins.InsID = a.InsID order by TskID desc
          )
        ))= 'complete'  and (issf is null or  issf ='') and ITEM11!='2000-01-01' and ITEM11>='" + time.Replace('-', '/') + @"' and ITEM11<'" + word.Replace('-', '/') + @"' and item12<>0   ) t ORDER BY EDeptName,Name,StartDay";

            DataTable restDt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sqlData);
            DataTable dtHeaders = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sqlHeaders);
            DataTable excelDt = new DataTable();
            excelDt.Columns.Add("DeptName", typeof(string));
            excelDt.Columns.Add("Name", typeof(string));
            excelDt.Columns.Add("WorkNum", typeof(string));
            for (int i = 0; i < 21; i++)
            {
                excelDt.Columns.Add(i.ToString(), typeof(string));
            }
            DateTime today = DateTime.Now.Date;
            DataRow dr = excelDt.NewRow();
            dr["DeptName"] = "部门";
            dr["Name"] = "姓名";
            dr["WorkNum"] = today.AddDays(-1).ToString("MM/dd") + "（" + CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(today.AddDays(-1).DayOfWeek).Substring(2, 1) + "）尚余待休";
            for (int i = 0; i < 21; i++)
            {
                string times = today.AddDays(i).ToString("MM/dd") + "\r\n" + "(" + CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(today.AddDays(i).DayOfWeek).Substring(2, 1) + ")";
                dr[i.ToString()] = times;
            }
            excelDt.Rows.Add(dr);
            DataTable dpExDt = new DataTable();
            GetExcelTable(restDt, excelDt);

            return Content(new JsonMessage { Message = GetStrTable(excelDt) }.ToString());
        }
        private string GetStrTable(DataTable excelDt)
        {
            string tableStyle = @"style='border:1px solid black;border-collapse:collapse;'";
            string headStyle = @"style='border:1px solid black;text-align:center; background-color:#77DDFF;padding: 0 5px;font-weight: bold;'";
            string tdStyle = @"style='border:1px solid black;text-align:center;padding: 0 5px;'";
            StringBuilder strTable = new StringBuilder();
            strTable.AppendFormat("<table {0}>", tableStyle);
            string strSql = "select ConfigurationValue from S_System_Configuration where ID='201810101105010032' or ID='201810101105010033'";
            DataTable restDt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(strSql.ToString());
            Hashtable ht = new Hashtable();
            for (int i = 0; i < excelDt.Rows.Count; i++)
            {
                var dr = excelDt.Rows[i];
                var style = tdStyle;
                if (i == 0)
                {
                    style = headStyle;
                }
                strTable.Append("<tr>");
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["DeptName"]);
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["Name"]);
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["WorkNum"]);
                int m = 1;

                for (int k = 0; k < 21; k++)
                {
                    if (m == 23)
                    {
                        break;
                    }
                    if (ht.Contains(k.ToString()))
                    {
                        continue;
                    }
                    string dsds = dr[k.ToString()].ToString();
                    string Hr = "";
                    int num = 0;
                    if (dsds.Contains("一") || dsds.Contains("二") || dsds.Contains("三") || dsds.Contains("四") || dsds.Contains("五") || dsds.Contains("六") || dsds.Contains("日"))
                    {
                        string Rat = DateTime.Now.ToString("yyyy/") + dr[k.ToString()].ToString().Substring(0, 5);
                        string time = Convert.ToDateTime(Rat).ToString("yyyy-MM-dd");
                        string sqls = string.Format(@"select * from [10.2.50.32].YZDB_LJQXTBGZS.[dbo].S_SelectionDate where HrTime = '{0}'", time);
                        DataTable rows = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sqls);

                        if (rows.Rows.Count > 0)
                        {
                            Hr = rows.Rows[0]["State"].ToString();
                        }
                        num = rows.Rows.Count;
                    }

                    if (!Hr.Contains("法定"))
                    {
                        if (!restDt.Rows[0][0].ToString().Contains(dr[k.ToString()].ToString().Split('(')[0]))
                        {
                            DateTime tvy = DateTime.Now;
                            string vyt = "2019-10-07";
                            string gyname = dr[k.ToString()].ToString();
                            if (tvy < Convert.ToDateTime(vyt))
                            {
                                if (k == 1 || k == 2 || k == 3 || k == 4 || k == 7)
                                {
                                    m++;
                                }
                                else
                                {
                                    strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                                    m++;
                                }
                            }
                            else
                            {
                                string abc = dr[k.ToString()].ToString();
                                strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                                m++;
                            }
                        }



                    }
                    else
                    {
                        if (restDt.Rows[1][0].ToString().Contains(dr[k.ToString()].ToString().Split('(')[0]))
                        {
                            string abc = dr[k.ToString()].ToString();
                            strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                            m++;
                        }
                        else
                        {
                            if (!ht.Contains(k.ToString()))
                            {
                                excelDt.Columns.Remove(k.ToString());
                                ht.Add(k.ToString(), k.ToString());
                            }
                        }
                    }
                }
                strTable.Append("</tr>");
            }
            strTable.Append(@"</table>");

            return strTable.ToString();
        }
        private void GetExcelTable(DataTable restDt, DataTable excelDt)
        {
            DateTime today = DateTime.Now.Date;
            string tmpName = string.Empty;
            DataRow dr = null;
            int num = 0;
            foreach (DataRow restDr in restDt.Rows)
            {
                if (string.IsNullOrEmpty(tmpName) || !tmpName.Equals(restDr["Name"].ToString()))
                {
                    if (dr != null)
                    {
                        num = 0;
                        excelDt.Rows.Add(dr);
                    }
                    dr = excelDt.NewRow();
                    dr["DeptName"] = restDr["EDeptName"].ToString();
                    dr["Name"] = restDr["Name"].ToString();
                    string sqlXjss = string.Format(@"select   (CONVERT(float, item5)+CONVERT(float, item4)+CONVERT(float, item3)+CONVERT(float, item17)) dx from (

SELECT  u.ID , u.UserName , u.WorkNum ,  dp.DeptName ,ISNULL(i2.ITEM12, '-1') ISCreate,insid,item1,item12,item11,
item13=(select SUM(CAST(ITEM12 AS DECIMAL(3,2))) AS WXTB from flowprod.dbo.ART00421513684172713ITEM57 ins where ITEM2=ISNULL(i2.ITEM12, '-1') 
and ITEM11 >=GETDATE()),item14,item10,item8,item15,item7,item6,item5,item4,item3,cast(item17 as decimal(9,2)) as item17,item16,item20,item2,item9    FROM    MYOA.dbo.S_User u           
INNER JOIN MYOA.dbo.S_Department dp ON u.DeptId = dp.ID           LEFT JOIN flowprod.dbo.ART00121374634131153ITEM2 i2 ON u.WorkNum = i2.ITEM12                                                     
AND i2.ITEM20 =  YEAR(GETDATE())     WHERE   u.Marks = 1   and WorkNum='{0}'        AND u.[State] <> 3     ) t", restDr["WorkNum"].ToString());
                    DataTable dtXjss = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sqlXjss);
                    if (DataHelper.IsExistRows(dtXjss))
                    {
                        dr["WorkNum"] = dtXjss.Rows[0][0].ToString();
                    }

                    double istime = Convert.ToDouble(restDr["item97"].ToString());
                    double sum = Convert.ToDouble(restDr["item97"].ToString());

                    for (int i = 0; i < 21; i++)
                    {
                        string isname = restDr["RestType"].ToString().Substring(0, 1);


                        string text = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        if (text != "--")
                        {
                            if (Convert.ToDouble(istime) > 8)
                            {
                                if ((istime - (8 * num)) >= 8)
                                {
                                    sum = 8;
                                    num++;
                                }
                                else
                                {
                                    sum = istime - (8 * num);
                                    num = 0;
                                }
                            }
                        }
                        dr[i.ToString()] = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        dr[i.ToString()] = dr[i.ToString()].ToString().Replace("去", "清仓").Replace("按", "调");

                    }
                    tmpName = restDr["Name"].ToString();
                }
                else
                {
                    DateTime nsd = Convert.ToDateTime(restDr["StartDay"]);
                    int diffDays = new TimeSpan(nsd.Ticks - today.Ticks).Days;
                    num = 0;
                    for (int i = diffDays; i < 21; i++)
                    {
                        double istime = Convert.ToDouble(restDr["item97"].ToString());
                        string isname = restDr["RestType"].ToString().Substring(0, 1);
                        string oldType = dr[i.ToString()].ToString();
                        if (!oldType.Equals("--") && !string.IsNullOrEmpty(oldType))
                        {
                            dr[i.ToString()] = oldType + "," + (IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? restDr["item97"].ToString() + "（" + isname + "）" : "--");
                        }
                        else
                        {
                            double sum = Convert.ToDouble(restDr["item97"].ToString());
                            if (Convert.ToDouble(istime) > 8)
                            {
                                if ((istime - (8 * num)) >= 8)
                                {
                                    sum = 8;
                                    num++;
                                }
                                else
                                {
                                    if (Convert.ToDateTime( restDr["endday"])>DateTime.Now)
                                    {
                                         sum = 8;
                                    }
                                    else
                                    {
                                         num = 0;
                                         sum = istime - (8 * num);
                                    }
                                   
                                   
                                }
                            }
                            dr[i.ToString()] = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        }
                        dr[i.ToString()] = dr[i.ToString()].ToString().Replace("去", "清仓");
                    }
                }

            }
            if (dr != null)
            {
                excelDt.Rows.Add(dr);
            }
        }
        private bool IsRestDay(DateTime today, string start, string end)
        {
            bool flg = false;
            DateTime startDay = Convert.ToDateTime(start);
            DateTime endDay = Convert.ToDateTime(end);
            if (today.CompareTo(startDay) >= 0 && today.CompareTo(endDay) <= 0 && TimeHelper.TimeRestDay(today.ToString("yyyy-MM-dd")))
            {
                flg = true;
            }
            return flg;
        }

    }
}
