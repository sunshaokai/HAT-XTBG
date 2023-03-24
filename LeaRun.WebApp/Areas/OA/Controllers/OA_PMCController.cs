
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
    public class OA_PMCController : PublicController<OA_SalesOrdMaster>
    {
        public ActionResult PmcMainDataList(string saleOrd, JqGridParamDataAccess jqgridparam)
        {
            string sql = "";
            string sqlWhere = "";
            if (!string.IsNullOrEmpty(saleOrd))
            {
                sqlWhere = string.Format(" and SalesOrd='{0}' ", saleOrd);
            }

            sql = string.Format(@"
SELECT t.SalesOrd,t.ShipTo,t.ItemNum,t.Line ,t.Descr,t.UM,t.QtyOrded,
                t.QtyShipped ,
				t.QtyOrded-t.QtyShipped AS QtyWf,
				ISNULL(可用库存,0) AS StockNum,
				t.Comments,t.OrdDate,t.DueDate ,
				CONVERT(VARCHAR(20),预计完成日期,23) AS ExpEndDate,
				ytjxssl=isnull((select sum(cast(isnull(yfnum,0) as int)) from dbo.OA_SalesOrdMaster o where o.salesord=t.SalesOrd and o.itemnum=t.ItemNum and o.Line=t.Line),0),
								wtjxssl=isnull(t.QtyOrded - isnull((select sum(cast(isnull(yfnum,0) as int)) from dbo.OA_SalesOrdMaster o where o.salesord=t.SalesOrd and o.itemnum=t.ItemNum  and o.Line=t.Line),0),0)
                FROM(
				SELECT a.SalesOrd,b.ItemNum,b.Line,a.ShipTo,c.Descr,c.UM,b.QtyOrded,b.QtyShipped,
                (SELECT TOP 1 Comments FROM [10.2.50.27].MYOA.dbo.T_QAD_SalesOrdDetail m WHERE m.SalesOrd=b.SalesOrd AND m.Line=b.Line AND m.Marks=1)  AS Comments,
                CONVERT(VARCHAR(20),a.OrdDate,23) AS OrdDate,CONVERT(VARCHAR(20),a.DueDate,23) AS DueDate,
                CASE WHEN c.PurMfg='P' OR (c.PurMfg='M' AND c.RoutingCode LIKE'SUB%') THEN (SELECT top 1 ISNULL(t.WarehousNum,0) FROM [10.2.50.27].MYOA.dbo.T_Pmc_Pur t WHERE t.Marks=1 AND t.SaleOrd=a.SalesOrd AND t.ItemNum=b.ItemNum AND t.Line=b.Line) 
                ELSE (SELECT top 1 ISNULL(t.StockNum,0) FROM [10.2.50.27].MYOA.dbo.T_Pmc_Mfg t WHERE t.Marks=1 AND t.SaleOrd=a.SalesOrd AND t.ItemNum=b.ItemNum AND t.Line=b.Line)END AS 可用库存,
                CASE WHEN c.PurMfg='P' OR (c.PurMfg='M' AND c.RoutingCode LIKE'SUB%') THEN (SELECT top 1 ISNULL(t.ModifyExpDate,t.ExpArrivalDate) FROM [10.2.50.27].MYOA.dbo.T_Pmc_Pur t WHERE t.Marks=1 AND t.SaleOrd=a.SalesOrd AND t.ItemNum=b.ItemNum AND t.Line=b.Line) 
                ELSE (SELECT top 1 t.ExpEndDate FROM [10.2.50.27].MYOA.dbo.T_Pmc_Mfg t WHERE t.Marks=1 AND t.SaleOrd=a.SalesOrd AND t.ItemNum=b.ItemNum AND t.Line=b.Line)END AS 预计完成日期             
			    FROM [10.2.50.27].MYOA.dbo.T_QAD_SalesOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                INNER JOIN [10.2.50.27].QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
                WHERE a.Marks=1 AND b.QtyOrded>b.QtyShipped 	
				) AS t 
				where t.可用库存>=0 {0} ", sqlWhere);
            List<DbParameter> parameter = new List<DbParameter>();
            
            DataTable dt = DataFactory.Database().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            int a = dt.Rows.Count;
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                rows = dt,
            };
           

            return Content(JsonData.ToJson());
        }
        private static List<OA_SalesOrdMaster> pmcDataList = new List<OA_SalesOrdMaster>();


        public ActionResult FormSalesView(string pmcData)
        {
            return View();
        }
        public ActionResult SaveRowData(string oldId,string YfNum)
        {
            string strJson = "";
            OA_SalesOrdMaster entity = new OA_SalesOrdMaster();
            for (int i = 0; i < pmcDataList.Count; i++)
            {
                if (pmcDataList[i].id == oldId)
                {
                    entity = pmcDataList[i];
                    entity.YfNum = YfNum;
                    //if(Convert.ToDouble( pmcDataListTemp.YfNum)> Convert.ToDouble(pmcDataListTemp.QtyWf))
                    //{
                    //    return Content(new JsonMessage { Success = false, Code = entity.id.ToString(), Message = "预计发货量不能大于未发货量！" }.ToString());
                    //}
                    string sqlStr = "select * from OA_SalesOrdMaster where id='"+entity.id+"'";
                    OA_SalesOrdMaster tempEntity = DataFactory.Database().FindEntityBySql<OA_SalesOrdMaster>(sqlStr);
                    //OA_SalesOrdMaster tempEntity = DataFactory.Database().FindEntity<OA_SalesOrdMaster>(entity.id);
                    if (tempEntity.id != null && tempEntity.id != "")
                    {
                        StringBuilder sql = new StringBuilder(string.Format(@"UPDATE [dbo].[OA_SalesOrdMaster] SET YfNum = '{0}'  WHERE id='{1}'", entity.YfNum, entity.id));
                        int IsOk = DataFactory.Database().ExecuteBySql(sql);
                        //if (IsOk > 0)
                        //{
                            strJson = IsOk.ToJson();
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Judy.Sheng@Herm-Archer.com" },null,new string[] { "kyle.sun@herm-archer.com"},null,"PMC发出了发货数据通知","请根据PMC提出的发货数据制作发货单！");
                        //}
                    }
                    else
                    {
                        int IsOk = repositoryfactory.Repository().Insert(entity);
                        if (IsOk > 0)
                        {
                            strJson = IsOk.ToJson();
                        }
                    }
                }
            }
            

            return Content(strJson);
        }
        public ActionResult GetGridListValue(JqGridParam jqgridparam)
        {
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                rows = pmcDataList,
            };

            return Content(JsonData.ToJson());
        }

        public ActionResult SetRowData(string pmcData, JqGridParam jqgridparam)
        {
            pmcDataList = pmcData.JonsToList<OA_SalesOrdMaster>();
            for (int i = 0; i < pmcDataList.Count; i++)
            {
                pmcDataList[i].Create();
                //    int IsOk = repositoryfactory.Repository().Insert(pmcDataList[i]);
            }
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                rows = pmcDataList,
            };
         
            return Content(JsonData.ToJson());
        }
    }
}
