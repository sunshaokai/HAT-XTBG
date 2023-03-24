
using LeaRun.Business;
using LeaRun.Business.OA;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OA_CheckController : PublicController<进料检验清单>
    {
        //
        // GET: /OA/OA_Check/

        public ActionResult checkIndex()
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
        OA_checkbll OA_check = new OA_checkbll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_check.Getdata(keywords, ref jqgridparam);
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

        public ActionResult ExcelImportDialog()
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
                       

                                string sql = string.Format(" INSERT INTO 进料检验清单(进料检验ID, 年, 月, 日, 客户, 供应商名称, 采购订单号, 销售订单_项目号, 批号, 零件名称, 零件型号, 交检数量, 抽检数量, 不合格数量, 检验结论, 缺陷类型, 不合格问题描述, 检验员, 检验用时, 处置结果, 评审人员, 退货数量, 供方报告, 备注, 录入日期) VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}', '{20}', '{21}', '{22}', '{23}', '{24}')",
Guid.NewGuid().ToString(), dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), 
dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][7].ToString(), dt.Rows[i][8].ToString(), 
dt.Rows[i][9].ToString(),  dt.Rows[i][10].ToString(), dt.Rows[i][11].ToString(), dt.Rows[i][12].ToString(),
dt.Rows[i][13].ToString(), dt.Rows[i][14].ToString(),
dt.Rows[i][15].ToString(), dt.Rows[i][16].ToString(), 
dt.Rows[i][17].ToString(), dt.Rows[i][18].ToString(), dt.Rows[i][19].ToString(), dt.Rows[i][20].ToString(), 
dt.Rows[i][21].ToString(), dt.Rows[i][22].ToString(), DateTime.Now.ToString());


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
                string sheetName = "进料检验清单$";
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



    }
}
