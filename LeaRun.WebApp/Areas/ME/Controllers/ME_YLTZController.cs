
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.ME.Controllers
{
    public class ME_YLTZController : PublicController<ME_YLTZ>
    {
        public ActionResult ExcelImportDialog()
        {
            return View();
        }
        public ActionResult exportC(string KeyValue, string DrawingName)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(@"SELECT top 1 l9,l10,l11,l12,l13,l14,l15,l16,l17,l18,l19,l20,l21,l22,l23,l24,l25,l26 FROM ME_DGSRSC order by writetime desc ");
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                for (int i = 0; i < list.Rows.Count; i++)
                {
                    for (int j = 1; j < list.Columns.Count; j++)
                    {
                        if (list.Rows[i][j].ToString() != "")
                        {
                            if (list.Rows[i][j].ToString().Split('|')[2] == list.Rows[i][j].ToString().Split('|')[1])
                            {
                                list.Rows[i][j] = "";
                            }
                            else
                            {
                                list.Rows[i][j] = list.Rows[i][j].ToString().Split('|')[2];
                            }
                        }
                        
                    }
                }
                export(KeyValue, DrawingName, list);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "生成成功，请在邮件中查看！" }.ToString());
            }
            catch(Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "生成失败" }.ToString());
            }
        }
        public void export(string KeyValue, string DrawingName, DataTable list)
        {
            Dictionary<int[], DataTable> di = new Dictionary<int[], DataTable>();
            string name = "";
            if (DataHelper.IsExistRows(list))
            {
                di.Add(new int[] { 2, 4 }, list);
                
            }
            name = DrawingName +"("+ DateTime.Now.ToString("yyyyMMdd")+")";
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\盾构输入输出.xls");
            downFileNewPath = @"~\Resource\Document\hr\" + DrawingName + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + DrawingName + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "盾构输出", null, di);
            
            IList<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            string UserId = ManageProvider.Provider.Current().UserId;
            Base_User UserEntity = DataFactory.Database().FindEntity<Base_User>("UserId", UserId);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { UserEntity.Email }, null, null, attachment, name, null);
        }
        public ActionResult ImportExel()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                
                if (Request.Params["citid"].ToString() == "1")
                {
                    HttpPostedFileBase file = files["filePath1"];//获取上传的文件
                    string fullname = file.FileName;
                    if (fullname != "")
                    {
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
                                ME_DGSRSC entity = new ME_DGSRSC();
                                entity.l1 = dt.Rows[0][0].ToString() + "|" + dt.Rows[0][2].ToString();
                                entity.l2 = dt.Rows[1][0].ToString() + "|" + dt.Rows[1][2].ToString();
                                entity.l3 = dt.Rows[2][0].ToString() + "|" + dt.Rows[2][2].ToString();
                                entity.l4 = dt.Rows[3][0].ToString() + "|" + dt.Rows[3][2].ToString();
                                entity.l5 = dt.Rows[4][0].ToString() + "|" + dt.Rows[4][2].ToString();
                                entity.l6 = dt.Rows[5][0].ToString() + "|" + dt.Rows[5][2].ToString();
                                entity.l7 = dt.Rows[6][0].ToString() + "|" + dt.Rows[6][2].ToString();
                                entity.l8 = dt.Rows[7][0].ToString() + "|" + dt.Rows[7][2].ToString();
                                entity.l9 = dt.Rows[8][0].ToString() + "|" + dt.Rows[8][2].ToString();
                                entity.l10 = dt.Rows[9][0].ToString() + "|" + dt.Rows[9][2].ToString();
                                entity.l11 = dt.Rows[10][0].ToString() + "|" + dt.Rows[10][2].ToString();
                                entity.l12 = dt.Rows[11][0].ToString() + "|" + dt.Rows[11][2].ToString();
                                entity.l13 = dt.Rows[12][0].ToString() + "|" + dt.Rows[12][2].ToString();
                                entity.l14 = dt.Rows[13][0].ToString() + "|" + dt.Rows[13][2].ToString();
                                entity.l15 = dt.Rows[14][0].ToString() + "|" + dt.Rows[14][2].ToString();
                                entity.l16 = dt.Rows[15][0].ToString() + "|" + dt.Rows[15][2].ToString();
                                entity.l17 = dt.Rows[16][0].ToString() + "|" + dt.Rows[16][2].ToString();
                                entity.l18 = dt.Rows[17][0].ToString() + "|" + dt.Rows[17][2].ToString();
                                entity.l19 = dt.Rows[18][0].ToString() + "|" + dt.Rows[18][2].ToString();
                                entity.l20 = dt.Rows[19][0].ToString() + "|" + dt.Rows[19][2].ToString();
                                entity.l21 = dt.Rows[20][0].ToString() + "|" + dt.Rows[20][2].ToString();
                                entity.l22 = dt.Rows[21][0].ToString() + "|" + dt.Rows[21][2].ToString();
                                entity.l23 = dt.Rows[22][0].ToString() + "|" + dt.Rows[22][2].ToString();
                                entity.l24 = dt.Rows[23][0].ToString() + "|" + dt.Rows[23][2].ToString();
                                entity.l25 = dt.Rows[24][0].ToString() + "|" + dt.Rows[24][2].ToString();
                                entity.l26 = dt.Rows[25][0].ToString() + "|" + dt.Rows[25][2].ToString();

                                entity.Create();
                                DataFactory.Database().Insert<ME_DGSRSC>(entity);
                            }
                        }
                    }
                }
                else if (Request.Params["citid"].ToString() == "2")
                {
                    HttpPostedFileBase file = files["filePath"];//获取上传的文件
                    string fullname = file.FileName;
                    if (fullname != "")
                    {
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
                                ME_DGSRSC oldEntity = DataFactory.Database().FindEntityBySql<ME_DGSRSC>("select top 1 * from ME_DGSRSC order by writetime desc");
                                for (int k = 1; k < 27; k++)
                                {
                                    string LZ = GetEntityPropertyValue("l" + k, oldEntity).Split('|')[1];
                                    string[] strList = new string[7];
                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        if (LZ == dt.Rows[i][0].ToString())
                                        {
                                            LZ = dt.Rows[i][1].ToString();
                                            break;
                                        }
                                    }
                                    SetEntityPropertyValue("l" + k, oldEntity, GetEntityPropertyValue("l" + k, oldEntity) + "|" + LZ);
                                }
                                oldEntity.Modify(oldEntity.id);
                                DataFactory.Database().Update(oldEntity);

                                //ME_YLTZ entity = new ME_YLTZ();
                                //entity.kh = dt.Rows[1][5].ToString();
                                //entity.khjm = dt.Rows[2][2].ToString();
                                //entity.lx = dt.Rows[1][2].ToString();
                                //entity.writedate = DateTime.Now;
                                //switch (LZ)
                                //{
                                //    case "1":
                                //        LZ = dt.Rows[i][1].ToString();
                                //        break;
                                //    case "2":
                                //        entity.l2 = dt.Rows[i][1].ToString();
                                //        break;
                                //    case "3":
                                //        entity.l3 = dt.Rows[i][1].ToString();
                                //        break;
                                //    case "4":
                                //        entity.l4 = dt.Rows[i][1].ToString();
                                //        break;
                                //    case "5":
                                //        entity.l5 = dt.Rows[i][1].ToString();
                                //        break;
                                //    case "6":
                                //        entity.l6 = dt.Rows[i][1].ToString();
                                //        break;
                                //    case "7":
                                //        entity.l7 = dt.Rows[i][1].ToString();
                                //        break;
                                //    default:
                                //        break;
                                //}


                                //entity.Create();
                                //repositoryfactory.Repository().Insert(entity);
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

        /// <summary>
        /// 根据列名获取列值
        /// </summary>
        /// <param name="colName"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public static string GetEntityPropertyValue<T>(string colName, T item) where T : new()
        {
            object obj = "";
            Type type = typeof(T);
            var proInfo = type.GetProperty(colName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (proInfo != null)
            {
                obj = proInfo.GetValue(item, null);
            }
            return obj.ToString();
        }
        /// <summary>
        /// 根据列名获取列值
        /// </summary>
        /// <param name="colName"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public static void SetEntityPropertyValue<T>(string colName, T item, string colValue) where T : new()
        {
            Type type = typeof(T);
            var proInfo = type.GetProperty(colName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (proInfo != null)
            {
                proInfo.SetValue(item, colValue, null);
            }
        }
        private static string ConnectionString(string fileName)
        {
            bool isExcel2003 = fileName.EndsWith(".xls");
            string connectionString = string.Format(
                isExcel2003
                    ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\""
                    : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"",
                fileName);
            return connectionString;
        }
        public static DataTable ExcelToDataTable1(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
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
