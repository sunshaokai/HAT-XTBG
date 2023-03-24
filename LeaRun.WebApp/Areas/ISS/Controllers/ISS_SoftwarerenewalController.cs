using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using LeaRun.DataAccess;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.Mvc;

using System.IO;

namespace LeaRun.WebApp.Areas.ISS.Controllers
{
    /// <summary>
    /// ISS_Softwarerenewal[ISS_Softwarerenewal]控制器
    /// </summary>
    public class ISS_SoftwarerenewalController : PublicController<ISS_Softwarerenewal>
    {
        ISS_SoftwarerenewalBll bll = new ISS_SoftwarerenewalBll();

        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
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
            DataTable dt = bll.GetPageListByYear();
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
            DataTable da = bll.GetSbList(indistinct);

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
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Allan.zhu@herm-archer.com","liufu.pan@herm-archer.com","Peter.Tang@herm-archer.com"
                        }, null, null, null, "【任务反馈】" + ManageProvider.Provider.Current().UserName + "完成了一个任务内容，请注意查收！",
                                              sb.ToString());
                sb.Append("</table>");
                //    }
                //}
            }
            catch (Exception )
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
        #region 暂封
        //public ActionResult RJIndex()
        //{
        //    return View();
        //}
        //public ActionResult RJForm()
        //{
        //    return View();
        //}
        //public ActionResult RJDetail()
        //{
        //    return View();
        //}
        ///// <summary>
        ///// 软件续费管理数据加载页面
        ///// </summary>
        ///// <param name="keywords"></param>
        ///// <param name="jqgridparam"></param>
        ///// <returns></returns>
        //public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        //{
        //    try
        //    {
        //        Stopwatch watch = CommonHelper.TimerStart();
        //        DataTable ListData = bll.OfficeOrdData(keywords, ref jqgridparam);
        //        var JsonData = new
        //        {
        //            total = jqgridparam.total,
        //            page = jqgridparam.page,
        //            records = jqgridparam.records,
        //            costtime = CommonHelper.TimerEnd(watch),
        //            rows = ListData,

        //        };
        //        return Content(JsonData.ToJson());

        //    }
        //    catch (Exception ex)
        //    {
        //        Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
        //        return null;
        //    }
        //}
        ///// <summary>
        ///// 提交表单
        ///// </summary>
        ///// <param name="entity">实体对象</param>
        ///// <param name="KeyValue">主键值</param>
        ///// <returns></returns>
        //public virtual ActionResult SubmitRJForm(ISS_Softwarerenewal entity, string KeyValue)
        //{
        //    try
        //    {
        //        int IsOk = 0;
        //        string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
        //        if (!string.IsNullOrEmpty(KeyValue))
        //        {
        //            ISS_Softwarerenewal Oldentity = DataFactory.Database().FindEntity<ISS_Softwarerenewal>(KeyValue);//获取没更新之前实体对象
        //            entity.Modify(KeyValue);
        //            IsOk = DataFactory.Database().Update(entity);
        //            //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
        //        }
        //        else
        //        {
        //            entity.Create();
        //            IsOk = DataFactory.Database().Insert(entity);
        //            //this.WriteLog(IsOk, entity, null, KeyValue, Message);
        //        }
        //        return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}
        ///// <summary>
        ///// 表单赋值
        ///// </summary>
        ///// <param name="KeyValue">主键值</param>
        ///// <returns></returns>
        //public virtual ActionResult SetRJForm(string KeyValue)
        //{
        //    ISS_Softwarerenewal entity = DataFactory.Database().FindEntity<ISS_Softwarerenewal>(KeyValue);
        //    return Content(entity.ToJson());
        //}
        ///// <summary>
        ///// 删除数据
        ///// </summary>
        ///// <param name="KeyValue">主键值</param>
        ///// <param name="ParentId">判断是否有子节点</param>
        ///// <returns></returns>
        //public virtual ActionResult RJDelete(string KeyValue, string ParentId, string DeleteMark)
        //{
        //    string[] array = KeyValue.Split(',');
        //    try
        //    {
        //        var Message = "删除失败。";
        //        int IsOk = 0;
        //        if (!string.IsNullOrEmpty(ParentId))
        //        {
        //            if (DataFactory.Database().FindCount<ISS_Softwarerenewal>("ParentId", ParentId) > 0)
        //            {
        //                throw new Exception("当前所选有子节点数据，不能删除。");
        //            }
        //        }
        //        //直接删除
        //        if (string.IsNullOrEmpty(DeleteMark))
        //        {
        //            IsOk = DataFactory.Database().Delete<ISS_Softwarerenewal>(array);
        //            if (IsOk > 0)
        //            {
        //                Message = "删除成功。";
        //            }
        //        }
        //        else //物理删除
        //        {
        //            string KeyField = DatabaseCommon.GetKeyField<ISS_Softwarerenewal>().ToString();
        //            ISS_Softwarerenewal entity = new ISS_Softwarerenewal();
        //            Type type = entity.GetType();
        //            Hashtable ht_DeleteMark = new Hashtable();
        //            ht_DeleteMark[KeyField] = KeyValue;
        //            ht_DeleteMark["DeleteMark"] = 1;
        //            IsOk = DataFactory.Database().Update(type.Name, ht_DeleteMark, KeyField);
        //            if (IsOk > 0)
        //            {
        //                Message = "删除成功。";
        //            }
        //        }
        //        return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}


        #endregion

        public ActionResult Bind(int Start, int End)
        {
            string day = DateTime.Now.ToShortDateString().Replace("/","-");
            //            string sql = string.Format(@"select *,QtyOrded-库存量 as 缺少量,Convert(decimal(18,4),
            //				listprice *(QtyOrded-已交量)*0.0435/360.00000)*(case when 逾期或预警天数<0 then ABS(逾期或预警天数) else 0 end) as copd  from(
            //                SELECT a.SalesOrd,b.ItemNum,b.QtyOrded,b.Line,c.descr,b.QtyShipped as 已交量,QtyOrded-QtyShipped AS 待交量,
            //                CASE WHEN c.PurMfg='P' OR (c.PurMfg='M' AND c.RoutingCode LIKE'SUB%') THEN (SELECT top 1 ISNULL(t.WarehousNum,0) FROM dbo.T_Pmc_Pur t WHERE t.Marks=1 AND t.SaleOrd=a.SalesOrd AND t.ItemNum=b.ItemNum AND t.Line=b.Line) 
            //                ELSE (SELECT top 1 ISNULL(t.StockNum,0) FROM dbo.T_Pmc_Mfg t WHERE t.Marks=1 AND t.SaleOrd=a.SalesOrd AND t.ItemNum=b.ItemNum AND t.Line=b.Line)END AS 库存量,
            //				(select top 1 ModifyExpDate from dbo.T_QAD_SalesOrdDetail m where m.SalesOrd=b.SalesOrd AND m.Line=b.Line AND m.Marks=1) as 更新交期,
            //				(select top 1 OrdType from C_CRM_Customer m where left(m.QADCusId,3) = left(a.shipTo,3)) as 订单类型,
            //				datediff(day,GETDATE(),a.duedate) as 逾期或预警天数,
            //                CONVERT(VARCHAR(20),a.OrdDate,23) AS OrdDate,CONVERT(VARCHAR(20),a.DueDate,23) AS DueDate,
            //				CAST((select CostTotal from QADProd.dbo.CostSimulationTotalDetail
            //where ItemNum=b.ItemNum and CostSet='Standard' and site ='8020') as DECIMAL(9,5))  as listprice
            //                FROM T_QAD_SalesOrdMaster a 
            //                INNER JOIN QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
            //                INNER JOIN QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
            //                WHERE a.Marks=1 AND b.QtyOrded>b.QtyShipped  and a.SalesOrd!='19082201' and c.Descr !='CW Packing Assembly' and
            //				 c.Descr !='SWA Packing Assembly C' and c.Descr!='SWA Packing Assembly A' and c.Descr!='Actuator Packing Materia' 
            //				 and c.Descr!='V-Band Packing Assembly')as temp order by ITEMNUM,DueDate  -- 当订购量大于已发量");

            string sql = @"
select row_number() OVER(ORDER BY DueDate asc,ITEMNUM asc) AS xh,ItemNum,QtyOrded,DueDate,QtyOrded-库存量 as 缺少量,已交量,库存量 from(
                SELECT b.ItemNum,b.QtyOrded,b.QtyShipped as 已交量,
              库存量= isnull(( SELECT TOP 1 m.QtyOnHand
                FROM QADProd.dbo.ItemMaster k
                INNER JOIN QADProd.dbo.InvMaster m ON k.ItemNum=m.ItemNum AND k.Site=m.Site
                WHERE k.ItemNum = c.ItemNum),0),
				CONVERT(VARCHAR(20),a.DueDate,23) AS DueDate
                FROM T_QAD_SalesOrdMaster a 
                INNER JOIN QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                INNER JOIN QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
                WHERE a.Marks=1 AND b.QtyOrded>b.QtyShipped  and a.SalesOrd!='19082201' and c.Descr !='CW Packing Assembly' and
				 c.Descr !='SWA Packing Assembly C' and c.Descr!='SWA Packing Assembly A' and c.Descr!='Actuator Packing Materia' 
				 and c.Descr!='V-Band Packing Assembly')as temp order by DueDate asc,ITEMNUM asc  -- 当订购量大于已发量
";
            /**
            
//DECLARE @Start INT
//DECLARE @End INT
//SELECT @Start = " + Start + @",@End = "+End+@"
// DECLARE @COUNT INT
// SET @COUNT=(SELECT COUNT(*) FROM tempTY1)
// if @COUNT <= @End 
// begin 
//	SET @End=@COUNT
// end;

//WITH EmployeePage AS
//(SELECT *,
//ROW_NUMBER() OVER (ORDER BY ItemNum) AS RowNumber
//FROM tempTY1  ) 
//SELECT *
//FROM EmployeePage
//WHERE RowNumber > @Start AND RowNumber <= @End
//ORDER BY ItemNum
    */

            DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sql);
            Hashtable ht = new Hashtable();
            DataView dv = dt.DefaultView;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string partCode = dt.Rows[i]["ItemNum"].ToString();

                int kcl = Convert.ToInt32(dt.Rows[i]["库存量"].ToString().Split('.')[0]);

                if (!ht.ContainsKey(partCode))
                {
                    ht.Add(partCode, kcl);
                    dv.RowFilter = " ItemNum='" + partCode + "'";
                    for (int k = 0; k < dv.Count; k++)
                    {
                        int QtyOrded = Convert.ToInt32(dv[k]["QtyOrded"].ToString().Split('.')[0]);
                        int QtyShipped = Convert.ToInt32(dv[k]["已交量"].ToString().Split('.')[0]);
                        if (Convert.ToInt32(ht[partCode]) >= QtyOrded)
                        {
                            dt.Rows[Convert.ToInt32(dv[k]["xh"]) - 1]["库存量"] = QtyOrded;
                        }
                        else
                        {
                            if (Convert.ToInt32(ht[partCode]) < 0)
                            {
                                dt.Rows[Convert.ToInt32(dv[k]["xh"]) - 1]["库存量"] = 0;
                            }
                            else
                            {
                                dt.Rows[Convert.ToInt32(dv[k]["xh"]) - 1]["库存量"] = ht[partCode];
                            }

                        }
                        dt.Rows[Convert.ToInt32(dv[k]["xh"]) - 1]["缺少量"] = QtyOrded - QtyShipped - Convert.ToInt32(dt.Rows[Convert.ToInt32(dv[k]["xh"]) - 1]["库存量"]);
                        ht[partCode] = Convert.ToInt32(ht[partCode]) - QtyOrded;
                    }
                }


            }

            DataTable dt2 = dt.Copy();
            dt2.Rows.Clear();
            if (End > dt.Rows.Count)
            {
                End = dt.Rows.Count-1;
            }
            for (int i = Start+1; i <= End; i++)
            {
                dt2.Rows.Add(dt.Rows[i].ItemArray);
            }
            dt2.AcceptChanges();

            string html = "";
         
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                int qsl = 0;
                if (dt2.Rows[i]["缺少量"].ToString() != "")
                {
                    qsl = Convert.ToInt32(dt2.Rows[i]["缺少量"].ToString().Split('.')[0]);
                }
                string yjl = "0";
                if (dt2.Rows[i]["已交量"].ToString() != "")
                {
                    yjl = dt2.Rows[i]["已交量"].ToString().Split('.')[0];
                }
                html += @"<tr style='height:200px;width:250px'>"+
               " <td style='font-size:40px;' align='center'>" + dt2.Rows[i]["ItemNum"].ToString() + "</td>" +
               " <td style='font-size:40px;' align='center'>" + dt2.Rows[i]["QtyOrded"].ToString().Split('.')[0] + "</td>" +
               " <td style='font-size:40px;' align='center'>" + yjl + "</td>" +
               " <td style='font-size:40px;color:red' align='center'>" + qsl.ToString() + "</td>" +
                "</tr>";
            }
            
            return Content(new JsonMessage { Success = true, Code = "1", Message = html }.ToString());

        }
        public ActionResult IndexNew()
        {
            return View();
        }

        public ActionResult BindSCPGD()
        {
            string day = "";
            string dayAdd = "";
            if (DateTime.Now <= Convert.ToDateTime(DateTime.Now.ToShortDateString() + " 09:00:00"))
            {
                day = DateTime.Now.AddDays(-1).ToShortDateString().Replace("/", "-");
                dayAdd = DateTime.Now.ToShortDateString().Replace("/", "-");
            }
            else
            {
                day = DateTime.Now.ToShortDateString().Replace("/", "-");
                dayAdd = DateTime.Now.AddDays(1).ToShortDateString().Replace("/", "-");
            }
            
            string bc = "A";
            DateTime dtAStart = Convert.ToDateTime(day + " 08:30:00");
            DateTime dtAEnd = Convert.ToDateTime(day + " 16:30:00");
            DateTime dtCurrent = DateTime.Now;
            if (dtCurrent >= dtAStart && dtCurrent < dtAEnd)
            {
                bc = "A";
            }

            DateTime dtBStart = Convert.ToDateTime(day + " 16:30:00");
            DateTime dtBEnd = Convert.ToDateTime(dayAdd + " 00:30:00");
            if (dtCurrent >= dtBStart && dtCurrent < dtBEnd)
            {
                bc = "B";
            }
            DateTime dtCStart = Convert.ToDateTime(dayAdd + " 00:30:00");
            DateTime dtCEnd = Convert.ToDateTime(dayAdd + " 08:30:00");
            if (dtCurrent >= dtCStart && dtCurrent < dtCEnd)
            {
                bc = "C";
            }
            string sql = string.Format(@"SELECT *,Convert(decimal(9,0),sssl/DATEDIFF(MINUTE,sbsj ,GETDATE())*480) azmqxlkwcl,Convert(decimal(9,0),sssl/DATEDIFF(MINUTE,isnull(sbsj,'{0} '+initStart)  ,GETDATE())*480)-pcsl as yk FROM (
select a.id,a.ControlCode,Devicename, a.Name,a.Shift,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,(select top 1 b.starttime from OA_PMCSCPGTo b where b.mainid=a.id) sbsj,CONVERT(DECIMAL(9,0) ,
CONVERT(DECIMAL(9,0),(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ))/480*(
CONVERT(DECIMAL(9,0), DATEDIFF(MINUTE,(select top 1 b.starttime from OA_PMCSCPGTo b where b.mainid=a.id) ,GETDATE()))
)) llz,f.starttime as initStart,
Convert(decimal(9,0), (select count(*) from MFG_ProductInfo 
where dateTime >= (select top 1 b.starttime from OA_PMCSCPGTo b where b.mainid=a.id) 
  and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and jobNum = a.ControlCode)*isnull(REPLACE(a.zz,'&nbsp;','1'),1))-
 Convert(decimal(9,0),  (select count(*) from MFG_ProductInfo 
where dateTime >= (select top 1 b.starttime from OA_PMCSCPGToWrongto b where b.mainid=a.id) 
  and dateTime <= (select top 1 b.stoptime from OA_PMCSCPGToWrongto b where b.mainid=a.id) 
  and jobNum = a.ControlCode)*isnull(REPLACE(a.zz,'&nbsp;','1'),1))
   sssl from OA_PMCSCPG a left join OA_ABCBaiCitime f on a.Shift = f.Shift   where Datework='{0}'  
  AND a.shift = '{1}' and Devicename not in ('PKG')
  ) t

", day,bc);

            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            Hashtable ht = new Hashtable();
            DataView dv = dt.DefaultView;
            string html = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (Convert.ToInt32(dt.Rows[i]["sssl"].ToString() == "" ? "0" : dt.Rows[i]["sssl"].ToString()) >= Convert.ToInt32(dt.Rows[i]["llz"].ToString() == ""?"0": dt.Rows[i]["llz"].ToString()))
                {
                    html += @"<tr style='height:70px;width:250px'>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["Devicename"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["Name"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["pcsl"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["llz"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:green;' align='center'>" + dt.Rows[i]["sssl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:green;' align='center'>" + dt.Rows[i]["azmqxlkwcl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:green;' align='center'>" + dt.Rows[i]["yk"].ToString() + "</td>" +
               "</tr>";
                }
                else
                {
                    html += @"<tr style='height:70px;width:250px'>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["Devicename"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["Name"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["pcsl"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt.Rows[i]["llz"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;' align='center'>" + dt.Rows[i]["sssl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;' align='center'>" + dt.Rows[i]["azmqxlkwcl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;' align='center'>" + dt.Rows[i]["yk"].ToString() + "</td>" +
               "</tr>";
                }
               
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = html }.ToString());

        }
        public ActionResult IndexSCPGD()
        {
            return View();
        }

        public ActionResult IndexSCPGDLB()
        {
            return View();
        }

        public ActionResult BindSCPGDLB(int Start, int End)
        {
            string day = "";
            string dayAdd = "";
            if (DateTime.Now <= Convert.ToDateTime(DateTime.Now.ToShortDateString() + " 09:00:00"))
            {
                day = DateTime.Now.AddDays(-1).ToShortDateString().Replace("/", "-");
                dayAdd = DateTime.Now.ToShortDateString().Replace("/", "-");
            }
            else
            {
                day = DateTime.Now.ToShortDateString().Replace("/", "-");
                dayAdd = DateTime.Now.AddDays(1).ToShortDateString().Replace("/", "-");
            }

            string bc = "A";
            DateTime dtAStart = Convert.ToDateTime(day + " 08:30:00");
            DateTime dtAEnd = Convert.ToDateTime(day + " 16:30:00");
            DateTime dtCurrent = DateTime.Now;
            if (dtCurrent >= dtAStart && dtCurrent < dtAEnd)
            {
                bc = "A";
            }

            DateTime dtBStart = Convert.ToDateTime(day + " 16:30:00");
            DateTime dtBEnd = Convert.ToDateTime(dayAdd + " 00:30:00");
            if (dtCurrent >= dtBStart && dtCurrent < dtBEnd)
            {
                bc = "B";
            }
            DateTime dtCStart = Convert.ToDateTime(dayAdd + " 00:30:00");
            DateTime dtCEnd = Convert.ToDateTime(dayAdd + " 08:30:00");
            if (dtCurrent >= dtCStart && dtCurrent < dtCEnd)
            {
                bc = "C";
            }
            string sql = string.Format(@"SELECT zp=(select zp from base_user where code=Worknumber),*,Convert(decimal(9,0),sssl/DATEDIFF(MINUTE,sbsj ,GETDATE())*480) azmqxlkwcl,Convert(decimal(9,0),sssl/DATEDIFF(MINUTE,isnull(sbsj,'{0} '+initStart)  ,GETDATE())*480)-pcsl as yk FROM (
select a.id,a.ControlCode,Devicename, a.worknumber,a.Name,a.Shift,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,(select top 1 b.starttime from OA_PMCSCPGTo b where b.mainid=a.id) sbsj,CONVERT(DECIMAL(9,0) ,
CONVERT(DECIMAL(9,0),(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ))/480*(
CONVERT(DECIMAL(9,0), DATEDIFF(MINUTE,(select top 1 b.starttime from OA_PMCSCPGTo b where b.mainid=a.id) ,GETDATE()))
)) llz,f.starttime as initStart,
Convert(decimal(9,0), (select count(*) from MFG_ProductInfo 
where dateTime >= (select top 1 b.starttime from OA_PMCSCPGTo b where b.mainid=a.id) 
  and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and jobNum = a.ControlCode)*isnull(REPLACE(a.zz,'&nbsp;','1'),1))-
 Convert(decimal(9,0),  (select count(*) from MFG_ProductInfo 
where dateTime >= (select top 1 b.starttime from OA_PMCSCPGToWrongto b where b.mainid=a.id) 
  and dateTime <= (select top 1 b.stoptime from OA_PMCSCPGToWrongto b where b.mainid=a.id) 
  and jobNum = a.ControlCode)*isnull(REPLACE(a.zz,'&nbsp;','1'),1))
   sssl from OA_PMCSCPG a left join OA_ABCBaiCitime f on a.Shift = f.Shift   where Datework='{0}'  
  AND a.shift = '{1}' and Devicename not in ('PKG')
  ) t

", day, bc);

            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            DataTable dt2 = dt.Copy();
            dt2.Rows.Clear();
            if (End > dt.Rows.Count)
            {
                End = dt.Rows.Count - 1;
            }
            for (int i = Start; i < End; i++)
            {
                dt2.Rows.Add(dt.Rows[i].ItemArray);
            }
            dt2.AcceptChanges();
            string html = "";
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                if (Convert.ToInt32(dt2.Rows[i]["sssl"].ToString() == "" ? "0" : dt2.Rows[i]["sssl"].ToString()) >= Convert.ToInt32(dt2.Rows[i]["llz"].ToString() == "" ? "0" : dt2.Rows[i]["llz"].ToString()))
                {
                    html += @"<tr style='height:70px;width:250px'>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["Devicename"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["Name"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["pcsl"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["llz"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["sssl"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["azmqxlkwcl"].ToString() + "</td>" +
              " <td style='font-size:30px;' align='center'>" + dt2.Rows[i]["yk"].ToString() + "</td>" +
               "</tr>";
                }
                else
                {
                    html += @"<tr style='height:70px;width:250px'>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["Devicename"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["Name"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["pcsl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["llz"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["sssl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["azmqxlkwcl"].ToString() + "</td>" +
              " <td style='font-size:30px;background-color:red;color:white;' align='center'>" + dt2.Rows[i]["yk"].ToString() + "</td>" +
               "</tr>";
                }

            }
            var JsonData = new
            {
                rows = dt2,
            };
            return Content(JsonData.ToJson());
        }
    }
}