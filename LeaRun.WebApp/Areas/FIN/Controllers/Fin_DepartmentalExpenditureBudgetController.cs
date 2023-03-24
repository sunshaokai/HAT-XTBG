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
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FIN.Controllers
{
    /// <summary>
    /// Fin_DepartmentalExpenditureBudget[部门支出预算]控制器
    /// </summary>
    public class Fin_DepartmentalExpenditureBudgetController : PublicController<Fin_DepartmentalExpenditureBudget>
    {
        #region 部门支出预算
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
        public ActionResult BIndex()
        {
            return View();
        }

        public ActionResult FIndex()
        {
            return View();
        }


        public ActionResult Show()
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
            string sql = string.Format(@"select * from (
select d.name as 流程名称,c.Name as 当前节点,CONVERT(VARCHAR(20),DATEADD(SECOND,CAST(StartTime as bigint)/1000+28800,'1970-01-01'),120) as kssj,b.UserName,'进行中' as state from [10.2.50.27].FlowProd.dbo.Task a 
left join [10.2.50.27].FlowProd.dbo.Mem_GenInf b on a.memid=b.MemID 
left join [10.2.50.27].FlowProd.dbo.Pro_GenInf c on a.ProID=c.ProID
left join [10.2.50.27].FlowProd.dbo.Project d on c.PrjID=d.PrjID
WHERE STATE ='running' and d.name not in ('扒底（8D）','设计工作需求申请','工程变更通知申请')
) as t
order by kssj ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>流程名称</th>");
                sb.Append("<th style='" + thStyle + "'>开始时间</th>");
                sb.Append("<th style='" + thStyle + "'>耗时（天）</th>");
                sb.Append("<th style='" + thStyle + "'>处理人</th>");
                sb.Append("<th style='" + thStyle + "'>状态</th>");
                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["流程名称"] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["kssj"] + "</td>");
                    TimeSpan ts = DateTime.Now - Convert.ToDateTime(dt.Rows[i]["kssj"]);
                    sb.Append("<td style='" + tdStyle + "'>" + Math.Round(ts.TotalDays, 2) + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["UserName"] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["state"] + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");
            return Content(new JsonMessage { Message =sb.ToString() }.ToString());
        }
        public ActionResult GridPageJsonNew(string year, string yue, string playear)
        {
            string sqls = "";
            string code = ManageProvider.Provider.Current().DepartmentCode;
            //if (code != "" && code != null)
            //{
            //    sqls = "and sycbzx='" + code + "'";
            //}
            //else
            //{

            //}
            if (year != "" && year != null)
            {
                sqls += " and zfyear='" + year + "'";
            }
            if (yue != "" && yue != null)
            {
                sqls += " and zfmonth='" + yue + "'";
            }
            if (playear != "" && playear != null)
            {
                sqls += " and sycbzx='" + playear + "'";
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("select id,zqmc,lx,yjkm,fygsk,xsx,kfx,zcxm,sl,ytsm,sycbzx,zfyear,zfmonth,zfje,ejfydm,ejfymc from Fin_DepartmentalExpenditureBudget where 1=1 {0}", sqls);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            return Content(dt.ToJson());
        }
        public ActionResult DRExcel()
        {
            return View();
        }
        public ActionResult OffDelete(string KeyValue)
        {
            string Message = "删除失败!";
            try
            {
                string Codenum = "0";
                StringBuilder sb = new StringBuilder();
                StringBuilder ssb = new StringBuilder();
                sb.AppendFormat(@"delete from Fin_DepartmentalExpenditureBudget where id = '{0}'", KeyValue);
                int succesdate = DataFactory.Database().ExecuteBySql(sb);
                if (succesdate > 0)
                {
                    Codenum = "1";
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
        /// <summary>
        /// 导入Excel
        /// </summary>
        /// <returns></returns>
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
                                string sql = string.Format("insert into Fin_DepartmentalExpenditureBudget(id,zqmc,drr,drcbzx,lx,ejfydm,ejfymc,xsx,kfx,zcxm,ytsm,sycbzx,sl,zfyear,zfmonth,zfje) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')", Guid.NewGuid().ToString(), dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][7].ToString(), dt.Rows[i][8].ToString(), dt.Rows[i][9].ToString(), dt.Rows[i][10].ToString(), dt.Rows[i][11].ToString(), dt.Rows[i][12].ToString(), dt.Rows[i][13].ToString(), dt.Rows[i][14].ToString());
                                DataFactory.Database().FindTableBySql(sql);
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
        public ActionResult bind()
        {
            string sql = string.Format(@"select Name from OA_Budgetcycle where state='进行中'");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }

        public void Exportdatamb()
        {
            string filepath = "~/Resource/Document/Common/GGAD/部门支出预算模版.xls";
            string filename = "部门支出预算模版.xls";
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public void Exportdatambto()
        {
            string filepath = "~/Resource/Document/Common/GGAD/摊销模版.xls";
            string filename = "摊销模版.xls";
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public void Exportdatambtoo()
        {
            string filepath = "~/Resource/Document/Common/GGAD/销售计划预算.xls";
            string filename = "销售计划预算.xls";
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        public void Exportdata(string year, string yue)
        {
            //DateTime ye = Convert.ToDateTime(Year);
            //DateTime isyear = ye.AddMonths(-1);
            string filename = "部门预算" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string sql = string.Format(@"select  Name,StartYear+'-'+StartMonth+'-01' as sta,EndYear+'-'+EndMonth+'-01' as ends from OA_Budgetcycle where id ='{0}'", year);
            DataTable dtt = DataFactory.Database().FindTableBySql(sql);
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string sqls = string.Format(@"select zqmc,lx,yjkm,fygsk,xsx,kfx,zcxm,sl,ytsm,sycbzx,zfyear+'-'+zfmonth as nian,zfje from (
select distinct a.sycbzx,a.fygsk,a.yjkm,b.xsx,b.kfx,b.zcxm,b.sl,b.ytsm,b.zqmc,b.lx,b.zfyear,b.zfmonth,b.zfje  from  Fin_DepartmentalExpenditureBudget a

left join Fin_DepartmentalExpenditureBudget b on a.sycbzx=b.sycbzx and a.fygsk=b.fygsk and a.yjkm =b.yjkm where 1=1 
) a   where zqmc like'%{0}%'   order by sycbzx", dtt.Rows[0]["Name"].ToString());
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);

            DateTime date1 = DateTime.Parse(dtt.Rows[0]["sta"].ToString());
            DateTime date2 = DateTime.Parse(dtt.Rows[0]["ends"].ToString());
            //int months1 = date2.Month - date1.Month;
            int months1 = (int)(date2 - date1).Days / 30;

            for (int i = 0; i < months1; i++)
            {
                if (date1 != date2)
                {
                    string namess = date1.ToString("yyyy-MM");
                    di1.Add(new int[] { 1, 11 + i }, namess);
                    date1 = date1.AddMonths(1);
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        string nian = Convert.ToDateTime(dt.Rows[j]["nian"].ToString()).ToString("yyyy-MM");
                        if (nian == namess)
                        {
                            di1.Add(new int[] { 2 + j, 12 + i }, dt.Rows[j]["zfje"].ToString());
                        }
                        di1.Add(new int[] { 2 + j, 0 }, dt.Rows[j]["zqmc"].ToString());
                        di1.Add(new int[] { 2 + j, 1 }, dt.Rows[j]["lx"].ToString());
                        di1.Add(new int[] { 2 + j, 2 }, dt.Rows[j]["yjkm"].ToString());
                        di1.Add(new int[] { 2 + j, 3 }, dt.Rows[j]["fygsk"].ToString());
                        di1.Add(new int[] { 2 + j, 4 }, dt.Rows[j]["xsx"].ToString());
                        di1.Add(new int[] { 2 + j, 5 }, dt.Rows[j]["kfx"].ToString());
                        di1.Add(new int[] { 2 + j, 6 }, dt.Rows[j]["zcxm"].ToString());
                        di1.Add(new int[] { 2 + j, 7 }, dt.Rows[j]["sl"].ToString());
                        di1.Add(new int[] { 2 + j, 8 }, dt.Rows[j]["ytsm"].ToString());
                        di1.Add(new int[] { 2 + j, 9 }, dt.Rows[j]["sycbzx"].ToString());
                    }
                }
                else
                {

                }
            }


            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\部门预算.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "pass", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        #endregion
        #region 财务摊销

        public ActionResult T_Index()
        {
            return View();
        }
        public ActionResult SDRExcel()
        {
            return View();
        }
        public ActionResult XSExcel()
        {
            return View();
        }
        public ActionResult SubjectForm()
        {
            return View();
        }
        public ActionResult SubjectFromTo()
        {
            return View();
        }
        public ActionResult GridPageJsonNewTo(string year, string yue, string playear)
        {
            string sqls = "";
            string code = ManageProvider.Provider.Current().DepartmentCode;
            //if (code != "" && code != null)
            //{
            //    sqls = "and sycbzx='" + code + "'";
            //}
            //else
            //{

            //}
            if (year != "" && year != null)
            {
                sqls += " and SYKSN='" + year + "'";
            }
            if (yue != "" && yue != null)
            {
                sqls += " and SYKSY='" + yue + "'";
            }
            if (playear != "" && playear != null)
            {
                sqls += " and Y_DRCBZX='" + playear + "'";
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select a.id,Y_ZQMC,Y_DRR,Y_DRCBZX,Y_LX,Y_YJKM,Y_FYGSKM,Y_XSXM,Y_KFXM,Y_ZCXM,Y_YTSM,SYKSN,
                            SYKSY, SYJSN, SYJSY, SYCBZX, SL, ZFSJ, ZFJE from Base_BmtxYs a
                  left join Base_BmtxYs_To b on a.id = b.bid
                     where 1 =1 {0}", sqls);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            return Content(dt.ToJson());
        }

        /// <summary>
        /// 导入Excel
        /// </summary>
        /// <returns></returns>
        public ActionResult ImportExelTo()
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
                    dt = ExcelToDataTableTo(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    if (dt.Rows.Count > 0)
                    {


                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string id = Guid.NewGuid().ToString();
                            if (dt.Rows[i][0].ToString() != "" || dt.Rows[i][1].ToString() != "")
                            {
                                string sql = string.Format(@"insert into Base_BmtxYs values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')", id, dt.Rows[i][0].ToString(),
                               dt.Rows[i][1].ToString(),
                               dt.Rows[i][2].ToString(),
                               dt.Rows[i][3].ToString(),
                               dt.Rows[i][4].ToString(),
                               dt.Rows[i][5].ToString(),
                               dt.Rows[i][6].ToString(),
                               dt.Rows[i][7].ToString(),
                               dt.Rows[i][8].ToString(),
                               dt.Rows[i][9].ToString()
                               );
                                string sqls = string.Format(@"insert into Base_BmtxYs_To values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')", Guid.NewGuid().ToString(), id,
                                  dt.Rows[i][10].ToString(),
                                  dt.Rows[i][11].ToString(),
                                  dt.Rows[i][12].ToString(),
                                  dt.Rows[i][13].ToString(),
                                  dt.Rows[i][14].ToString(),
                                  dt.Rows[i][15].ToString(),
                                  dt.Rows[i][16].ToString(),
                                  dt.Rows[i][17].ToString()
                                  );
                                DataFactory.Database().FindTableBySql(sql);
                                DataFactory.Database().FindTableBySql(sqls);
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
        public static DataTable ExcelToDataTableTo(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A:R");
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
        public ActionResult GridPageSubject()
        {
            string sql = @"select  * from OA_Budgetcycle";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new { rows = dt }.ToJson());
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="year"></param>
        public void ExportdataTo(string year)
        {
            string filename = "部门摊销" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string sql = string.Format(@"select  Name,StartYear+'-'+StartMonth+'-01' as sta,EndYear+'-'+EndMonth+'-01' as ends from OA_Budgetcycle where id ='{0}'", year);
            DataTable dtt = DataFactory.Database().FindTableBySql(sql);
            string sqlq = string.Format(@"select a.id,Y_ZQMC,Y_DRR,Y_DRCBZX,Y_LX,Y_YJKM,Y_FYGSKM,Y_XSXM,Y_KFXM,Y_ZCXM,Y_YTSM,
            SYKSN,SYKSY,SYJSN,SYJSY,SYCBZX,SL,ZFSJ,ZFJE from Base_BmtxYs a
            left join Base_BmtxYs_To b on a.id=b.bid  where Y_ZQMC like '%{0}%'", dtt.Rows[0]["Name"].ToString());
            DataTable dt = DataFactory.Database().FindTableBySql(sqlq);
            DateTime date1 = DateTime.Parse(dtt.Rows[0]["sta"].ToString());
            DateTime date2 = DateTime.Parse(dtt.Rows[0]["ends"].ToString());
            //int months1 = date2.Month - date1.Month;
            int months1 = (int)(date2 - date1).Days / 30;

            for (int i = 0; i < months1; i++)
            {
                if (date1 != date2)
                {
                    string namess = date1.ToString("yyyy-MM");
                    di1.Add(new int[] { 1, 12 + i }, namess);
                    date1 = date1.AddMonths(1);
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        string zfsj = Convert.ToDateTime(dt.Rows[j]["zfsj"].ToString()).ToString("yyyy-MM");
                        if (zfsj == namess)
                        {
                            di1.Add(new int[] { 2 + j, 12 + i }, dt.Rows[j]["zfje"].ToString());
                        }
                        di1.Add(new int[] { 2 + j, 0 }, dt.Rows[j]["Y_ZQMC"].ToString());
                        di1.Add(new int[] { 2 + j, 1 }, dt.Rows[j]["Y_DRR"].ToString());
                        di1.Add(new int[] { 2 + j, 2 }, dt.Rows[j]["Y_DRCBZX"].ToString());
                        di1.Add(new int[] { 2 + j, 3 }, dt.Rows[j]["Y_LX"].ToString());
                        di1.Add(new int[] { 2 + j, 4 }, dt.Rows[j]["Y_YJKM"].ToString());
                        di1.Add(new int[] { 2 + j, 5 }, dt.Rows[j]["Y_FYGSKM"].ToString());
                        di1.Add(new int[] { 2 + j, 6 }, dt.Rows[j]["Y_XSXM"].ToString());
                        di1.Add(new int[] { 2 + j, 7 }, dt.Rows[j]["Y_KFXM"].ToString());
                        di1.Add(new int[] { 2 + j, 8 }, dt.Rows[j]["Y_ZCXM"].ToString());
                        di1.Add(new int[] { 2 + j, 9 }, dt.Rows[j]["Y_YTSM"].ToString());
                        di1.Add(new int[] { 2 + j, 10 }, dt.Rows[j]["SYCBZX"].ToString());
                        di1.Add(new int[] { 2 + j, 11 }, dt.Rows[j]["SL"].ToString());
                    }
                }
                else
                {

                }
            }


            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\摊销模版.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "pass", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        /// <summary>
        /// 导出受益期
        /// </summary>
        /// <param name="year"></param>
        public void ExportdataSY()
        {
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string filename = "受益期" + name + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径

            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();

            string sqlq = string.Format(@"	select SYN,ESy,SYCBZX,SL,ZFSJ,ZFJE,(ZFJE/ DATEDIFF(month,SYN,ESy)) as je  from (
			select SYKSN+'-'+SYKSY+'-01' as SYN,SYJSN+'-'+SYJSY+'-01' as ESy,SYCBZX,SL,ZFSJ,ZFJE from Base_BmtxYs_To ) a");
            DataTable dt = DataFactory.Database().FindTableBySql(sqlq);
            string Max = dt.Rows[0]["SYN"].ToString();
            string Min = dt.Rows[0]["ESy"].ToString();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (Convert.ToDateTime(dt.Rows[i]["SYN"].ToString()) < Convert.ToDateTime(Max))
                {
                    Max = dt.Rows[i]["SYN"].ToString();
                }
                if (Convert.ToDateTime(dt.Rows[i]["ESy"].ToString()) > Convert.ToDateTime(Min))
                {
                    Min = dt.Rows[i]["ESy"].ToString();
                }
            }
            DateTime date1 = DateTime.Parse(Max);
            DateTime date2 = DateTime.Parse(Min);

            //int months1 = date2.Month - date1.Month;
            int months1 = (int)(date2 - date1).Days / 30;

            for (int i = 0; i < months1; i++)
            {
                if (date1 != date2)
                {
                    string namess = date1.ToString("yyyy-MM");
                    di1.Add(new int[] { 0, 5 + i }, namess);
                    date1 = date1.AddMonths(1);
                    for (int k = 0; k < dt.Rows.Count; k++)
                    {

                        //string zfsj = Convert.ToDateTime(dt.Rows[j]["zfsj"].ToString()).ToString("yyyy-MM");
                        //if (zfsj == namess)
                        //{
                        //    di1.Add(new int[] { 2 + j, 12 + i }, dt.Rows[j]["zfje"].ToString());
                        //}

                        di1.Add(new int[] { 1 + k, 0 }, dt.Rows[k]["SYN"].ToString());
                        di1.Add(new int[] { 1 + k, 1 }, dt.Rows[k]["ESy"].ToString());
                        di1.Add(new int[] { 1 + k, 2 }, dt.Rows[k]["SYCBZX"].ToString());
                        di1.Add(new int[] { 1 + k, 3 }, dt.Rows[k]["SL"].ToString());
                        di1.Add(new int[] { 1 + k, 4 }, dt.Rows[k]["ZFSJ"].ToString());
                        di1.Add(new int[] { 1 + k, 5 + i }, dt.Rows[k]["je"].ToString());

                    }
                }
                else
                {

                }
            }

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\受益期模版.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        #endregion

        public ActionResult X_Index()
        {
            return View();
        }
        public ActionResult GridPageJsonNewPlTo(string year, string yue)
        {
            string sqls = "";

            if (year != "" && year != null)
            {
                sqls += " and X_NF='" + year + "'";
            }
            if (yue != "" && yue != null)
            {
                sqls += " and X_YF='" + yue + "'";
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_XSDDYS where 1 =1 {0}", sqls);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            return Content(dt.ToJson());
        }
        /// <summary>
        /// 导入Excel
        /// </summary>
        /// <returns></returns>
        public ActionResult ImportExelPlTo()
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
                        filename = Guid.NewGuid().ToString() + ".xls";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDataTablePlTo(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    if (dt.Rows.Count > 0)
                    {


                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string id = Guid.NewGuid().ToString();
                            if (dt.Rows[i][0].ToString() != "" || dt.Rows[i][1].ToString() != "")
                            {
                                string sql = string.Format(@"insert into Base_XSDDYS values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')", id, dt.Rows[i][0].ToString(),
                               dt.Rows[i][1].ToString(),
                               dt.Rows[i][2].ToString(),
                               dt.Rows[i][3].ToString(),
                               dt.Rows[i][4].ToString(),
                               dt.Rows[i][5].ToString(),
                               dt.Rows[i][6].ToString(),
                               dt.Rows[i][7].ToString(),
                               dt.Rows[i][8].ToString(),
                               dt.Rows[i][9].ToString(),
                               dt.Rows[i][10].ToString(),
                               dt.Rows[i][11].ToString(),
                               dt.Rows[i][12].ToString()
                               );
                                DataFactory.Database().FindTableBySql(sql);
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
        public static DataTable ExcelToDataTablePlTo(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A:M");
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
        /// 导出
        /// </summary>
        /// <param name="year"></param>
        public void ExportdataPlTo(string year, string yue)
        {
            string filename = "销售计划" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string sqt = "";
            if (year != "" && year != null)
            {
                sqt = " and X_NF='" + year + "'";
            }
            if (yue != "" && yue != null)
            {
                sqt += " and X_YF='" + yue + "'";
            }
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string sql = string.Format(@"     select '1', a.id, a.X_XC,a.X_BZCPJM,a.X_XSY,a.X_KH,a.X_BB,a.X_CPL,a.X_XZO,a.X_SM,'收入(Revenue)' as sdj,(CONVERT(int,a.X_XL)*CONVERT(int, a.X_DJ))as sr,a.X_NF+'-'+a.X_YF+'-01' as tsd from Base_XSDDYS a union
 select  '3',id as a1,'','', '','','','','','','销量(QTY)',X_DJ as a9,X_NF+'-'+X_YF+'-01' from Base_XSDDYS  union
  select '2',id as a1,'','', '','','','','' ,'','单价(unit price)',X_XL as a9,X_NF+'-'+X_YF+'-01' from Base_XSDDYS where 1=1 {0} order by Id  ", sqt);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            DataTable dtt = DataFactory.Database().FindTableBySql(sql);

            string Max = dtt.Rows[0]["tsd"].ToString();
            string Min = dtt.Rows[0]["tsd"].ToString();
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                if (dtt.Rows[i]["tsd"].ToString() != "")
                {
                    if (Convert.ToDateTime(dtt.Rows[i]["tsd"].ToString()) < Convert.ToDateTime(Max))
                    {
                        Max = dtt.Rows[i]["tsd"].ToString();
                    }
                    if (Convert.ToDateTime(dtt.Rows[i]["tsd"].ToString()) > Convert.ToDateTime(Min))
                    {
                        Min = dtt.Rows[i]["tsd"].ToString();
                    }
                }

            }
            DateTime date1 = DateTime.Parse(Max);
            DateTime date2 = DateTime.Parse(Convert.ToDateTime(Min).AddMonths(1).ToString());
            //int months1 = date2.Month - date1.Month;
            int months1 = (int)(date2 - date1).Days / 30;
            int muns = 0;
            for (int i = 0; i < months1; i++)
            {
                if (date1 != date2)
                {
                    string namess = date1.ToString("yyyy-MM");
                    di1.Add(new int[] { 0, 9 + i }, namess);

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        if (dt.Rows[j]["tsd"].ToString() != "")
                        {
                            string sj = Convert.ToDateTime(dt.Rows[j]["tsd"].ToString()).ToString("yyyy-MM");

                            if (sj == namess)
                            {

                                di1.Add(new int[] { 1 + j + muns, 9 + i }, dt.Rows[j]["sr"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 8 }, dt.Rows[j]["sdj"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 0 }, dt.Rows[j]["X_XC"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 1 }, dt.Rows[j]["X_BZCPJM"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 2 }, dt.Rows[j]["X_XSY"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 3 }, dt.Rows[j]["X_KH"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 4 }, dt.Rows[j]["X_BB"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 5 }, dt.Rows[j]["X_CPL"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 6 }, dt.Rows[j]["X_XZO"].ToString());
                                di1.Add(new int[] { 1 + j + muns, 7 }, dt.Rows[j]["X_SM"].ToString());

                            }
                        }
                        else
                        {
                            di1.Add(new int[] { 1 + j + muns, 8 }, dt.Rows[j]["sdj"].ToString());
                        }


                    }

                    date1 = date1.AddMonths(1);
                }
                else
                {

                }
            }
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\销售计划.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
    }
}