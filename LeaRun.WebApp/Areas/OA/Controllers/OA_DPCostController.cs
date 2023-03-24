
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OA_DPCostController : Controller
    {
        //
        // GET: 用于获取工艺费用明细

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult PRCSCT(string keywords, JqGridParam jqgridparam)
        {
            string sql = string.Empty; 
            if (keywords != null && keywords != "")
            {
                string[] PurOrdArray = keywords.Split(',');
                string sqladd = "";
                for (int i = 0; i < PurOrdArray.Length; i++)
                {
                    if (sqladd == "")
                    {
                        sqladd += "a.MeCode='" + PurOrdArray[i].ToString() + "' ";
                    }
                    else
                    {
                        sqladd += "or a.MeCode='" + PurOrdArray[i].ToString() + "'";
                    }
                }
                sql = string.Format(@"SELECT a.ID,a.TemplateName,a.MeCode,b.Name,a.MeNumDesc,a.WorkCenter,a.Device,c.DeviceDesc,
                a.PrepTime,CAST(ROUND(a.PrepTime*c.UnitLCost,4) AS decimal(18,4)) AS PrepLCost,
                CAST(ROUND(a.PrepTime*c.UnitMCost,4) AS decimal(18,4)) AS PrepMCost,a.ProdTime,
                CAST(ROUND(a.ProdTime*c.UnitLCost,4) AS decimal(18,4)) AS ProdLCost,
                CAST(ROUND(a.ProdTime*c.UnitMCost,4) AS decimal(18,4)) AS ProdMCost,a.ScrapRate,
                CAST(ROUND((SELECT SUM(ISNULL(t.Price/t.LifeTime,0)) FROM dbo.T_Me_ToolDetail t 
                WHERE t.Marks=1 AND t.MeToolId=a.ID),4) AS decimal(18,4)) AS ToolCost
                FROM dbo.T_Me_Tool a
                INNER JOIN dbo.S_Code b ON a.MeNum=b.Code AND b.CodeGroup='2012' and b.Marks=1
                INNER JOIN dbo.T_Me_Device c ON a.Device=c.Device
                WHERE a.Marks=1 and ({0})
                ORDER BY a.MeCode ASC,b.SortNum ASC  ", sqladd);
            }
            else
            {
                sql = string.Format(@"SELECT a.ID,a.TemplateName,a.MeCode,b.Name,a.MeNumDesc,a.WorkCenter,a.Device,c.DeviceDesc,
                a.PrepTime,CAST(ROUND(a.PrepTime*c.UnitLCost,4) AS decimal(18,4)) AS PrepLCost,
                CAST(ROUND(a.PrepTime*c.UnitMCost,4) AS decimal(18,4)) AS PrepMCost,a.ProdTime,
                CAST(ROUND(a.ProdTime*c.UnitLCost,4) AS decimal(18,4)) AS ProdLCost,
                CAST(ROUND(a.ProdTime*c.UnitMCost,4) AS decimal(18,4)) AS ProdMCost,a.ScrapRate,
                CAST(ROUND((SELECT SUM(ISNULL(t.Price/t.LifeTime,0)) FROM dbo.T_Me_ToolDetail t 
                WHERE t.Marks=1 AND t.MeToolId=a.ID),4) AS decimal(18,4)) AS ToolCost
                FROM dbo.T_Me_Tool a
                INNER JOIN dbo.S_Code b ON a.MeNum=b.Code AND b.CodeGroup='2012' and b.Marks=1
                INNER JOIN dbo.T_Me_Device c ON a.Device=c.Device
                WHERE a.Marks=1 
                ORDER BY a.MeCode ASC,b.SortNum ASC  ");
            }
            DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sql);
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                rows = dt,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult Index1()
        {
            return View();
        }
        public ActionResult PRCSCT1(string keywords, JqGridParam jqgridparam)
        {
            string qid = Request.QueryString["QID"];
            StringBuilder strTable = new StringBuilder();
            string tableStyle = @"style='border:1px solid black;border-collapse:collapse;'";
            string headStyle = @"style='border:1px solid black;font-weight:900;text-align:center; background-color:#77DDFF;padding: 0 5px;'";
            string headStyleCG = @"style='border:1px solid black;font-weight:900;text-align:center; background-color:#FFA042;padding: 0 5px;'";
            string tdStyle = @"style='border:1px solid black;text-align:center;padding: 0 5px;'";
            string tdRedStyle = @"style='border:1px solid black;color:red;font-weight:900;text-align:center;padding: 0 5px;'";
            strTable.Append("工艺费用监控  " + DateTime.Now.ToString("yyyy-MM-dd").Replace("/", "-"));
            strTable.AppendFormat("<table {0}>", tableStyle);
            strTable.Append("<tr>");
            strTable.AppendFormat("<td {0}>工艺代码</td>", headStyle);
            strTable.AppendFormat("<td {0}>工序代码</td>", headStyle);
            strTable.AppendFormat("<td {0}>工序描述</td>", headStyle);
            strTable.AppendFormat("<td {0}>工作中心</td>", headStyle);
            strTable.AppendFormat("<td {0}>设备代码</td>", headStyle);
            strTable.AppendFormat("<td {0}>设备描述</td>", headStyle);
            strTable.AppendFormat("<td {0}>准备时间</td>", headStyle);
            strTable.AppendFormat("<td {0}>准备人工</td>", headStyle);
            strTable.AppendFormat("<td {0}>准备制费</td>", headStyleCG);
            strTable.AppendFormat("<td {0}>生产时间</td>", headStyleCG);
            strTable.AppendFormat("<td {0}>生产人工</td>", headStyleCG);
            strTable.AppendFormat("<td {0}>生产制费</td>", headStyleCG);
            strTable.AppendFormat("<td {0}>报废率</td>", headStyleCG);
            strTable.AppendFormat("<td {0}>工装费用</td>", headStyleCG);
            strTable.Append("</tr>");
            string sql = string.Empty;
            string sqladd = "";
            if (keywords != null && keywords != "")
            {
                string[] PurOrdArray = keywords.Split(',');
    
                for (int i = 0; i < PurOrdArray.Length; i++)
                {
                    if (sqladd == "")
                    {
                        sqladd += "a.MeCode='" + PurOrdArray[i].ToString() + "' ";
                    }
                    else
                    {
                        sqladd += "or a.MeCode='" + PurOrdArray[i].ToString() + "'";
                    }
                }
                sql = string.Format(@"select e.ID,e.TemplateName,e.MeCode,e.Name,e.MeNumDesc,e.WorkCenter,e.Device,e.DeviceDesc,
(CASE WHEN e.PrepTime IS NULL THEN 0 ELSE e.PrepTime END) AS PrepTime,(CASE WHEN e.PrepLCost IS NULL THEN 0 ELSE e.PrepLCost END) AS PrepLCost,
(CASE WHEN e.PrepMCost IS NULL THEN 0 ELSE e.PrepMCost END) AS PrepMCost,(CASE WHEN e.ProdTime IS NULL THEN 0 ELSE e.ProdTime END) AS ProdTime,
(CASE WHEN e.ProdLCost IS NULL THEN 0 ELSE e.ProdLCost END) AS ProdLCost,(CASE WHEN e.ProdMCost IS NULL THEN 0 ELSE e.ProdMCost END) AS ProdMCost,
(CASE WHEN e.ScrapRate IS NULL THEN 0 ELSE e.ScrapRate END) AS ScrapRate,(CASE WHEN ToolCost IS NULL THEN 0 ELSE ToolCost END) AS ToolCost from(
SELECT a.ID,a.TemplateName,a.MeCode,b.Name,a.MeNumDesc,a.WorkCenter,a.Device,c.DeviceDesc,
                a.PrepTime,CAST(ROUND(a.PrepTime*c.UnitLCost,4) AS decimal(18,4)) AS PrepLCost,
                CAST(ROUND(a.PrepTime*c.UnitMCost,4) AS decimal(18,4)) AS PrepMCost,a.ProdTime,
                CAST(ROUND(a.ProdTime*c.UnitLCost,4) AS decimal(18,4)) AS ProdLCost,
                CAST(ROUND(a.ProdTime*c.UnitMCost,4) AS decimal(18,4)) AS ProdMCost,a.ScrapRate,
                CAST(ROUND((SELECT SUM(ISNULL(t.Price/t.LifeTime,0)) FROM dbo.T_Me_ToolDetail t
                WHERE t.Marks=1 AND t.MeToolId=a.ID),4) AS decimal(18,4)) AS ToolCost ,b.SortNum
                FROM dbo.T_Me_Tool a
                INNER JOIN dbo.S_Code b ON a.MeNum=b.Code AND b.CodeGroup='2012' and b.Marks=1
                INNER JOIN dbo.T_Me_Device c ON a.Device=c.Device
                WHERE a.Marks=1 and ({0})) as e
                ORDER BY e.MeCode ASC,e.SortNum ASC     ", sqladd);
            }
            else
            {
                sql = string.Format(@"select e.ID,e.TemplateName,e.MeCode,e.Name,e.MeNumDesc,e.WorkCenter,e.Device,e.DeviceDesc,
(CASE WHEN e.PrepTime IS NULL THEN 0 ELSE e.PrepTime END) AS PrepTime,(CASE WHEN e.PrepLCost IS NULL THEN 0 ELSE e.PrepLCost END) AS PrepLCost,
(CASE WHEN e.PrepMCost IS NULL THEN 0 ELSE e.PrepMCost END) AS PrepMCost,(CASE WHEN e.ProdTime IS NULL THEN 0 ELSE e.ProdTime END) AS ProdTime,
(CASE WHEN e.ProdLCost IS NULL THEN 0 ELSE e.ProdLCost END) AS ProdLCost,(CASE WHEN e.ProdMCost IS NULL THEN 0 ELSE e.ProdMCost END) AS ProdMCost,
(CASE WHEN e.ScrapRate IS NULL THEN 0 ELSE e.ScrapRate END) AS ScrapRate,(CASE WHEN ToolCost IS NULL THEN 0 ELSE ToolCost END) AS ToolCost from(
SELECT a.ID,a.TemplateName,a.MeCode,b.Name,a.MeNumDesc,a.WorkCenter,a.Device,c.DeviceDesc,
                a.PrepTime,CAST(ROUND(a.PrepTime*c.UnitLCost,4) AS decimal(18,4)) AS PrepLCost,
                CAST(ROUND(a.PrepTime*c.UnitMCost,4) AS decimal(18,4)) AS PrepMCost,a.ProdTime,
                CAST(ROUND(a.ProdTime*c.UnitLCost,4) AS decimal(18,4)) AS ProdLCost,
                CAST(ROUND(a.ProdTime*c.UnitMCost,4) AS decimal(18,4)) AS ProdMCost,a.ScrapRate,
                CAST(ROUND((SELECT SUM(ISNULL(t.Price/t.LifeTime,0)) FROM dbo.T_Me_ToolDetail t
                WHERE t.Marks=1 AND t.MeToolId=a.ID),4) AS decimal(18,4)) AS ToolCost ,b.SortNum
                FROM dbo.T_Me_Tool a
                INNER JOIN dbo.S_Code b ON a.MeNum=b.Code AND b.CodeGroup='2012' and b.Marks=1
                INNER JOIN dbo.T_Me_Device c ON a.Device=c.Device
                WHERE a.Marks=1 ) as e
                ORDER BY e.MeCode ASC,e.SortNum ASC   ");
            }
            DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sql);
            string strCode = "";
            double dbZbtime=0.0, dbZbrg = 0.0, dbZbfy = 0.0, dbScsj = 0.0, dbScrg = 0.0, dbScfy = 0.0, dbBfl = 1.0, dbGzfy = 0.0;
            if (dt.Rows.Count>0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (strCode == ""|| strCode== dt.Rows[i]["MeCode"].ToString())
                    {
                        strTable.Append("<tr>");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["MeCode"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["Name"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["MeNumDesc"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["WorkCenter"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["Device"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["DeviceDesc"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["PrepTime"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["PrepLCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["PrepMCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ProdTime"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ProdLCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ProdMCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ScrapRate"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ToolCost"].ToString());
                        strTable.Append("</tr>");
                        dbZbtime += Convert.ToDouble(dt.Rows[i]["PrepTime"].ToString());
                        dbZbrg += Convert.ToDouble(dt.Rows[i]["PrepLCost"].ToString());
                        dbZbfy += Convert.ToDouble(dt.Rows[i]["PrepMCost"].ToString());
                        dbScsj += Convert.ToDouble(dt.Rows[i]["ProdTime"].ToString());
                        dbScrg += Convert.ToDouble(dt.Rows[i]["ProdLCost"].ToString());
                        dbScfy += Convert.ToDouble(dt.Rows[i]["ProdMCost"].ToString());
                        dbBfl *= (1.0-Convert.ToDouble(dt.Rows[i]["ScrapRate"].ToString())/100.0);
                        dbGzfy += Convert.ToDouble(dt.Rows[i]["ToolCost"].ToString());
                    }
                    else if(strCode != dt.Rows[i]["MeCode"].ToString())
                    {
                        strTable.Append("<tr>");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "小计");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbfy + dbZbrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbGzfy + dbScfy + dbScrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbtime);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbfy);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbScsj);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbScrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbScfy);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, ((1 - dbBfl) * 100).ToString("0.00")+"%");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbGzfy);
                        strTable.Append("</tr>");

                        strTable.Append("<tr>");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["MeCode"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["Name"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["MeNumDesc"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["WorkCenter"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["Device"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["DeviceDesc"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["PrepTime"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["PrepLCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["PrepMCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ProdTime"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ProdLCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ProdMCost"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ScrapRate"].ToString());
                        strTable.AppendFormat("<td {0}>{1}</td>", tdStyle, dt.Rows[i]["ToolCost"].ToString());
                        strTable.Append("</tr>");
                        dbZbtime = 0.0;
                        dbZbrg = 0.0;
                        dbZbfy = 0.0;
                        dbScsj = 0.0;
                        dbScrg = 0.0;
                        dbScfy = 0.0;
                        dbBfl = 1.0;
                        dbGzfy = 0.0;
                        dbZbtime += Convert.ToDouble(dt.Rows[i]["PrepTime"].ToString());
                        dbZbrg += Convert.ToDouble(dt.Rows[i]["PrepLCost"].ToString());
                        dbZbfy += Convert.ToDouble(dt.Rows[i]["PrepMCost"].ToString());
                        dbScsj += Convert.ToDouble(dt.Rows[i]["ProdTime"].ToString());
                        dbScrg += Convert.ToDouble(dt.Rows[i]["ProdLCost"].ToString());
                        dbScfy += Convert.ToDouble(dt.Rows[i]["ProdMCost"].ToString());
                        dbBfl *= (1.0 - Convert.ToDouble(dt.Rows[i]["ScrapRate"].ToString()) / 100.0);
                        dbGzfy += Convert.ToDouble(dt.Rows[i]["ToolCost"].ToString());
                    }
                    if(i== dt.Rows.Count-1)
                    {
                        strTable.Append("<tr>");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "小计");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbfy + dbZbrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbGzfy + dbScfy + dbScrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, "");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbtime);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbZbfy);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbScsj);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbScrg);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbScfy);
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, ((1-dbBfl) * 100).ToString("0.00")+"%");
                        strTable.AppendFormat("<td {0}>{1}</td>", tdRedStyle, dbGzfy);
                        strTable.Append("</tr>");

                    }
                    strCode = dt.Rows[i]["MeCode"].ToString();
                }
            }
            strTable.Append(@"</table>");

            //向T_Me_Tool_QID中添加数据
            
            sqladd = "";
            if (keywords != null && keywords != "")
            {
                string[] PurOrdArray = keywords.Split(',');

                for (int i = 0; i < PurOrdArray.Length; i++)
                {
                    if (sqladd == "")
                    {
                        sqladd += "MeCode='" + PurOrdArray[i].ToString() + "' ";
                    }
                    else
                    {
                        sqladd += "or MeCode='" + PurOrdArray[i].ToString() + "'";
                    }
                }
            }
            string sqlIn = "";
            if (keywords != null && keywords != "")
            {
                keywords = keywords.Trim(',');
                string[] PurOrdArray = keywords.Split(',');
                
                for (int i = 0; i < PurOrdArray.Length; i++)
                {
                    if (sqlIn == "")
                    {
                        sqlIn += "'" + PurOrdArray[i].ToString() + "'";
                    }
                    else
                    {
                        sqlIn += ",'" + PurOrdArray[i].ToString() + "'";
                    }
                }
            }


            //删除子表中的数据
            StringBuilder sqlDeleteDetail = new StringBuilder();
            sqlDeleteDetail.AppendFormat("delete T_Me_ToolDetail_QID where MeToolId in ( select idold from T_Me_Tool_QID where 1=1 and QID='{0}' and MeCode in({1}))", qid,sqlIn);
            DataFactory.Database().ExecuteBySql(sqlDeleteDetail);

            //删除 T_me_Tool_QID 的数据
            StringBuilder sqlDelete = new StringBuilder();
            sqlDelete.AppendFormat("delete T_Me_Tool_QID where QID='{0}' and {1}", qid, sqladd);
            DataFactory.Database().ExecuteBySql(sqlDelete);

            //DataFactory.Database().Delete("T_Me_Tool_QID", "QID", qid);
            StringBuilder insert = new StringBuilder();
            insert.AppendFormat(@"insert into T_Me_Tool_QID select 
                NEWID() as ID, [TemplateName], [MeCode], [MeDesc], [MeNum], [MeNumDesc], [WorkCenter], [Device], [PrepTime], [ProdTime], [ScrapRate], [ToolCode], [ToolType], [InvestType], [MinOrdQty], [AdvanceTime], [PayDays], [Num], [Price], [LifeTime], [AddUser], [AddTime], [Marks], [ToolSpec], [SOPDate], [SOPCode]
                ,CAST( '{0}' as varchar(100)) as QID , [ID] as IDOld from [10.2.50.27].[MYOA].dbo.T_Me_Tool where {1}", qid, sqladd);
            DataFactory.Database().ExecuteBySql(insert);

            //向 T_Me_ToolDetail_QID 中插入数据
            StringBuilder insertDetail = new StringBuilder();
            insertDetail.AppendFormat(@"insert into T_Me_ToolDetail_QID select * from [10.2.50.27].[MYOA].dbo.T_Me_ToolDetail where MeToolId in(
                select ID from [10.2.50.27].[MYOA].dbo.T_Me_Tool where MeCode in({0}))", sqlIn);
            DataFactory.Database().ExecuteBySql(insertDetail);

            return Content(strTable.ToString());
        }
    }

}
