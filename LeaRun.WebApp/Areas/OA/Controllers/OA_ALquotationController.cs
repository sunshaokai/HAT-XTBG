using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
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
using Aspose.Pdf;
using Aspose.Pdf.Devices;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ProjectReport[OA_ProjectReport]控制器
    /// </summary>
    public class OA_ALquotationController : Controller
    {
        OA_ALquotationBll OA_ALquotationBll = new OA_ALquotationBll();
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonNew( string KeyValue, JqGridParamDataAccess jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                if (jqgridparam.rows == 0)
                {
                    jqgridparam.rows = 100;
                }
                DataTable ListData = OA_ALquotationBll.GetPageList(KeyValue, ref jqgridparam);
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
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJsonSon(string InsId,string KeyValue)
         {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_ALquotationBll.GetPageListSon(InsId, KeyValue);
                var JsonData = new
                {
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
        public void export(string KeyValue)
        {
            string strSql = string.Format(@"select * from [10.2.50.27].FlowProd.dbo.ART00521539224358188_Ins where InsID = '{0}'", KeyValue);
            DataTable dtre = DataFactory.Database().FindTableBySql(strSql.ToString());
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string filename = "";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            di.Add(new int[] { 7, 2 }, dtre.Rows[0]["item26"].ToString());
            di.Add(new int[] { 7, 6 }, dtre.Rows[0]["item56"].ToString());
            string sql = string.Format(@"select * from [10.2.50.27].FlowProd.dbo.ART00521539224358188ITEM39 where InsID = '{0}'", KeyValue);
            DataTable ListDataBT = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(ListDataBT))
            {
                for (int i = 0; i < ListDataBT.Rows.Count; i++)
                {
                    di.Add(new int[] { 10 + i, 1 }, ListDataBT.Rows[i]["item1"].ToString());
                    di.Add(new int[] { 10 + i, 2 }, ListDataBT.Rows[i]["item2"].ToString());
                    di.Add(new int[] { 10 + i, 3 }, ListDataBT.Rows[i]["item3"].ToString());
                    di.Add(new int[] { 10 + i, 4 }, ListDataBT.Rows[i]["item4"].ToString());
                    di.Add(new int[] { 10 + i, 5 }, ListDataBT.Rows[i]["item5"].ToString());
                    di.Add(new int[] { 10 + i, 6 }, ListDataBT.Rows[i]["item6"].ToString());
                    di.Add(new int[] { 10 + i, 7 }, ListDataBT.Rows[i]["item7"].ToString());
                    di.Add(new int[] { 10 + i, 8 }, ListDataBT.Rows[i]["item9"].ToString());
                    di.Add(new int[] { 10 + i, 9 }, ListDataBT.Rows[i]["item10"].ToString());
                    di.Add(new int[] { 10 + i, 10 }, ListDataBT.Rows[i]["item12"].ToString());
                    di.Add(new int[] { 10 + i, 11 }, ListDataBT.Rows[i]["item13"].ToString());
                    di.Add(new int[] { 10 + i, 12 }, ListDataBT.Rows[i]["item14"].ToString());
                }
            }
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\阿里报价模板.xls");
            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            filename = Server.UrlDecode(name + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
}
}