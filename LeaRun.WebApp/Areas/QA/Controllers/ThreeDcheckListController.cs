using LeaRun.Business;
using LeaRun.Business.QA;
using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.QA.Controllers
{
    public class ThreeDcheckListController : PublicController<三维扫描台账>
    {
        //
        // GET: /QA/Default1/

        public ActionResult threeIndex()
        {
            return View();
        }


        private static string ConnectionString(string fileName)
        {
            bool isExcel2003 = fileName.EndsWith(".xls");
            string connectionString = string.Format(
                isExcel2003
                    ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=Excel 8.0;"
                    : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES\"",
                fileName);
            return connectionString;
        }
        三维扫描Bll checklist = new 三维扫描Bll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = checklist.Getdata(keywords, ref jqgridparam);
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

        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = checklist.SGetdata(keywords, ref jqgridparam);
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
                DataTable ListData = checklist.STGetdata(keywords, ref jqgridparam);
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

        public ActionResult OA_FromSL()
        {
            return View();
        }

        public ActionResult SExcelImportDialog()
        {
            return View();
        }

        public ActionResult ExcelImportDialog()
        {
            return View();
        }


        public ActionResult ImportExelSD()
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
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDtByNonTitle(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    StringBuilder sqls = new StringBuilder();
                    if (dt.Rows.Count > 0)
                    {
                        string id = "";
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString().Contains("名称") && dt.Rows[i][2].ToString().Contains("零件"))
                            {
                                string del = string.Format(@"delete QA_检具表 where 产品件码 ='{0}'", dt.Rows[3][2].ToString());
                                DataFactory.Database().FindTableBySql(del);
                                id = Guid.NewGuid().ToString();
                                string sql = string.Format(" INSERT INTO QA_检具表(id, 零件名称,顾客名称, 产品件码, 日期) VALUES('{0}','{1}','{2}','{3}','{4}')",
id, dt.Rows[3][0].ToString(), dt.Rows[3][1].ToString(), dt.Rows[3][2].ToString(), dt.Rows[3][3].ToString(),
DateTime.Now.ToString());
                                DataFactory.Database().FindTableBySql(sql);


                            }
                            if (i > 5)
                            {
                                if (dt.Rows[i][0].ToString() != "" && dt.Rows[i][1].ToString() != "" && dt.Rows[i][2].ToString() != "")
                                {
                                    string sql = string.Format(" INSERT INTO QA_检具表To  VALUES('{0}','{1}','{2}','{3}','{4}')",
Guid.NewGuid().ToString(), id, dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString());
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                            }
                        }
                    }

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
            return Content(JsonData.ToJson());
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
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDataTable1(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    StringBuilder sqls = new StringBuilder();
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() != "" || dt.Rows[i][1].ToString() != "" || dt.Rows[i][2].ToString() != "" || dt.Rows[i][3].ToString() != "" || dt.Rows[i][4].ToString() != "" || dt.Rows[i][5].ToString() != "")
                            {

                                //string year = dt.Rows[0][11 + j].ToString().Substring(0, 4);
                                //string metho = dt.Rows[0][11 + j].ToString().Substring(4, 2);
                                //string jen = dt.Rows[i][11 + j].ToString() == "" ? "0" : dt.Rows[i][11 + j].ToString();


                                string sql = string.Format(" INSERT INTO 三维扫描台账(三维扫描ID, 报告编号, 检测项目, 检测日期, 送检单位, 客户零件号, 客户, 销售订单号, 采购订单号,送检批号, 工单号, 零件名称, 零件号, 送检人, 检验员, 备注, 检验结论, 录入日期) VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')",
Guid.NewGuid().ToString(), dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(),
dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][7].ToString(), dt.Rows[i][8].ToString(),
dt.Rows[i][9].ToString(), dt.Rows[i][10].ToString(), dt.Rows[i][11].ToString(), dt.Rows[i][12].ToString(),
dt.Rows[i][13].ToString(), dt.Rows[i][14].ToString(), dt.Rows[i][19].ToString(),
DateTime.Now.ToString());

                                try
                                {
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                catch
                                {
                                    continue;
                                }
                            }
                        }
                    }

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
            return Content(JsonData.ToJson());
        }


        public static DataTable ExcelToDataTable1(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = "三维扫描检验台账$";
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A:W");
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }
        /// <summary>
        /// Excel第一行不当做标题，当做数据
        /// </summary>
        /// <param name="ppFileName"></param>
        /// <returns></returns>
        public static DataTable ExcelToDtByNonTitle(string ppFileName)
        {
            OleDbConnection myConn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ppFileName + ";Extended Properties=\"Excel 8.0; HDR=NO;\"");
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName);
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }



        public ActionResult DbIndex()
        {
            return View();
        }
        public ActionResult DBForm()
        {
            return View();
        }
        public ActionResult GridPageJsonNewTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = checklist.GetPageListTo(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }

        public ActionResult SpGridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = checklist.GetPageListToS(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }

        public virtual ActionResult SubmitFormTo(AI_智能检测核数系统对标 entity, string KeyValue)
        {
            try
            {
                double y1 = Convert.ToDouble(entity.对标一);
                double y2 = Convert.ToDouble(entity.对标二);
                double y3 = Convert.ToDouble(entity.对标三);
                int IsOk = 1;
                string Message = "操作失败!";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    AI_智能检测核数系统对标 oneEntity = DataFactory.Database().FindEntityByWhere<AI_智能检测核数系统对标>(" and id='" + KeyValue + "'");

                    entity.ID = oneEntity.ID;
                    DataFactory.Database().Delete(oneEntity);
                    DataFactory.Database().Insert(entity);
                    Message = "修改成功!";
                }
                else
                {
                    entity.ID = Guid.NewGuid().ToString();
                    DataFactory.Database().Insert(entity);
                    Message = "新增成功!";
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：对标值必须为数值!" }.ToString());
            }
        }


        public ActionResult SetFormTo(string KeyValue)
        {
            AI_智能检测核数系统对标 entity = DataFactory.Database().FindEntityByWhere<AI_智能检测核数系统对标>(" and id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        public ActionResult DeleteSCJH(string KeyValue)
        {
            string sql = string.Format(@"delete from AI_智能检测核数系统对标 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功!" }.ToString());
        }


        public ActionResult LPHXZ()
        {
            return View();
        }

        public ActionResult FSEmail(string KeyValue, string y1, string y2, string y3)
        {
            string[] str = KeyValue.Split(',');
            for (int k = 0; k < str.Length; k++)
            {
                #region 为对标前
                string zhsj = string.Format(@" select y1,y2,y3,CONVERT(float, zdz)*0.001 zdza,0.001 lb  from (
							 	 select *,CONVERT(float,值一)*0.001 as y1,CONVERT(float,值二)*0.001 as y2,CONVERT(float,值三)*0.001 as y3,(case when 值一>值二 and 值一>值三 then 值一 when 值二>值一 and 值二>值三 then 值二 else 值三 end) zdz
                               from AI_智能检测核数系统 where 料盘号='{0}'
								 ) t
								  order by num asc", str[k]);
                DataTable dt = DataFactory.Database().FindTableBySql(zhsj);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dt.Rows[i]["lb"] = MaxType(Convert.ToDouble(dt.Rows[i]["zdza"]));
                    }
                    string filename = "圆度测量" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称

                    string downFileNewPath = "";//最终下载的路径
                    string fileNewPath = ""; //文件拷贝的目标路径
                    Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
                    Dictionary<int[], string> di1 = new Dictionary<int[], string>();
                    string name = "圆度测量" + DateTime.Now.ToString("yyyyMMddhhmmss");
                    StringBuilder sb = new StringBuilder();
                    di1.Add(new int[] { 0, 1 }, str[k]);
                    di1.Add(new int[] { 0, 3 }, DateTime.Now.ToString("yyyy-MM-dd"));
                    di1.Add(new int[] { 0, 5 }, DateTime.Now.ToString("HH:mm:ss"));
                    di2.Add(new int[] { 3, 1 }, dt);


                    #endregion

                    string gsql = string.Format(@"   select y1,y2,y3,(case when y1>y2 and y1>y3 then y1 when y2>y1 and y2>y3 then y2 else y3 end) zdz,0.001 lb  from (
							 	 select *,CONVERT(float,值一)*0.001+{0} as y1,CONVERT(float,值二)*0.001+{1} as y2,CONVERT(float,值三)*0.001+{2} as y3
                               from AI_智能检测核数系统 where 料盘号='{3}'
								 ) t
								  order by num asc", y1, y2, y3, str[k]);
                    DataTable ddt = DataFactory.Database().FindTableBySql(gsql);
                    for (int i = 0; i < ddt.Rows.Count; i++)
                    {
                        ddt.Rows[i]["lb"] = MaxType(Convert.ToDouble(ddt.Rows[i]["zdz"]));
                    }
                    di2.Add(new int[] { 3, 9 }, ddt);
                    FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\圆度测量对标模板.xls");
                    downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                    fi1.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
                    List<string> attement = new List<string>();
                    attement.Add(fileNewPath);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, attement, "【对标】-圆度仪对标数据(" + DateTime.Now.ToString("MMddhh") + ")", "HI Team<br/>附件是料盘为：" + str[k] + "圆度仪对标报告。");
                    Thread.Sleep(1000);
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功!" }.ToString());
        }


        public string MaxType(double type)
        {
            string num = "0";
            if (type <= 0.0020)
            {
                num = "1";
            }
            if (type > 0.0020 && type <= 0.0025)
            {
                num = "2";
            }
            if (type > 0.0025 && type <= 0.0030)
            {
                num = "3";
            }
            if (type > 0.0030 && type <= 0.0035)
            {
                num = "4";
            }
            if (type > 0.0035 && type <= 0.0040)
            {
                num = "5";
            }
            if (type > 0.0040)
            {
                num = "6";
            }
            return num;
        }

        public ActionResult XXLRIndex()
        {
            return View();
        }

    }
}
