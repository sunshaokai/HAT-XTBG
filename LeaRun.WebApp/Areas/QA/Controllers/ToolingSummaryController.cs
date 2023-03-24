using LeaRun.Business;
using LeaRun.Business.QA;
using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.MFG.Controllers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.QA.Controllers
{
    public class ToolingSummaryController : PublicController<工装汇总>
    {
        工装汇总Bll bll = new 工装汇总Bll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);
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
        public ActionResult ZXGridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.ZXGetPageList(keywords, ref jqgridparam);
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
        public ActionResult ZXJJIndex()
        {
            return View();
        }

        public ActionResult ExcelDRCZ()
        {
            return View();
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
                      string del = string.Format(@"delete QA_尺寸要求表 where 件码 ='{0}'", dt.Rows[2][1].ToString());
                                DataFactory.Database().FindTableBySql(del);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[2][1].ToString()!="")
                            {
                                if (dt.Rows[i][0].ToString()!=""&&dt.Rows[i][4].ToString()!="")
                                {
                                     string sql = string.Format(" INSERT INTO QA_尺寸要求表(尺寸号, 件码,尺寸要求, 尺寸最大值, 尺寸最小值,工序) VALUES('{0}','{1}','{2}','{3}','{4}','{5}')",
dt.Rows[i][4].ToString(),dt.Rows[2][1].ToString(), dt.Rows[i][0].ToString(),  dt.Rows[i][1].ToString()==""?"0":dt.Rows[i][1].ToString(),  dt.Rows[i][2].ToString()==""?"0":dt.Rows[i][2].ToString(),  dt.Rows[i][3].ToString());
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

        public ActionResult ExportExcel()
        {
            string mmSQL = @"select 日期,供应商,数量,零件号,零件名称,批次号,检测时间,检验结论,缺陷类型,处置结果,case 是否有评审单 when '0' then '否' when '1' then '是' else '' end as 是否有评审单 ,case 备注 when '&nbsp;' then '' else 备注 end as 备注 from 工装汇总
";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);



            if (!DataHelper.IsExistRows(mmDT))
            {
                return null;
            }

            string name = "工装汇总" + DateTime.Now.ToString("yyyyMMddhhmmss");
            //第一步：获取服务器模板
            FileInfo file = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\工装汇总.xls");
            //第二步：复制模板 文件地址等于用户下载地址
            string fileDownLoadPath = @"\Resource\QA\DownLoad\" + name + ".xls";
            string fileName = AppDomain.CurrentDomain.BaseDirectory + @"Resource\QA\DownLoad";
            if (!Directory.Exists(fileName))
            {
                Directory.CreateDirectory(fileName);
            }
            string copyFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\QA\DownLoad\" + name + ".xls";
            file.CopyTo(copyFilePath);
            //第三步：向Excel中写入数据
            Dictionary<int[], DataTable> dic = new Dictionary<int[], DataTable>();
            dic.Add(new int[] { 2, 0 }, mmDT);
            DeriveExcel.DataToExcel(copyFilePath, null, dic);
            //第四步：以文件流的形式响应客户端请求
            FileStream fs = new FileStream(copyFilePath, FileMode.Open);
            return File(fs, "application /vnd.ms-excel", name + ".xls");
        }

        public ActionResult ImportExcelDialog()
        {
            return View();
        }

        public ActionResult ImportExcel()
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
                        //第一步 上传文件到服务器
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    //第二步 读取服务器端文件
                    dt = LeaRun.Utilities.ImportExcel.ExcelToDataTable(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    List<工装汇总> list = null;
                    if (DataHelper.IsExistRows(dt))
                    {
                        list = new List<工装汇总>();
                        工装汇总 entity = null;
                        try
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                //过滤空行
                                if (!DataHelper.IsExistRows(dt.Rows[i]))
                                {
                                    continue;
                                }
                                entity = new 工装汇总();
                                entity.Create();
                                Type type = entity.GetType();
                                foreach (PropertyInfo prop in type.GetProperties())
                                {
                                    for (int j = 0; j < dt.Columns.Count; j++)
                                    {
                                        if (dt.Rows[i][j] != DBNull.Value && prop.Name == "是否有评审单" && dt.Columns[j].ColumnName == prop.Name)
                                        {
                                            prop.SetValue(entity, dt.Rows[i][j].ToString() == "是" ? 1 : 0);
                                            break;
                                        }
                                        if (dt.Rows[i][j] != DBNull.Value && dt.Columns[j].ColumnName == prop.Name)
                                        {
                                            if (prop.PropertyType == typeof(string))
                                            {
                                                prop.SetValue(entity, dt.Rows[i][j].ToString());//反射赋值
                                            }
                                            if (prop.PropertyType == typeof(int?))
                                            {
                                                prop.SetValue(entity, Convert.ToInt32(dt.Rows[i][j]));//反射赋值
                                            }
                                            break;
                                        }

                                    }
                                }
                                list.Add(entity);
                            }
                        }
                        catch (Exception ex)
                        {

                            Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                            IsOk = 0;
                        }

                        DataFactory.Database().Insert<工装汇总>(list);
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
        public ActionResult BDIndex()
        {
            return View();
        }

        public ActionResult HtmlShowSD()
        {
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = "8D追踪进度表" + DateTime.Now.ToString("yyyyMMddhhmmss");
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\8D\" + name + ".xls";
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\8D追踪进度表.xls");
            fi.CopyTo(fileNewPath, true);

            //导出8D数据表
            StringBuilder sb8D = new StringBuilder(@"
select item72,item23,item62,item4,item61,D3,D3CEO审批,D4预计完成,D4,D4CEO审批,D5预计完成,D5,D5CEO审批,D6预计完成,D6,D6CEO审批,D7预计完成,D7,D8预计完成,D8 from (
select (	select State from [10.2.50.27].FlowProd.dbo.Task where TskID=(select top 1 TskID from [10.2.50.27].FlowProd.dbo.Task_ArtIns where insid=a.insid
			order by tskid desc)) zts,item25,ITEM72,ITEM23,ITEM62,ITEM4=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=ITEM4),ITEM61,
             CASE WHEN ITEM14='toD3' THEN '进行中' ELSE '' END AS 'D3',
             CASE WHEN ITEM14='toD4' THEN '进行中' ELSE '' END AS 'D3CEO审批',
  ITEM104 as 'D4预计完成',
             CASE WHEN ITEM14='D3CEO审批结束' THEN '进行中' ELSE '' END AS 'D4',
             CASE WHEN ITEM14='toD5' THEN '进行中' ELSE '' END AS 'D4CEO审批',
  ITEM108 as 'D5预计完成',
             CASE WHEN ITEM14='D4CEO审批结束' THEN '进行中' ELSE '' END AS 'D5',
             CASE WHEN ITEM14='toD6' THEN '进行中' ELSE '' END AS 'D5CEO审批',
  ITEM111 as 'D6预计完成',
             CASE WHEN ITEM14='D5CEO审批结束' THEN '进行中' ELSE '' END AS 'D6',
             CASE WHEN ITEM14='toD7' THEN '进行中' ELSE '' END AS 'D6CEO审批',
  ITEM120 as 'D7预计完成',
             CASE WHEN ITEM14='D6CEO审批结束' THEN '进行中' ELSE '' END AS 'D7',
  ITEM123 as 'D8预计完成',
             CASE WHEN ITEM14='toD8' THEN '进行中' ELSE '' END AS 'D8'
            from [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins a WHERE ITEM14<>'作废' AND ITEM92 <> 'true' and item72<>'8D2021061104' and item72 <>'8D2020110252'
			
			 and item72<>'8D2021010867' 
			 ) t where zts<>'complete'  order by CONVERT( datetime,REPLACE(item25,'/','-')) desc");

            DataTable dt8DMain = DataFactory.Database().FindTableBySql(sb8D.ToString());

            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            {
                StringBuilder ss = new StringBuilder(string.Format(@"select ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14, UserName=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=task.memid) ,task.RootID ,pInf.Name , task.EndTime as IsEnd, DATEADD(S, CAST(task.StartTime AS BIGINT) / 1000 + 8 * 3600,
                        '1970-01-01 00:00:00') StartTime , 
                   DATEADD(S, CAST(case when task.EndTime = '0' then null else task.EndTime end AS BIGINT) / 1000 + 8 * 3600, 
                         '1970-01-01 00:00:00') EndTime 
FROM    [10.2.50.27].FlowProd.dbo.Task task 
INNER JOIN [10.2.50.27].FlowProd.dbo.Pro_GenInf pInf ON pInf.ProID = task.ProID
    INNER JOIN ( SELECT DISTINCT
	 task.RootID ,ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14
	 FROM   [10.2.50.27].FlowProd.dbo.Task task
	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task tRoot ON tRoot.TskID = task.RootID
	 AND (tRoot.[State] = 'running' or tRoot.[State]='complete')
	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task_ArtIns art ON art.TskID = task.TskID
	  INNER JOIN [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM72 IN('{0}') AND ITEM14<>'作废' AND ITEM92 <> 'true'
		       ) tInfo ON tInfo.RootID = task.RootID
			   WHERE   task.[Type] <> 'root' 	order by StartTime
			", dt8DMain.Rows[i]["ITEM72"].ToString()));

                List<DataSubDto> dt8D = DataFactory.Database().FindListBySql<DataSubDto>(ss.ToString());
                Hashtable ht = new Hashtable();
                foreach (var itemSon in dt8D)
                {
                    if (!ht.ContainsKey(itemSon.Name))
                    {
                        ht.Add(itemSon.Name, itemSon);
                    }
                    else
                    {
                        ht[itemSon.Name] = itemSon;
                    }
                }
                foreach (string itemSon in ht.Keys)
                {
                    for (int m = 0; m < dt8DMain.Columns.Count; m++)
                    {
                        if (((DataSubDto)ht[itemSon]).Name.ToLower() == dt8DMain.Columns[m].ColumnName.ToLower() && ((DataSubDto)ht[itemSon]).ITEM72 == dt8DMain.Rows[i]["ITEM72"].ToString())
                        {
                            dt8DMain.Rows[i][m] = ((DataSubDto)ht[itemSon]).EndTime;
                        }
                    }
                }
            }
            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            {
                #region
                if (dt8DMain.Rows[i]["D3"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D3CEO审批"] = "";
                    dt8DMain.Rows[i]["D4"] = "";
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D3CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D4"] = "";
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D4"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D4CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D5"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D5CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D6"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D6CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D7"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }


                #endregion
            }
            string html = "";
            if (DataHelper.IsExistRows(dt8DMain))
            {
                for (int i = 0; i < dt8DMain.Rows.Count; i++)
                {
                    if (dt8DMain.Rows[i]["D7"].ToString() != "")
                    {
                        dt8DMain.Rows.RemoveAt(i);
                    }
                }
                for (int i = 0; i < dt8DMain.Rows.Count; i++)
                {
                    if (dt8DMain.Rows[i]["D7"].ToString() != "")
                    {
                        dt8DMain.Rows.RemoveAt(i);
                    }
                }
                Dictionary<int[], DataTable> di = new Dictionary<int[], DataTable>();
                di.Add(new int[] { 2, 0 }, dt8DMain);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di);
                html = Data8D(dt8DMain);
            }
            return Content(new JsonMessage { Message = html.ToString() }.ToString());
        }
        public string Data8D(DataTable dt)
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            //绿色
            string jssdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;'";
            // 红色
            string jstdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;'";

            // 黄色
            string ystdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;'";

            // 白色
            string bstdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;'";
            StringBuilder ssb = new StringBuilder();
            ssb.AppendFormat(@"<table {1}>
        <tr align='center'>
        <td {0}>追踪单号</td>
        <td {0}>标题</td>
        <td {0}>产品信息</td>
        <td {0}>组长</td>
        <td {0}>问题描述</td>
        <td {0}>D3</td>                                   
        <td {0}>D3审批</td>
        <td {0}>D4</td>
        <td {0}>D4审批</td>
        <td {0}>D5</td>
        <td {0}>D5审批</td>
        <td {0}>D6</td>
        <td {0}>D6审批</td>
        <td {0}>D7</td>
        <td {0}>D8</td>
</tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ssb.AppendFormat("<tr>");
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item72"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item23"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item62"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item4"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item61"].ToString(), tdStyle);


                    if (dt.Rows[i]["d3"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                    }
                    if (dt.Rows[i]["d3ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                    }

                    int num = 0;
                    if (dt.Rows[i]["d4"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d4预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).ToString("MMdd") + "）", bstdStyle);
                                num = 1;
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d4预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "Y（" + Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }
                    }


                    if (dt.Rows[i]["d4ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (num == 1)
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", bstdStyle);
                            num = 0;
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }



                    if (dt.Rows[i]["d5"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d5预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).ToString("MMdd") + "）", bstdStyle);
                                num = 1;
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d5预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "Y（" + Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }
                    }
                    if (dt.Rows[i]["d5ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (num == 1)
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", bstdStyle);
                            num = 0;
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }


                    if (dt.Rows[i]["d6"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d6预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).ToString("MMdd") + "）", bstdStyle);
                                num = 1;
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d6预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "Y（" + Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }
                    }

                    if (dt.Rows[i]["d6ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (num == 1)
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", bstdStyle);
                            num = 0;
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }

                    if (dt.Rows[i]["d7"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d7预计完成"].ToString() != "")
                        {
                            if (DateTime.Now <= Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).ToString("MMdd") + "）", bstdStyle);
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d7预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }

                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }
                    if (dt.Rows[i]["d8"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d8预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).ToString("MMdd") + "）", bstdStyle);
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d8预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).AddDays(-3))
                            {

                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }


                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }
                    ssb.AppendFormat("</tr>");
                }
            }
            ssb.AppendFormat("</table>");
            return ssb.ToString();

        }
    }
}
