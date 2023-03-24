using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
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
using System.Collections;
using System.IO;
using LeaRun.Entity.OA;
using Newtonsoft.Json.Linq;
using LeaRun.Entity.PMC;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// </summary>
    /// 
    public class SalerController : PublicController<Base_Saler>
    {
        SalerBll sb = new SalerBll();

        public ActionResult Index1()
        {
            return View();
        }
        public ActionResult SalesOrder()
        {
            return View();
        }
        public ActionResult SalesOrderForm()
        {
            return View();
        }
        public ActionResult SalesFXIndex()
        {
            return View();
        }
        public ActionResult SalesFXForm()
        {
            return View();
        }
        public ActionResult SalesFXDetail()
        {
            return View();
        }
        public ActionResult FindSalerData(string keywords, string year, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.FindSalerData(keywords, year, ref jqgridparam);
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

        #region 通过webservice同步数据
        public static void DataSynWebService(string taskName)
        {
            QADService.QadDataServiceSoapClient qad = new QADService.QadDataServiceSoapClient();
            string success = qad.SynQadData(taskName);
        }
        #endregion
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string year, string saleType, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.GetPageList(year, saleType, ref jqgridparam);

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

        public ActionResult SetRowData(Base_Saler Data)
        {
            try
            {
                return Content(JsonConvert.SerializeObject(sb.SetSalerData(Data)));
            }
            catch (Exception) { }
            return null;
        }

        public void SaveRowData(T_SaleData Data)//保存
        {
            if (string.IsNullOrEmpty(Data.ID))
            {
                return;
            }
            sb.SaveRowData(Data.ID, Data.pricedifference.ToString(), Data.ExpSale.ToString());
        }

        public ActionResult GenerateData(string year)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                sb.GetSalesTableBySql(year);
                var JsonData = new
                {
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = "数据同步成功",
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
        /// </summary>
        /// <returns></returns>
        public ActionResult SynchronousQADData()
        {
            try
            {

                string sqsl = string.Format(@"select id, SoldTo
from Base_Saler where  line<>'' and line is not null");
                DataTable dt = DataFactory.Database().FindTableBySql(sqsl);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //string qsl = string.Format(" select * from [10.2.50.27].FlowProd.[dbo].[C_CRM_Customer] where Marks=1 And Isnull(Email,'') <> ''   and QADCusID like '%{0}%'", dt.Rows[i]["SoldTo"]);
                        //DataTable td = DataFactory.Database().FindTableBySql(qsl);
                        //if (td.Rows.Count>0)
                        //{
                        string sslq = string.Format(" select OrdType from [10.2.50.27].MYOA.[dbo].C_CRM_Customer where Marks=1 And Isnull(Email,'') <> ''   and QADCusID like '%{0}%'", dt.Rows[i]["SoldTo"]);
                        DataTable ddt = DataFactory.Database().FindTableBySql(sslq);
                        if (ddt.Rows.Count > 0)
                        {
                            if (ddt.Rows[0]["OrdType"].ToString() != "")
                            {
                                string rows = "";
                                if (ddt.Rows[0]["OrdType"].ToString() == "出口")
                                {
                                    rows = string.Format(@"update Base_Saler set type='2' where id='{0}'", dt.Rows[i]["id"].ToString());
                                }
                                else
                                {
                                    rows = string.Format(@"update Base_Saler set type='1' where id='{0}'", dt.Rows[i]["id"].ToString());
                                }

                                DataFactory.Database().FindTableBySql(rows);
                            }
                        }
                        //}
                    }
                }

                DataSynWebService("SalesOrderNew");
                StringBuilder sd = sb.GetStringBudiler();
                int row = DataFactory.DatabaseMore("QAD_SqlServer").ExecuteBySql(sd);
                sb.GetSalesTableBySql(DateTime.Now.Year.ToString());
                return Content(JsonConvert.SerializeObject("同步QAD成功" + row + "条"));
            }
            catch (Exception)
            {
                return Content(JsonConvert.SerializeObject("同步QAD失败"));
            }
        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        public void TrainReportExport(string year)
        {
            try
            {
                SalerBll sb = new SalerBll();
                DataTable dt = sb.FindExcelData(year);
                if (dt.Rows.Count > 0)
                {
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.Charset = "";
                    Response.AppendHeader("Content-Disposition", "attachment;filename=" + Server.UrlEncode("销售订单数据报表.xls"));
                    StringBuilder sb1 = new StringBuilder();
                    sb1.Append(HAWebMvc.Util.ExportUtil.ExportExcel(dt));
                    Response.Write(sb1.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
            catch (Exception)
            {

            }

        }
        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitxmslForm(OA_SalesFXForm entity, List<OA_SalesFXFormDetail> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                entity.CkSh = 0;
                entity.CwSh = 0;

                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_SalesFXForm Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = DataFactory.Database().FindEntity<OA_SalesFXForm>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_SalesFXFormDetail", "Salesid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (OA_SalesFXFormDetail sg in sub)
                    {
                        sg.Create();
                        sg.Salesid = KeyValue;
                        IsOk = database.Insert<OA_SalesFXFormDetail>(sg, isOpenTrans);
                        WriteLog(IsOk, sg.id, Message);
                    }
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #region 待发货处理
        public ActionResult SalesMainDataList(string saleOrd, JqGridParamDataAccess jqgridparam)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            string sql = "";
            string sqlWhere = "";
            if (!string.IsNullOrEmpty(saleOrd))
            {
                sqlWhere = " and a.SaleOrd = '" + saleOrd + "'";
            }

            sql = string.Format(@"

SELECT [id],[SalesOrd],[Line], [UM], [ShipTo], [ItemNum], [Descr], [QtyOrded], [QtyShipped], [QtyWf], [StockNum], [Comments], [OrdDate], [DueDate], [ExpEndDate], [Fhl], [YfNum],test=(select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr),isFull=(case 
when 
a.YfNum = (select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id) then 1 
 when 
 (select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id)=0 or  (select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id) is null then 0
 when 
 ((select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id) >0 and 
(select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id)<a.YfNum) then 2
else 1
 end)
          FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesOrdMaster] a  where  isclose is null  {0} ", sqlWhere);
            List<DbParameter> parameter = new List<DbParameter>();
            DataTable dt = DataFactory.Database().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                costtime = CommonHelper.TimerEnd(watch),
                rows = dt,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult SalesSearch(string saleOrd, JqGridParamDataAccess jqgridparam)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            string sql = "";
            sql = string.Format(@"
SELECT [id],[SalesOrd], [UM], [ShipTo], [ItemNum], [Descr], [QtyOrded], [QtyShipped], [QtyWf], [StockNum], [Comments], [OrdDate], [DueDate], [ExpEndDate], [Fhl], [YfNum],test=(select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr),isFull=(case 
when 
a.YfNum = (select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id) then 1 
 when 
 (select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id)=0 or  (select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id) is null then 0
 when 
 ((select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id) >0 and 
(select sum(cast(isnull(YfNum,0) as decimal)) 
from OA_SalesFXFormDetail b where b.SalesOrd=a.SalesOrd and b.ItemNum=a.ItemNum and b.descr=a.descr and b.wfhid=a.id)<a.YfNum) then 2
else 1
 end)
          FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesOrdMaster] a where SalesOrd='{0}' ", saleOrd);
            List<DbParameter> parameter = new List<DbParameter>();
            DataTable dt = DataFactory.Database().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                costtime = CommonHelper.TimerEnd(watch),
                rows = dt,
            };
            return Content(JsonData.ToJson());
        }
        #endregion




        public ActionResult GetGridListValue(string salesid, JqGridParam jqgridparam)
        {
            string sql = string.Format(@"SELECT   id='',FhDh='',CkSh='',CwSh='',c.ShipTo,CustomerShortName,Address,CustomerName,b.ContactName,b.PhoneNo,Youb='',YunF='',FhWay='',HyCompany='',GkWj='',CreateDate='',CreateUserId='',CreateUserName='',ModifyDate='',ModifyUserId='',ModifyUserName='',ProformaInvoiceId='',PackListNo='',TradingNation='',ShipCountry='',TrackNum='',currency='',hktotal='',mjtotal='',waybillnumber='',maturitydate='',receivedamount='',kpzt='',wfhid='',HyCompanyName='',控制单号=''
  FROM [10.2.50.27].[MYOA].[dbo].[C_CRM_Customer] a left join [10.2.50.27].[MYOA].[dbo].[C_CRM_CustomerContactPerson] b  on  a.ID=b.CustomerID  
  right join [YZDB_LJQXTBGZS].[dbo].[OA_SalesOrdMaster] c on c.ShipTo=a.QADCusID
  where c.id ='{0}'", salesid.Split(',')[0]);
            OA_SalesFXForm dt = DataFactory.Database().FindEntityBySql<OA_SalesFXForm>(sql);
            string sqlSelesOrder = string.Format(@"    select case when  max(FhDh) is null then '{3}' else max(FhDh)+1 end as FhDh
  from OA_SalesFXForm where year(createdate) = '{0}' and month(createdate) = '{1}' and day(createdate) = '{2}' ", DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString(), DateTime.Now.Day.ToString(), DateTime.Now.ToString("yyyyMMdd") + "01");
            DataTable da = DataFactory.Database().FindTableBySql(sqlSelesOrder);
            dt.FhDh = da.Rows[0]["FhDh"].ToString();
            return Content(dt.ToJson());
        }

        [LoginAuthorize]
        public ActionResult SetXxslsubForm(string salesid)
        {
            salesid = salesid.Replace(",", "','");
            string sql = string.Format(@"SELECT distinct  id='',c.SalesOrd,c.ItemNum,REFNO=(select top 1 ref_no from [10.2.50.27].[MYOA].[dbo].[T_SaleOrderForm] d 
  left join [10.2.50.27].[MYOA].[dbo].[T_SaleOrderDetail] e on d.id = e.formid where c.ItemNum = e.hat_code and c.SalesOrd=d.orderno order by d.addtime desc),
  REFPO=(select top 1 ref_po from [10.2.50.27].[MYOA].[dbo].[T_SaleOrderForm] d 
  left join [10.2.50.27].[MYOA].[dbo].[T_SaleOrderDetail] e on d.id = e.formid where c.ItemNum = e.hat_code and c.SalesOrd=d.orderno order by d.addtime desc)
, c.Descr,c.YFNum,Salesid='',ExpEndDate='',Comments='',wfhid=c.id,CreateDate='',CreateUserId='',CreateUserName='',ModifyDate='',ModifyUserId='',ModifyUserName=''
  FROM [10.2.50.27].[MYOA].[dbo].[C_CRM_Customer] a 
  left join [10.2.50.27].[MYOA].[dbo].[C_CRM_CustomerContactPerson] b  on  a.ID=b.CustomerID  
  right join [YZDB_LJQXTBGZS].[dbo].[OA_SalesOrdMaster] c on c.ShipTo=a.QADCusID
  where c.id in ('{0}')", salesid);
            List<OA_SalesFXFormDetail> lsg = DataFactory.Database().FindListBySql<OA_SalesFXFormDetail>(sql);

            string strJson = "";
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SalesMainList(string ShipTo, JqGridParam jqgridparam)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            string sql = "";
            if (ShipTo == "" || ShipTo == null)
            {
                sql = string.Format(@"SELECT top 100 *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm]  ORDER BY  FhDh DESC");
            }
            else
            {
                sql = string.Format(@"SELECT top 100 *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm] where  ShipTo='{0}' ORDER BY  FhDh DESC", ShipTo);
            }
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //                DataTable dete = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum, Descr+'
                //8414.90.4175
                //USED FOR TURBOCHARGER', ItemNum, refno, 'EA', yfnum,
                //dj = case when (isnull((select tOP 1 c.Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC),0))='' then 0 
                //else isnull(
                //(select TOP 1 cast(c.Price as decimal(18,6)) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC)
                //,0) end,
                //ze=isnull(
                //Cast(
                //cast(
                //(case when (isnull((select tOP 1 c.Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC),0))='' then 0 else isnull(
                //(select TOP 1 cast(c.Price as decimal(18,6)) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC)
                //,0) end) 
                //as decimal(9,2)
                //)*cast(yfnum as decimal(9,2)) 
                //as decimal(18,2)
                //)
                //,0) from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a where SalesId='" + dt.Rows[i]["id"] + "'");
                //                decimal zh = 0;
                //                for (int j = 0; j < dete.Rows.Count; j++)
                //                {
                //                    zh += Convert.ToDecimal(dete.Rows[j]["ze"]);
                //                }
                DataTable dete = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum, Descr+'
8414.90.4175
USED FOR TURBOCHARGER', REFPo, a.ItemNum, refno, 'EA', yfnum,
dj = isnull((select top 1 listprice from [10.2.50.32].[YZDB_LJQXTBGZS].dbo.Base_Saler d where  a.SalesOrd = d.salesord and a.line=d.line),0),
ze=isnull(
Cast(
isnull((select top 1 listprice from [10.2.50.32].[YZDB_LJQXTBGZS].dbo.Base_Saler d where  a.SalesOrd = d.salesord and a.line=d.line),0)*cast(yfnum as decimal(9,2)) 
as decimal(18,2)
)
,0) from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a 
where SalesId='" + dt.Rows[i]["id"] + "'");

                double zh = 0.0;
                if (dete.Rows.Count > 0)
                {
                    for (int j = 0; j < dete.Rows.Count; j++)
                    {
                        zh += Convert.ToDouble(dete.Rows[j]["ze"].ToString());
                    }
                }
                int TS = 0;
                StringBuilder HKTS = new StringBuilder();
                HKTS.AppendFormat(@"select * from [10.2.50.27].MYOA.dbo.C_CRM_Customer where CustomerShortName='{0}'", dt.Rows[i]["customershortname"]);
                DataTable listHK = DataFactory.Database().FindTableBySql(HKTS.ToString());
                if (DataHelper.IsExistRows(listHK))
                {
                    if (listHK.Rows[0]["fkway"].ToString() == "发货30天")
                    {
                        TS = 30;
                    }
                    else if (listHK.Rows[0]["fkway"].ToString() == "发货45天")
                    {
                        TS = 45;
                    }
                    else if (listHK.Rows[0]["fkway"].ToString() == "发货60天" || listHK.Rows[0]["fkway"].ToString() == "开票后付款")
                    {
                        TS = 60;
                    }
                    else if (listHK.Rows[0]["fkway"].ToString() == "发货后90天")
                    {
                        TS = 90;
                    }
                    else if (listHK.Rows[0]["fkway"].ToString() == "发货后120天")
                    {
                        TS = 120;
                    }
                }
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  hktotal='{0}' where id='{1}'", zh, dt.Rows[i]["id"]));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                StringBuilder sbE = new StringBuilder();
                string sqlONE = string.Format(@"SELECT * FROM [dbo].[OA_SalesFXFormDetail] where Salesid='{0}'", dt.Rows[i]["id"]);
                DataTable dONE = DataFactory.Database().FindTableBySql(sqlONE);
                if (DataHelper.IsExistRows(dONE))
                {
                    if (dONE.Rows[0]["expenddate"] != null && dONE.Rows[0]["expenddate"].ToString() != "&nbsp;" && dONE.Rows[0]["expenddate"].ToString() != "")
                    {
                        sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  maturitydate='{0}' where id='{1}'", ((Convert.ToDateTime(dONE.Rows[0]["expenddate"])).AddDays(TS).ToString("yyy-MM-dd")).ToString(), dt.Rows[i]["id"]));
                        int successTWO = repositoryfactory.Repository().ExecuteBySql(sb);
                    }
                    else
                    {
                        sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  maturitydate='{0}' where id='{1}'", dt.Rows[i]["yunf"], dt.Rows[i]["id"]));
                        int successTWO = repositoryfactory.Repository().ExecuteBySql(sb);
                    }
                }
            }
            if (ShipTo == "" || ShipTo == null)
            {
                sql = string.Format(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm]  ORDER BY  FhDh DESC");
            }
            else
            {
                sql = string.Format(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm] where  ShipTo='{0}' ORDER BY  FhDh DESC", ShipTo);
            }
            DataTable de = DataFactory.Database().FindTableBySql(sql);
            int a = de.Rows.Count;
            var JsonData = new
            {
                total = jqgridparam.total,
                page = jqgridparam.page,
                records = jqgridparam.records,
                costtime = CommonHelper.TimerEnd(watch),
                rows = de,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult GridPageList(string keywords, JqGridParam jqgridparam)
        {
            Stopwatch watch = CommonHelper.TimerStart();

            string sql = "";
            if (keywords == "" || keywords == null)
            {
                sql = string.Format(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm]  order by FhDh desc");
            }
            else
            {
                sql = string.Format(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm] where  ShipTo='{0}' or CustomerShortName='{1}' or FhDh='{2}' or kpzt='{3}' order by FhDh desc", keywords, keywords, keywords, keywords);
            }
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                int a = dt.Rows.Count;
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = dt,
                };
                return Content(JsonData.ToJson());
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                if (keywords == "未开票")
                {
                    sb.AppendFormat(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm] where   kpzt is null order by FhDh desc");
                }
                else if (keywords == "已开票")
                {
                    sb.AppendFormat(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXForm] where   kpzt ='1' order by FhDh desc");
                }
                DataTable dte = DataFactory.Database().FindTableBySql(sb.ToString());
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = dte,
                };
                return Content(JsonData.ToJson());
            }

        }
        public ActionResult GetFXListValue(string id, JqGridParam jqgridparam)
        {
            OA_SalesFXForm dt = DataFactory.Database().FindEntity<OA_SalesFXForm>(id);
            return Content(dt.ToJson());
        }
        public ActionResult GetFXXDListValue(string id, JqGridParam jqgridparam)
        {
            DataFactory.Database().ExecuteBySql(new StringBuilder(@"insert into oa_salesfxxdformdetail 
select  id, Salesid, SalesOrd,Line, ItemNum, REFNO, REFPo, Descr, YfNum, ExpEndDate, Comments, PalletNO=0, Box=0, Quantity=0, NetWeight=0, GrossWeight=0, Volume='', CreateDate, CreateUserId, CreateUserName, ModifyDate, ModifyUserId, ModifyUserName from OA_SalesFXFormDetail where salesid not in (select salesid from oa_salesfxxdformdetail)"));
            OA_SalesFXForm dt = DataFactory.Database().FindEntity<OA_SalesFXForm>(id);
            string sqlSelesOrder = string.Format(@"select case when len(PackListNo) = 7 then PackListNo else (select case when  max(PackListNo) is null then '{2}' else max(PackListNo)+1 end as PackListNo
  from OA_SalesFXForm where year(createdate) = '{0}' and month(createdate) = '{1}' )  end
  from OA_SalesFXForm where id='{3}'", DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString(), DateTime.Now.ToString("yyMM") + "001", id);
            DataTable da = DataFactory.Database().FindTableBySql(sqlSelesOrder);
            dt.PackListNo = da.Rows[0][0].ToString();
            return Content(dt.ToJson());
        }

        public ActionResult SetFXForm(string salesid)
        {
            string sql = string.Format(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXFormDetail] where Salesid='{0}'", salesid);
            List<OA_SalesFXFormDetail> lsg = DataFactory.Database().FindListBySql<OA_SalesFXFormDetail>(sql);
            for (int i = 0; i < lsg.Count; i++)
            {

                //                DataTable dete = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum, Descr+'
                //8414.90.4175
                //USED FOR TURBOCHARGER', ItemNum, refno, 'EA', yfnum,
                //dj = case when (isnull((select tOP 1 c.Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC),0))='' then 0 
                //else isnull(
                //(select TOP 1 cast(c.Price as decimal(18,6)) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC)
                //,0) end,
                //ze=isnull(
                //Cast(
                //cast(
                //(case when (isnull((select tOP 1 c.Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC),0))='' then 0 else isnull(
                //(select TOP 1 cast(c.Price as decimal(18,6)) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC)
                //,0) end) 
                //as decimal(9,2)
                //)*cast(yfnum as decimal(9,2)) 
                //as decimal(18,2)
                //)
                //,0) from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a where id='" + lsg[i].id + "'");
                DataTable dete = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select 
dj = isnull((select top 1 listprice from [10.2.50.32].[YZDB_LJQXTBGZS].dbo.Base_Saler d where  a.SalesOrd = d.salesord and a.line=d.line),0),
ze=isnull(
Cast(
isnull((select top 1 listprice from [10.2.50.32].[YZDB_LJQXTBGZS].dbo.Base_Saler d where  a.SalesOrd = d.salesord and a.line=d.line),0)*cast(yfnum as decimal(9,2)) 
as decimal(18,2)
)
,0) from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a
 where a.id='" + lsg[i].id + "'");


                lsg[i].dj = dete.Rows[0]["dj"].ToString();
            }
            string strJson = "";
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SetFXXDForm(string salesid)
        {
            string sql = string.Format(@"SELECT *
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXXDFormDetail] where Salesid='{0}'", salesid);
            List<OA_SalesFXXDFormDetail> lsg = DataFactory.Database().FindListBySql<OA_SalesFXXDFormDetail>(sql);

            string strJson = "";
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult UPdataForm(OA_SalesFXForm entity, List<OA_SalesFXFormDetail> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_SalesFXForm Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = DataFactory.Database().FindEntity<OA_SalesFXForm>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_SalesFXFormDetail", "Salesid", KeyValue, isOpenTrans);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "PMC@herm-archer.com", "lan.ji@herm-archer.com", "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【发货通知】请速填写箱单数据", "销售发起了一个发货单：" + entity.FhDh + "；请至协同办公中填写该发货单的箱单数据，谢谢！");
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "PMC@herm-archer.com", "lan.ji@herm-archer.com", "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【发货通知】请速填写箱单数据", "销售发起了一个发货单：" + entity.FhDh + "；请至协同办公中填写该发货单的箱单数据，谢谢！");
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (OA_SalesFXFormDetail sg in sub)
                    {
                        StringBuilder dtr = new StringBuilder();
                        dtr.AppendFormat(@"select id  from  OA_SalesOrdMaster  WHERE  SalesOrd='{0}' and ItemNum='{1}' and descr='{2}'and YfNum = '{3}'", sg.SalesOrd, sg.ItemNum, sg.Descr.Replace("&nbsp;", ""), sg.YfNum);
                        DataTable list = DataFactory.Database().FindTableBySql(dtr.ToString());
                        sg.Create();
                        sg.wfhid = list.Rows[0]["id"].ToString();
                        sg.Salesid = KeyValue;
                    }
                    database.Insert<OA_SalesFXFormDetail>(sub, isOpenTrans);
                }
                database.Commit();
                // this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult UPdataXDForm(OA_SalesFXForm entity, List<OA_SalesFXXDFormDetail> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_SalesFXForm Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = DataFactory.Database().FindEntity<OA_SalesFXForm>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);

                    IsOk = database.Update(entity, isOpenTrans);

                    database.Delete("OA_SalesFXXDFormDetail", "Salesid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }

                //if (sub != null)
                //{
                //    database.Update<OA_SalesFXXDFormDetail>(sub, isOpenTrans);
                //}
                if (sub != null)
                {
                    foreach (OA_SalesFXXDFormDetail sg in sub)
                    {
                        sg.Create();
                        sg.Salesid = KeyValue;
                    }
                    database.Insert(sub, isOpenTrans);
                }
                database.Commit();

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SalesSubmit(string KeyValue)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  CwSh='1',CkSh='1' where id='{0}'", KeyValue));
            OA_SalesFXForm DH = DataFactory.Database().FindEntityByWhere<OA_SalesFXForm>(" and id='" + KeyValue + "'");
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "lingxian.shen@herm-archer.com", "Kelly.Ye@herm-archer.com" }, null, null, null, "【发货申请通知】", DH.FhDh + "发货单已提交，请审核！");
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                strJson = success.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SalesPass(string KeyValue)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  CwSh='2' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                strJson = success.ToJson();
                IList<string> attaments = new List<string>();
                string fileUrl = DownFileFin(KeyValue, "1");
                attaments.Add(fileUrl);
                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "allan.zhu@herm-archer.com", "mike.wang@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com", "Judy.Sheng@Herm-Archer.com" },
                   null, new List<string>() { "kyle.sun@herm-archer.com" }, attaments, "【发货通知】发货放行单财务审核通过！", "财务已审核该发货单，请诸位查看附件，谢谢！");
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { ConfigHelper.AppSettings("DeveloperEmail") },
                        null, null, attaments, "【发货通知】发货放行单财务审核通过！", "财务已审核该发货单，请诸位查看附件，谢谢！");
                }


            }
            return Content(strJson);
        }
        public ActionResult SalesOver(string KeyValue)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  CwSh='3' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                strJson = success.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult CKPass(string KeyValue)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  CKSh='2' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);

            #region 往OA_HatAutomation新增数据
            OA_SalesFXForm fhEntity = DataFactory.Database().FindEntity<OA_SalesFXForm>(KeyValue); //发货管理主数据

            OA_SalesFXFormDetail XsEntity = DataFactory.Database().FindEntityByWhere<OA_SalesFXFormDetail>(" and Salesid='" + KeyValue + "'");
            DataTable dt1 = DataFactory.Database().FindTableBySql(@"select a.SalesOrd,a.REFPo, ItemNum, refno,Descr, yfnum,
 a.ExpEndDate,a.comments from OA_SalesFXFormDetail a 
 left join OA_SalesFXForm b on a.salesid=b.id where b.FhDh = '" + fhEntity.FhDh + "'"); //发货放行单数据
            if (DataHelper.IsExistRows(dt1))
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    DataTable dt4 = DataFactory.Database().FindTableBySql(@"select PalletNO,Box,REFPo,REFNO,Descr+'
8414.90.4175
USED FOR TURBOCHARGER',ItemNum,Quantity,NetWeight,GrossWeight,Volume from [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXXDFormDetail] 
where Salesid='" + fhEntity.id + "' and ItemNum='" + dt1.Rows[i]["itemnum"] + "'  and REFNO='" + dt1.Rows[i]["refno"] + "' order by PalletNO"); //箱单数据
                    OA_HatAutomation entity = new OA_HatAutomation();
                    entity.id = Guid.NewGuid().ToString();
                    entity.PL = "H" + fhEntity.PackListNo;
                    entity.Delivery = fhEntity.FhDh;
                    entity.Client = fhEntity.CustomerShortName;
                    entity.SO = dt1.Rows[i]["SalesOrd"].ToString();
                    entity.PO = dt1.Rows[i]["REFPo"].ToString();
                    entity.HATPC = dt1.Rows[i]["itemnum"].ToString();
                    entity.Item = dt1.Rows[i]["descr"].ToString();
                    entity.Qty = Convert.ToInt32(dt1.Rows[i]["yfnum"]);
                    entity.DeliveryDate = Convert.ToDateTime(dt1.Rows[i]["expenddate"]);
                    entity.CustomerPN = dt1.Rows[i]["refno"].ToString();
                    entity.Tracking = !string.IsNullOrEmpty(fhEntity.TrackNum) ? fhEntity.TrackNum : "N/A";
                    if (DataHelper.IsExistRows(dt4))
                    {
                        entity.WeightKg = dt4.Rows[0]["grossweight"].ToString();
                        entity.Volume = dt4.Rows[0]["volume"].ToString();
                    }
                    entity.Shipper = fhEntity.HyCompanyName;
                    entity.YwFile = fhEntity.GkWj;
                    int IsOk = DataFactory.Database().Insert<OA_HatAutomation>(entity);
                }
                #endregion
                strJson = success.ToJson();
            }
            string tsql = string.Format(@"SELECT ItemNum,SalesOrd
  FROM [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXFormDetail] where Salesid='{0}'", KeyValue);
            DataTable sfgs = DataFactory.Database().FindTableBySql(tsql);
            //if (sfgs.Rows.Count > 0)
            //{
            //    string isql = string.Format(@" update  Base_FolwGL set 实际交期='{0}' where 销售订单='{1}' and 汉捷PC='{2}'", DateTime.Now.ToString("yyyy-MM-dd"), sfgs.Rows[0]["SalesOrd"].ToString(), sfgs.Rows[0]["ItemNum"].ToString());
            //    DataFactory.Database().FindTableBySql(isql);
            //}
            return Content(strJson);
        }
        public ActionResult CKOver(string KeyValue)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[OA_SalesFXForm] SET  CKSh='3',cwsh='3' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                strJson = success.ToJson();
            }
            return Content(strJson);
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteSalesFXIndex(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (repositoryfactory.Repository().FindCount("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IDatabase database = DataFactory.Database();
                    DbTransaction isOpenTrans = database.BeginTrans();
                    IsOk = DataFactory.Database().Delete<OA_SalesFXForm>(array);
                    database.Delete("OA_SalesFXFormDetail", "Salesid", array, isOpenTrans);
                    database.Commit();

                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<OA_SalesFXForm>().ToString();
                    OA_SalesFXForm entity = new OA_SalesFXForm();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = repositoryfactory.Repository().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                WriteLog(IsOk, array, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        #region 申请开票
        public ActionResult Kpxx(OA_SalesFXForm entity, List<OA_SalesFXFormDetail> sub, string KeyValue, string ket)
        {
            try
            {
                string Codenum = "";
                StringBuilder sb = new StringBuilder();
                StringBuilder sbe = new StringBuilder();
                double a = 0;
                sb.AppendFormat(@"select * from OA_SalesFXForm where id = '{0}'", KeyValue);
                DataTable ListData = DataFactory.Database().FindTableBySql(sb.ToString());
                sbe.AppendFormat(@"select * from OA_SalesFXFormDetail where Salesid = '{0}'", KeyValue);
                DataTable ListDataone = DataFactory.Database().FindTableBySql(sbe.ToString());
                if (DataHelper.IsExistRows(ListData) && DataHelper.IsExistRows(ListDataone))
                {
                    if (sub != null)
                    {

                        for (int i = 0; i < sub.Count; i++)
                        {
                            a += Convert.ToDouble(sub[i].dj) * Convert.ToDouble(sub[i].YfNum);
                        }

                    }
                    StringBuilder ste = new StringBuilder();
                    if (ListDataone.Rows[0]["expenddate"].ToString() == "" || ListDataone.Rows[0]["expenddate"].ToString() == null)
                    {
                        ste.AppendFormat(@"INSERT INTO OA_Arrearstime (id,mainid,Invoicenumber,ticketDate,Arrears,Arrearsq,KName,currency,amount,Invoicenumberone,fstate,FHdate,ZKdate,bgdh,ydh,Cjfs,Hxdate)values('{0}','{1}','{2}',{3},'{4}','{5}','{6}','{7}','{8}','{9}','{10}',{11},'{12}','{13}','{14}','{15}',{16})", KeyValue, null, null, "null", a, 0, entity.CustomerShortName, entity.currency, a, entity.FhDh, 0, "null", entity.maturitydate, ket, null, null, "null");
                        StringBuilder sy = new StringBuilder();
                        sy.AppendFormat(@"update OA_SalesFXForm set kpzt = '1' where id='{0}'", KeyValue);
                        int suer = DataFactory.Database().ExecuteBySql(sy);
                    }
                    else
                    {
                        ste.AppendFormat(@"INSERT INTO OA_Arrearstime (id,mainid,Invoicenumber,ticketDate,Arrears,Arrearsq,KName,currency,amount,Invoicenumberone,fstate,FHdate,ZKdate,bgdh,ydh,Cjfs,Hxdate)values('{0}','{1}','{2}',{3},'{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}',{16})", KeyValue, null, null, "null", a, 0, entity.CustomerShortName, entity.currency, a, entity.FhDh, 0, Convert.ToDateTime(ListDataone.Rows[0]["expenddate"]), entity.maturitydate, ket, null, null, "null");
                        StringBuilder sy = new StringBuilder();
                        sy.AppendFormat(@"update OA_SalesFXForm set kpzt = '1' where id='{0}'", KeyValue);
                        int suer = DataFactory.Database().ExecuteBySql(sy);
                    }
                    int susestes = DataFactory.Database().ExecuteBySql(ste);
                    if (susestes > 0)
                    {
                        Codenum = "1";
                    }
                }
                if (sub != null)
                {
                    for (int i = 0; i < sub.Count; i++)
                    {
                        string treid = CommonHelper.GetGuid;
                        StringBuilder ste = new StringBuilder();
                        a = 0;
                        a += Convert.ToDouble(sub[i].dj) * Convert.ToDouble(sub[i].YfNum);
                        ste.AppendFormat(@"INSERT INTO OA_RebleThree (id,mainid,Customercode,Saleno,CustomerPO,HAT,Piececode,Shipment,Price,Totalamount,khbm)values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')", treid, KeyValue, sub[i].SalesOrd, sub[i].ItemNum, sub[i].REFNo, sub[i].REFPo, sub[i].Descr, sub[i].dj, sub[i].YfNum, a, entity.ShipTo);
                        int susestes = DataFactory.Database().ExecuteBySql(ste);
                        if (susestes > 0)
                        {
                            Codenum = "1";
                        }
                    }

                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = "申请成功" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        #endregion

        #region 下载文件
        public void DownFile(string KeyValue, string type)
        {
            OA_SalesFXForm fhEntity = DataFactory.Database().FindEntity<OA_SalesFXForm>(KeyValue);
            OA_ProformaInvoice fpEntity = DataFactory.Database().FindEntityByWhere<OA_ProformaInvoice>(" and InvoiceNo='" + fhEntity.FhDh + "'");
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string filename = "";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            switch (type)
            {
                case "0":
                    filename = Server.UrlDecode("全部文件.doc");//返回客户端文件名称
                    filepath = Server.UrlDecode("~/Resource/Document/Common/GGZY/20161014/0c08e3cc-eb60-417b-8be9-181325fb1723.doc");//文件虚拟路径
                    break;
                case "1"://发货单
                    #region 发货单
                    di.Add(new int[] { 2, 1 }, fhEntity.FhDh);
                    di.Add(new int[] { 3, 1 }, fhEntity.CustomerShortName);
                    di.Add(new int[] { 4, 1 }, fhEntity.CustomerName);
                    di.Add(new int[] { 6, 1 }, "汉捷机械部件（常州）有限公司");
                    di.Add(new int[] { 7, 1 }, "江苏省常州市武进开发区菊香路16号");
                    di.Add(new int[] { 8, 1 }, ConfigHelper.AppSettings("XsNameYw"));
                    di.Add(new int[] { 8, 4 }, "18932390020");
                    di.Add(new int[] { 24, 1 }, "■ " + fhEntity.GkWj);
                    di.Add(new int[] { 25, 1 }, "■ " + fhEntity.YunF);
                    di.Add(new int[] { 26, 1 }, "■ " + fhEntity.FhWay);
                    di.Add(new int[] { 27, 1 }, "■ " + fhEntity.HyCompany);
                    di.Add(new int[] { 30, 1 }, fhEntity.ContactName);
                    di.Add(new int[] { 31, 1 }, fhEntity.CustomerName);
                    di.Add(new int[] { 32, 1 }, fhEntity.Address);
                    di.Add(new int[] { 33, 1 }, fhEntity.Youb);
                    di.Add(new int[] { 34, 5 }, fhEntity.PhoneNo);
                    di.Add(new int[] { 35, 1 }, ManageProvider.Provider.Current().UserName);

                    di.Add(new int[] { 35, 5 }, ConfigHelper.AppSettings("XsName"));
                    di.Add(new int[] { 35, 7 }, fhEntity.CwSh == 2 ? "沈玲贤" : "");
                    di.Add(new int[] { 37, 4 }, fhEntity.CkSh == 2 ? "王亚强" : "");

                    DataTable dt1 = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum,a.SalesOrd, ItemNum, refno,Descr, yfnum,
 a.ExpEndDate,a.comments from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a 
 left join [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXForm b on a.salesid=b.id where b.FhDh = '" + fhEntity.FhDh + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int z = 0; z < dt1.Rows.Count; z++)
                        {
                            if (dt1.Rows[z]["comments"].ToString() == "&nbsp;")
                            {
                                dt1.Rows[z]["comments"] = "";
                            }
                        }
                    }
                    double sum = 0.0;
                    di2.Add(new int[] { 12, 0 }, dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            sum += Convert.ToDouble(dt1.Rows[i]["yfnum"].ToString());
                        }
                    }
                    di.Add(new int[] { 22, 5 }, sum.ToString());
                    FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\fhfxdTemplete.xls");

                    downFileNewPath = @"~\Resource\Document\fhd\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\fhd\" + name + ".xls";
                    fi.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcel(fileNewPath, di, di2);
                    #endregion
                    filename = Server.UrlDecode("发货单" + fhEntity.FhDh + ".xls");//返回客户端文件名称
                    filepath = downFileNewPath;//文件虚拟路径
                    break;
                case "2"://形式发票
                    #region 形式发票
                    di.Add(new int[] { 4, 8 }, fhEntity.FhDh);
                    di.Add(new int[] { 5, 8 }, DateTime.Now.ToShortDateString()); //Convert.ToDateTime(fpEntity.InvoiceDate).ToShortDateString());
                    di.Add(new int[] { 6, 8 }, fpEntity.CustomerPoNo == null ? "" : fpEntity.CustomerPoNo);
                    di.Add(new int[] { 7, 8 }, fpEntity.ContractNo == null ? "" : fpEntity.ContractNo);
                    di.Add(new int[] { 6, 0 }, fhEntity.CustomerName);
                    di.Add(new int[] { 8, 0 }, "Attention: " + fpEntity.Attention + " TEL: " + fpEntity.TEL);
                    di.Add(new int[] { 9, 0 }, @"原产国\Country of Origin：" + fpEntity.CountryOrigin);
                    //                    DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum, Descr+'
                    //8414.90.4175
                    //USED FOR TURBOCHARGER', REFPo, ItemNum, refno, 'EA', yfnum,
                    //dj = case when (isnull((select tOP 1 c.Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                    //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC),0))='' then 0 
                    //else isnull(
                    //(select TOP 1 cast(c.Price as decimal(18,6)) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                    //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC)
                    //,0) end,
                    //ze=isnull(
                    //Cast(
                    //cast(
                    //(case when (isnull((select tOP 1 c.Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC),0))='' then 0 else isnull(
                    //(select TOP 1 cast(c.Price as decimal(18,6)) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
                    //where a.salesord = b.OrderNo and a.itemnum = c.HAT_Code and a.refno = c.REF_No order by c.AddTime DESC)
                    //,0) end) 
                    //as decimal(9,2)
                    //)*cast(yfnum as decimal(9,2)) 
                    //as decimal(18,2)
                    //)
                    //,0) from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a where SalesId='" + fhEntity.id + "'");

                    DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum, Descr+'
8414.90.4175
USED FOR TURBOCHARGER', REFPo, a.ItemNum, refno, 'EA', yfnum,
dj = isnull((select top 1 listprice from [10.2.50.32].[YZDB_LJQXTBGZS].dbo.Base_Saler d where  a.SalesOrd = d.salesord and a.line=d.line),0),
ze=isnull(
Cast(
isnull((select top 1 listprice from [10.2.50.32].[YZDB_LJQXTBGZS].dbo.Base_Saler d where  a.SalesOrd = d.salesord and a.line=d.line),0)*cast(yfnum as decimal(9,2)) 
as decimal(18,2)
)
,0) from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a 
where SalesId='" + fhEntity.id + "'");

                    di2.Add(new int[] { 12, 0 }, dt);
                    double dbsum = 0.0;
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dbsum += Convert.ToDouble(dt.Rows[i]["ze"].ToString());
                        }
                    }
                    di.Add(new int[] { 22, 8 }, "$" + dbsum.ToString());
                    FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\xsfpTemplete.xls");
                    downFileNewPath = @"~\Resource\Document\xsfp\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\xsfp\" + name + ".xls";
                    fi1.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcel(fileNewPath, di, di2);
                    #endregion

                    filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
                    filepath = downFileNewPath;//文件虚拟路径
                    break;
                case "3"://出口报关单
                    #region 出口报关单
                    di.Add(new int[] { 11, 0 }, fhEntity.TradingNation);
                    di.Add(new int[] { 11, 4 }, fhEntity.ShipCountry);
                    di.Add(new int[] { 36, 0 }, "Judy Sheng");
                    di.Add(new int[] { 38, 6 }, DateTime.Now.ToShortDateString());

                    DataTable dt2 = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum,'8414803090' as spbh, Descr+' '+ItemNum,  yfnum+' PCS',
dj = isnull(a.ShipCountry,'')+' '+(select tOP 1 (case when isnull(c.Price,0) = '' then '0' else replace(isnull(c.Price,0),'0.00','0') end) as Price from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id = c.FormId  
where k.salesord = b.OrderNo and k.itemnum = c.HAT_Code and k.refno = c.REF_No order by c.AddTime DESC) ,
ze=Cast(cast((select tOP 1 (case when isnull(c.Price,0) = '' then '0' else replace(isnull(c.Price,0),'0.00','0') end) as Price  from T_SaleOrderForm b left join T_SaleOrderDetail c on b.id=c.FormId  
where k.salesord=b.OrderNo and k.itemnum=c.HAT_Code and k.refno=c.REF_No order by c.AddTime DESC) as decimal(9,2))*cast(yfnum as decimal(9,2)) as decimal(18,2)),
'美元','照章'
 from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail k 
 left join [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXForm a on k.salesid=a.id where a.FhDh = '" + fhEntity.FhDh + "'");
                    DataTable dt6 = DataFactory.Database().FindTableBySql(@"select PalletNO,Box,REFPo,REFNO,Descr+'
8414.90.4175
USED FOR TURBOCHARGER',ItemNum,Quantity,NetWeight,GrossWeight,Volume from [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXXDFormDetail] where Salesid='" + fhEntity.id + "'");
                    int sumBox = 0;
                    double sumMz = 0.0, sumGz = 0.0;
                    if (dt6.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt6.Rows.Count; k++)
                        {
                            sumBox += Convert.ToInt32(dt6.Rows[k]["Box"].ToString());
                            sumMz += Convert.ToDouble(dt6.Rows[k]["NetWeight"].ToString());
                            sumGz += Convert.ToDouble(dt6.Rows[k]["GrossWeight"].ToString());
                        }
                    }
                    di.Add(new int[] { 15, 4 }, sumBox.ToString());
                    di.Add(new int[] { 15, 7 }, "Carton");
                    di.Add(new int[] { 15, 11 }, sumMz.ToString());
                    di.Add(new int[] { 15, 15 }, sumGz.ToString());
                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        di.Add(new int[] { 23 + i, 0 }, Convert.ToString(dt2.Rows[i][0]));
                        di.Add(new int[] { 23 + i, 1 }, Convert.ToString(dt2.Rows[i][1]));
                        di.Add(new int[] { 23 + i, 3 }, Convert.ToString(dt2.Rows[i][2]));
                        di.Add(new int[] { 23 + i, 6 }, Convert.ToString(dt2.Rows[i][3]));
                        di.Add(new int[] { 23 + i, 10 }, Convert.ToString(dt2.Rows[i][4]));
                        di.Add(new int[] { 23 + i, 14 }, Convert.ToString(dt2.Rows[i][5]));
                        di.Add(new int[] { 23 + i, 17 }, Convert.ToString(dt2.Rows[i][6]));
                        di.Add(new int[] { 23 + i, 18 }, Convert.ToString(dt2.Rows[i][7]));
                    }
                    FileInfo fi2 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\ckbgdTemplete.xls");

                    downFileNewPath = @"~\Resource\Document\ckbgd\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\ckbgd\" + name + ".xls";
                    fi2.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcel(fileNewPath, di, null);
                    #endregion
                    filename = Server.UrlDecode("出口报关单" + fhEntity.FhDh + ".xls");//返回客户端文件名称
                    filepath = downFileNewPath;//文件虚拟路径
                    break;
                case "4"://箱单
                    #region 箱单
                    di.Add(new int[] { 5, 1 }, fhEntity.CustomerName);
                    di.Add(new int[] { 6, 1 }, fhEntity.Address);
                    di.Add(new int[] { 7, 1 }, fhEntity.ContactName);
                    di.Add(new int[] { 5, 6 }, "H" + fhEntity.PackListNo);
                    di.Add(new int[] { 6, 6 }, DateTime.Now.ToShortDateString());

                    DataTable dt4 = DataFactory.Database().FindTableBySql(@"select PalletNO,Box,REFPo,REFNO,Descr+'
8414.90.4175
USED FOR TURBOCHARGER',ItemNum,Quantity,NetWeight,GrossWeight,Volume from [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXXDFormDetail] where Salesid='" + fhEntity.id + "' order by PalletNO");
                    DataTable dt5 = DataFactory.Database().FindTableBySql(@"select SalesOrd from [YZDB_LJQXTBGZS].[dbo].[OA_SalesFXXDFormDetail] where Salesid='" + fhEntity.id + "'");
                    di2.Add(new int[] { 10, 0 }, dt4);
                    int j = 0;
                    int sum2 = 0;
                    double sum3 = 0, sum4 = 0, sum5 = 0, sum6 = 0;
                    string strSum = string.Empty, strSumOrd = string.Empty;
                    if (dt4.Rows.Count > 0)
                    {

                        for (j = 0; j < dt4.Rows.Count; j++)
                        {
                            //sum1 += Convert.ToInt32(dt4.Rows[j]["PalletNO"].ToString());
                            sum2 += Convert.ToInt32(dt4.Rows[j]["Box"].ToString());
                            sum3 += Convert.ToDouble(dt4.Rows[j]["Quantity"].ToString());
                            sum4 += Convert.ToDouble(dt4.Rows[j]["NetWeight"].ToString());
                            sum5 += Convert.ToDouble(dt4.Rows[j]["GrossWeight"].ToString());
                            strSumOrd += dt5.Rows[j]["SalesOrd"].ToString() + ",";
                            var a = dt4.Rows[j]["Volume"].ToString().Split('*');
                            if (dt4.Rows[j]["Volume"].ToString().Contains("*"))
                            {
                                double v = 1.0;
                                for (int k = 0; k < a.Length; k++)
                                {
                                    v *= Convert.ToDouble(a[k].ToString() == "" ? "0" : a[k].ToString());
                                }
                                sum6 += v;
                            }
                            else if (a[0] != "" && a[0] != "N/A")
                            {
                                sum6 += Convert.ToDouble(dt4.Rows[j]["Volume"].ToString() == "" ? "0" : dt4.Rows[j]["Volume"].ToString());
                            }
                        }
                        if (sum2 <= 1)
                        {
                            strSum += sum2 + "Carton";
                        }
                        else
                        {
                            strSum += sum2 + "Cartons";
                        }
                        if (Convert.ToInt32(dt4.Rows[j - 1]["PalletNO"].ToString()) <= 1)
                        {
                            strSum += "(" + dt4.Rows[j - 1]["PalletNO"].ToString() + "Pallet)";
                        }
                        else
                        {
                            strSum += "(" + dt4.Rows[j - 1]["PalletNO"].ToString() + "Pallets)";
                        }
                    }
                    di.Add(new int[] { 7, 6 }, strSumOrd);
                    di.Add(new int[] { 20, 0 }, strSum);
                    di.Add(new int[] { 20, 6 }, sum3.ToString());
                    di.Add(new int[] { 20, 7 }, sum4.ToString());
                    di.Add(new int[] { 20, 8 }, sum5.ToString());
                    di.Add(new int[] { 20, 9 }, sum6.ToString());
                    FileInfo fi4 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\xdTemplete.xls");

                    downFileNewPath = @"~\Resource\Document\fhd\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\fhd\" + name + ".xls";
                    fi4.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcel(fileNewPath, di, di2);
                    #endregion
                    filename = Server.UrlDecode("箱单" + fhEntity.FhDh + ".xls");//返回客户端文件名称
                    filepath = downFileNewPath;//文件虚拟路径
                    break;
                default:
                    break;
            }
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public ActionResult SalerDelete(string KeyValue)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"Delete from OA_SalesOrdMaster where id='{0}'", KeyValue);
                int sunct = DataFactory.Database().FindCountBySql(sb.ToString());
                return Content(new JsonMessage { Success = true, Code = "1", Message = "退回成功" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }

        public ActionResult CloseSlaes(string KeyValue)
        {
            try
            {
                string[] array = KeyValue.Split(',');
                for (int i = 0; i < array.Length; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"Update OA_SalesOrdMaster set isClose='1' where id='{0}'", array[i]);
                    int sunct = DataFactory.Database().FindCountBySql(sb.ToString());
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "关闭成功" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "关闭失败" }.ToString());
            }
        }

        public string DownFileFin(string KeyValue, string type)
        {
            OA_SalesFXForm fhEntity = DataFactory.Database().FindEntity<OA_SalesFXForm>(KeyValue);
            OA_ProformaInvoice fpEntity = DataFactory.Database().FindEntityByWhere<OA_ProformaInvoice>(" and InvoiceNo='" + fhEntity.FhDh + "'");
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string filename = "";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            switch (type)
            {
                case "0":
                    filename = Server.UrlDecode("全部文件.doc");//返回客户端文件名称
                    filepath = Server.UrlDecode("~/Resource/Document/Common/GGZY/20161014/0c08e3cc-eb60-417b-8be9-181325fb1723.doc");//文件虚拟路径
                    break;
                case "1"://发货单
                    #region 发货单
                    di.Add(new int[] { 2, 1 }, fhEntity.FhDh);
                    di.Add(new int[] { 3, 1 }, fhEntity.CustomerShortName);
                    di.Add(new int[] { 4, 1 }, fhEntity.CustomerName);
                    di.Add(new int[] { 6, 1 }, "汉捷机械部件（常州）有限公司");
                    di.Add(new int[] { 7, 1 }, "江苏省常州市武进开发区菊香路16号");
                    di.Add(new int[] { 8, 1 }, ConfigHelper.AppSettings("XsNameYw"));
                    di.Add(new int[] { 8, 4 }, "18932390020");
                    di.Add(new int[] { 24, 1 }, "■ " + fhEntity.GkWj);
                    di.Add(new int[] { 25, 1 }, "■ " + fhEntity.YunF);
                    di.Add(new int[] { 26, 1 }, "■ " + fhEntity.FhWay);
                    di.Add(new int[] { 27, 1 }, "■ " + fhEntity.HyCompany);
                    di.Add(new int[] { 30, 1 }, fhEntity.ContactName);
                    di.Add(new int[] { 31, 1 }, fhEntity.CustomerName);
                    di.Add(new int[] { 32, 1 }, fhEntity.Address);
                    di.Add(new int[] { 33, 1 }, fhEntity.Youb);
                    di.Add(new int[] { 33, 5 }, fhEntity.PhoneNo);
                    di.Add(new int[] { 35, 1 }, ConfigHelper.AppSettings("XsName"));

                    di.Add(new int[] { 35, 5 }, ConfigHelper.AppSettings("XsName"));
                    di.Add(new int[] { 35, 7 }, fhEntity.CwSh == 2 ? "沈玲贤" : "");
                    di.Add(new int[] { 37, 4 }, fhEntity.CkSh == 2 ? "吴化平" : "");

                    DataTable dt1 = DataFactory.Database("MYOA_SqlServer").FindTableBySql(@"select  row_number()over(ORDER BY refno ASC) as RowNum,a.SalesOrd, ItemNum, refno,Descr, yfnum,
 a.ExpEndDate,a.comments from [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXFormDetail a 
 left join [10.2.50.32].YZDB_LJQXTBGZS.dbo.OA_SalesFXForm b on a.salesid=b.id where b.FhDh = '" + fhEntity.FhDh + "'");
                    double sum = 0.0;
                    di2.Add(new int[] { 12, 0 }, dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            sum += Convert.ToDouble(dt1.Rows[i]["yfnum"].ToString());
                        }
                    }
                    di.Add(new int[] { 22, 5 }, sum.ToString());
                    FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\fhfxdTemplete.xls");

                    downFileNewPath = @"~\Resource\Document\fhd\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\fhd\" + name + ".xls";
                    fi.CopyTo(fileNewPath, true);
                    DeriveExcel.DataToExcel(fileNewPath, di, di2);
                    #endregion
                    filename = Server.UrlDecode("发货单" + fhEntity.FhDh + ".xls");//返回客户端文件名称
                    filepath = downFileNewPath;//文件虚拟路径
                    break;

                default:
                    break;
            }
            return fileNewPath;
        }
        #endregion

        public ActionResult SalesFXXDForm()
        {
            return View();
        }
        public ActionResult SalesKPsqxg()
        {
            return View();
        }

        /// <summary>
        /// 控制单号管理
        /// </summary>
        /// <returns></returns>
        public ActionResult AffairControlNumer()
        {
            return View();
        }

        /// <summary>
        /// 获取控制单号列表
        /// </summary>
        /// <returns></returns>
        public ActionResult GetAffairControlNumer(string keywords)
        {
            string sql = @"select * from 流程_控制单号";
            if (!string.IsNullOrWhiteSpace(keywords))
            {
                sql += " where 控制单号 like '%" + keywords + "%'";
            }
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();

            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    row = new JObject();
                    row.Add("控制单号ID", dt.Rows[i]["控制单号ID"].ToString());
                    row.Add("控制单号", dt.Rows[i]["控制单号"].ToString());
                    row.Add("发货单号", dt.Rows[i]["发货单号"] != DBNull.Value ? dt.Rows[i]["发货单号"].ToString() : "");
                    row.Add("形式发票号", dt.Rows[i]["形式发票号"] != DBNull.Value ? dt.Rows[i]["形式发票号"].ToString() : "");
                    row.Add("箱单号", dt.Rows[i]["箱单号"] != DBNull.Value ? dt.Rows[i]["箱单号"].ToString() : "");
                    row.Add("物流号", dt.Rows[i]["物流号"] != DBNull.Value ? dt.Rows[i]["物流号"].ToString() : "");
                    row.Add("WIP流水号", dt.Rows[i]["WIP流水号"] != DBNull.Value ? dt.Rows[i]["WIP流水号"].ToString() : "");
                    row.Add("创建时间", dt.Rows[i]["创建时间"].ToString());
                    jsonObject.rows.Add(row);
                }
                return Content(jsonObject.ToString());
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult GetAffairControlNumer_Children(string KeyValue)
        {
            string mmSQL = string.Format(@"select * from (
select WIP流水号 as 业务单号, 'WIP物料进出登记' as 业务类型, 登记时间 as 开始日期 from PMC_WIP进出登记记录
where 控制单号 = '{0}'
union all
select FhDh as 业务单号, '发货单' as 业务类型, CreateDate as 开始日期 from oa_salesfxform
where 控制单号 = '{0}'
union all
select TrackNum as 业务单号, '物流单' as 业务类型, CreateDate as 开始日期 from oa_salesfxform
where 控制单号 = '{0}'
) t
order by 开始日期 desc", KeyValue);
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (DataHelper.IsExistRows(mmDT))
            {
                dynamic jsonObject = new JObject();
                jsonObject.rows = new JArray() as dynamic;
                dynamic row = new JObject();
                foreach (DataRow mmDR in mmDT.Rows)
                {
                    row = new JObject();
                    row.Add("业务单号", mmDR["业务单号"] != DBNull.Value ? mmDR["业务单号"].ToString() : "");
                    row.Add("业务类型", mmDR["业务类型"] != DBNull.Value ? mmDR["业务类型"].ToString() : "");
                    row.Add("开始日期", mmDR["开始日期"] != DBNull.Value ? mmDR["开始日期"].ToString() : "");
                    jsonObject.rows.Add(row);
                }
                return Content(jsonObject.ToString());
            }
            return null;
        }

        /// <summary>
        /// 生成一条控制单号
        /// </summary>
        /// <returns></returns>
        public ActionResult CreateAffairControlNumber()
        {
            return SaveAffairControlNumer(new 流程_控制单号(), string.Empty);
        }

        /// <summary>
        /// 控制单号表单
        /// </summary>
        /// <returns></returns>
        public ActionResult AffairControlNumer_Form()
        {
            return View();
        }

        /// <summary>
        /// 绑定一个控制单号
        /// </summary>
        /// <returns></returns>
        public ActionResult SetAffairControlNumer(string KeyValue)
        {
            流程_控制单号 entity = DataFactory.Database().FindEntity<流程_控制单号>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }

        /// <summary>
        /// 保存控制单号
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult SaveAffairControlNumer(流程_控制单号 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    流程_控制单号 Oldentity = DataFactory.Database().FindEntity<流程_控制单号>(KeyValue);//获取没更新之前实体对象
                    entity.控制单号ID = KeyValue;
                    IsOk = DataFactory.Database().Update<流程_控制单号>(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert<流程_控制单号>(entity);

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }

        /// <summary>
        /// 删除控制单号
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult DeleteAffairControlNumer(string KeyValue)
        {
            try
            {
                //以后需要更改，真正逻辑应该是，inner join 所有应该用到这个字典表的表，如果Rows.Count()!=0 则不能删除
                string mmSQL = "select * from 流程_控制单号 where 控制单号ID = '" + KeyValue + "'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                if (DataHelper.IsExistRows(mmDT))
                {
                    for (int j = 0; j < mmDT.Columns.Count; j++)
                    {
                        if (mmDT.Columns[j].ColumnName.ToUpper() == "控制单号ID" || mmDT.Columns[j].ColumnName == "控制单号" || mmDT.Columns[j].ColumnName == "创建时间")
                        {
                            continue;
                        }
                        else
                        {
                            if (mmDT.Rows[0][j] != DBNull.Value)
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "删除警告：此条数据在其他功能中已经使用，禁止删除" }.ToString());
                            }
                            continue;
                        }
                    }

                    string sql = string.Format(@"delete from 流程_控制单号 where 控制单号ID='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(sql);
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult selectAffairControlNumber()
        {
            return View();
        }
        public ActionResult S_index()
        {
            return View();
        }
        public ActionResult DeptapplyTo(string Year, string playear)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@" 	 select * from (
select a.item6  bdh,b.ITEM1 sqrq,a.item42 lkbm,a.ITEM46 lkr,a.ITEM48 skgs,b.ITEM2 zyms,b.item3 cbzx,b.item6 ejkm,b.item7 xmh,b.item4 je,0 clje from [10.2.50.27].flowprod.dbo.ART00031462413404785_Ins a
left join [10.2.50.27].flowprod.dbo.ART00031462413404785ITEM73 b on a.InsID =b.InsID ) t where sqrq>='{0}' and sqrq<='{1}'
union
select * from (
select c.item6 bdh,d.ITEM1 sqrq,'' lkbm,c.ITEM46 lkr,c.ITEM48 skgs,'' zyms ,d.item14 cbzx,'' ejkm,d.ITEM13 xmh,0 je,d.item16 clje from [10.2.50.27].flowprod.dbo.ART00031462413404785_Ins c
left join [10.2.50.27].flowprod.dbo.ART00031462413404785ITEM102 d on c.InsID =d.InsID ) t where sqrq>='{0}'  and sqrq<='{1}'", Year.Replace("-", "/"), playear.Replace("-", "/"));


                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }
        }
        public void ExportExceTo(string Year, string playear)
        {
            string filename = "费用申请单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" 	 select * from (
select a.item6  bdh,b.ITEM1 sqrq,a.item42 lkbm,a.ITEM46 lkr,a.ITEM48 skgs,b.ITEM2 zyms,b.item3 cbzx,b.item6 ejkm,b.item7 xmh,b.item4 je,0 clje from [10.2.50.27].flowprod.dbo.ART00031462413404785_Ins a
left join [10.2.50.27].flowprod.dbo.ART00031462413404785ITEM73 b on a.InsID =b.InsID ) t where sqrq>='{0}' and sqrq<='{1}'
union
select * from (
select c.item6 bdh,d.ITEM1 sqrq,'' lkbm,c.ITEM46 lkr,c.ITEM48 skgs,'' zyms ,d.item14 cbzx,'' ejkm,d.ITEM13 xmh,0 je,d.item16 clje from [10.2.50.27].flowprod.dbo.ART00031462413404785_Ins c
left join [10.2.50.27].flowprod.dbo.ART00031462413404785ITEM102 d on c.InsID =d.InsID ) t where sqrq>='{0}'  and sqrq<='{1}'", Year.Replace("-", "/"), playear.Replace("-", "/"));

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            di2.Add(new int[] { 1, 0 }, dt);
            //di1.Add(new int[] { 0, 3 }, Convert.ToDateTime(Year).ToString("yyyy年MM月dd日"));
            //di1.Add(new int[] { 0, 6 }, Convert.ToDateTime(playear).ToString("yyyy年MM月dd日"));
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\费用申请表.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public ActionResult FlowIndex()
        {
            return View();
        }

        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult NewFlowIndex()
        {
            return View();
        }

        public ActionResult FlowTIndex()
        {
            return View();
        }

        public ActionResult PMC_Index()
        {
            return View();
        }
        public ActionResult FForm()
        {
            return View();
        }
        public ActionResult AQIndex()
        {
            return View();
        }
        public ActionResult AQForm()
        {
            return View();
        }

        public ActionResult PMCFGridPageListJson(string keywords, JqGridParam jqgridparam)
        {

            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.PMCFindSalerDataTs(keywords, ref jqgridparam);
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
        public ActionResult PMCFGridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {

            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string sql = "	 select * from PMC_WLEJBM where bid='" + keywords + "'";
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);

                return Content(ListData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult PMCFGridPageListJsonAQ(string keywords, JqGridParam jqgridparam)
        {

            try
            {
                string sql = string.Format(@"  insert into Base_安全库存 
			 select  newId() id,件号,0,CONVERT(varchar(10),GETDATE(),120),NULL,'','','',''  from (
			 select distinct  件号 from PMC_WLSHTZ where 型号 like'%棒料%'
			 ) t where 件号 not in ( select 件号 from Base_安全库存 )");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.PMCFindSalerDataTqa(keywords, ref jqgridparam);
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

        public ActionResult FGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            //两表更新
            string sql = string.Format(@"  insert into FLow_报价明细
    SELECT InsID,'' 类别 ,( select top 1 CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where qadcusid=item10) 客户, ITEM17 报价产品名称,ITEM13 客户PN,item14 汉捷pc ,(select top 1 item87 from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc)  大径, (select top 1 ITEM88 from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc) 总高,
    (select top 1 ITEM89 from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc)  中孔,
     (select top 1 (case when ITEM124='true' then '2618-T6511' when ITEM125='true' then '7075-T6511' ELSE ITEM127 end)  from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc)  材料,'2D+3D' 客户提供信息,'报价中' 备注,
     (		select top 1 KeyWord from [10.2.50.27].flowprod.dbo.Task where TskID = (select top 1 TskID from [10.2.50.27].flowprod.dbo.Task_ArtIns a where f.insid = a.InsID order by TskID desc)) 报价主题,'' 需购买工装刀具, '' 订单状况,'', item9 申请日期, (  select top 1 (case when item71='true' then '全点铣' when item72='true' then '全侧铣' when item75='true' then '点铣+插铣' when item134='true' then '侧铣+插铣' else '' end)  from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b  where b.insid=f.insid  order by TskID desc) 大叶片, (  select top 1(case when item138='true' then '全点铣' when item139='true' then '全侧铣' when item140='true' then '点铣+插铣' when item141='true' then '侧铣+插铣' else '' end)   from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b  where b.insid=f.insid  order by TskID desc) 小叶片, CONVERT(varchar(10),GETDATE(),120) ,'' 
     ,'' from [10.2.50.27].flowprod.dbo.ART00291456108776998_Ins f  where 1=1 and InsID not in(select id from FLow_报价明细)");
            DataFactory.Database().FindTableBySql(sql);
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.FindSalerDataTs(keywords, ref jqgridparam);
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
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult XNewFlowIndex()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.PassMethod)]
        public ActionResult XFGridPageListJson(string keywords, JqGridParam jqgridparam)
        {

            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.XFindSalerDataTs(keywords, ref jqgridparam);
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
        public ActionResult FGridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {
            //两表更新
            if (jqgridparam.sidx == "生产排序")
            {
                jqgridparam.sidx = "CONVERT(int,生产排序)";
            }
            //            string sql = string.Format(@"  
            // update Base_FolwGL set 生产排序='2' where 生产排序='&nbsp;'
            //insert into Base_FolwGL
            //SELECT a.id,'' 类别,(select top 1  CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where QADCusID=Buyer) 客户, OrderNo 销售订单,REF_No 客户PN,HAT_Code 件码,Quantity 数量 ,Required_Date 交期,'' 材料, '' 生产排序,'' 备注,'','','','','','','','',''   FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
            // where  b.Marks = '1' and a.id  not in(select c.id from Base_FolwGL c)  order by 客户 desc");
            //            DataFactory.Database().FindTableBySql(sql);
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.FindSalerDataTso(keywords, ref jqgridparam);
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

        public ActionResult SetFormTo(string KeyValue)
        {

            FLow_报价明细 entity = DataFactory.Database().FindEntity<FLow_报价明细>(KeyValue);
            return Content(entity.ToJson());
        }

        public ActionResult SetFormToo(string KeyValue)
        {

            Base_FolwGL entity = DataFactory.Database().FindEntity<Base_FolwGL>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult SetFormaq(string KeyValue)
        {

            Base_安全库存 entity = DataFactory.Database().FindEntity<Base_安全库存>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult PMCSetFormTo(string KeyValue)
        {

            PMC_WLSHTZ entity = DataFactory.Database().FindEntity<PMC_WLSHTZ>(KeyValue);
            return Content(entity.ToJson());
        }

        public ActionResult PMCSetFormToo(string KeyValue)
        {

            PMC_WLEJBM entity = DataFactory.Database().FindEntity<PMC_WLEJBM>(KeyValue);
            return Content(entity.ToJson());
        }

        public ActionResult PMCSubmitFormTooo(PMC_WLEJBM entity, string KeyValue, string id, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(id))
                {
                    PMC_WLEJBM Oldentity = DataFactory.Database().FindEntity<PMC_WLEJBM>(id);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    entity.bid = Oldentity.bid;
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.bid = KeyValue;
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult c(PMC_WLEJBM entity, string KeyValue, string id, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(id))
                {
                    PMC_WLEJBM Oldentity = DataFactory.Database().FindEntity<PMC_WLEJBM>(id);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    entity.bid = Oldentity.bid;
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.bid = KeyValue;
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SJEamil(string KeyValue)
        {

            IList<string> att = new List<string>();
            string pathlj = ShowExcel(KeyValue);
            att.Add(pathlj);
            string sqls = string.Format(@"  select * from PMC_WLSHTZ where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> {  "ANNA.ZHENG@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "Peter.Tang@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com",  "mike.wang@herm-archer.com", "lingxian.shen@herm-archer.com", "Liufu.Pan@herm-archer.com", "jeff.pan@herm-archer.com", "Juana.Xu@herm-archer.com", "bing.xie@herm-archer.com", "yi.yang@herm-archer.com" }, null, att, "【OA】【仓库收货送检通知】：" + dt.Rows[0]["采购订单号"].ToString() + "（" + DateTime.Now.ToShortDateString() + ")", "Hi Team,<br/>规格为：" + dt.Rows[0]["规格"].ToString() + "、件码为：" + dt.Rows[0]["件号"].ToString() + "、<br/>请查看附件。");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功!" }.ToString());
        }


        public ActionResult DHSJEamil(string KeyValue)
        {

            string sqls = string.Format(@"   select * from PMC_WLSHTZ where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com", "Judy.Sheng@herm-archer.com","Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "allan.zhu@herm-archer.com", "lingxian.shen@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "【外销订单到货通知】：当前日期：" + DateTime.Now.ToShortDateString(), "Hi Team,<br/>件号：" + dt.Rows[0]["件号"].ToString() + "、数量：" + dt.Rows[0]["来料数量"].ToString() + "、备注：" + dt.Rows[0]["备注"].ToString() + "<br/>已到货，请安排送检。。");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功!" }.ToString());
        }
        public ActionResult EmailXS()
        {
            string tsql = string.Format(@"SELECT InsID,'' 类别 ,( select top 1 CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where qadcusid=item10) 客户, ITEM17 报价产品名称,ITEM13 客户PN,item14 汉捷pc ,(select top 1 item87 from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc)  大径, (select top 1 ITEM88 from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc) 总高,
(select top 1 ITEM89 from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc)  中孔,
 (select top 1 (case when ITEM124='true' then '2618-T6511' when ITEM125='true' then '7075-T6511' ELSE ITEM127 end)  from [10.2.50.27].flowprod.dbo.ART00291456108776998_Log b where b.insid=f.insid  order by TskID desc)  材料,'2D+3D' 客户提供信息,'报价中' 备注,
 (		select top 1 KeyWord from [10.2.50.27].flowprod.dbo.Task where TskID = (select top 1 TskID from [10.2.50.27].flowprod.dbo.Task_ArtIns a where f.insid = a.InsID order by TskID desc)) 报价主题,'' 需购买工装刀具, '' 订单状况,'', item9 申请日期 
  from [10.2.50.27].flowprod.dbo.ART00291456108776998_Ins f  where 1=1 and InsID  in(select id from FLow_报价明细 where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  )");
            DataTable tdt = DataFactory.Database().FindTableBySql(tsql);
            if (tdt.Rows.Count > 0)
            {
                for (int i = 0; i < tdt.Rows.Count; i++)
                {
                    if (tdt.Rows[i]["大径"].ToString() != "")
                    {
                        string tr = string.Format(@" update FLow_报价明细 set 大径='{0}'  where  id='{1}' ", tdt.Rows[i]["大径"].ToString(), tdt.Rows[i]["InsID"].ToString());
                        DataFactory.Database().FindTableBySql(tr);
                    }
                    if (tdt.Rows[i]["总高"].ToString() != "")
                    {
                        string tr = string.Format(@" update FLow_报价明细 set 总高='{0}'  where  id='{1}' ", tdt.Rows[i]["总高"].ToString(), tdt.Rows[i]["InsID"].ToString());
                        DataFactory.Database().FindTableBySql(tr);
                    }
                    if (tdt.Rows[i]["中孔"].ToString() != "")
                    {
                        string tr = string.Format(@" update FLow_报价明细 set 中孔='{0}'  where  id='{1}' ", tdt.Rows[i]["中孔"].ToString(), tdt.Rows[i]["InsID"].ToString());
                        DataFactory.Database().FindTableBySql(tr);
                    }
                    if (tdt.Rows[i]["材料"].ToString() != "")
                    {
                        string tr = string.Format(@" update FLow_报价明细 set 材料='{0}'  where  id='{1}' ", tdt.Rows[i]["材料"].ToString(), tdt.Rows[i]["InsID"].ToString());
                        DataFactory.Database().FindTableBySql(tr);
                    }
                    // string tr = string.Format(@" update FLow_报价明细 set 大径='{0}',总高='{1}',中孔='{2}',材料='{3}'  where  id='{4}' ",tdt.Rows[i]["大径"].ToString(), tdt.Rows[i]["总高"].ToString(), tdt.Rows[i]["中孔"].ToString(), tdt.Rows[i]["材料"].ToString(), tdt.Rows[i]["InsID"].ToString());
                    //DataFactory.Database().FindTableBySql(tr);
                }
            }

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
            sb.Append("<br/><span style='color:red;background-color:yellow; font-size:20px';> 以下是国内报价要求、请慎重对待！红字为新加项或更改项。</span>");
            sb.Append("<br/><br/>");
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>序号</th>");
            sb.Append("<th style='" + thStyle + "'>报价序号</th>");
            sb.Append("<th style='" + thStyle + "'>类别</th>");
            sb.Append("<th style='" + thStyle + "'>客户</th>");
            sb.Append("<th style='" + thStyle + "'>报价产品名称</th>");
            sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
            sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
            sb.Append("<th style='" + thStyle + "'>大径</th>");
            sb.Append("<th style='" + thStyle + "'>总高</th>");
            sb.Append("<th style='" + thStyle + "'>中孔</th>");
            sb.Append("<th style='" + thStyle + "'>来源</th>");
            sb.Append("<th style='" + thStyle + "'>材料</th>");
            sb.Append("<th style='" + thStyle + "'>客户提供信息</th>");
            sb.Append("<th style='" + thStyle + "'>报价主题</th>");
            sb.Append("<th style='" + thStyle + "'>铣削（大）</th>");
            sb.Append("<th style='" + thStyle + "'>铣削（小）</th>");
            sb.Append("<th style='" + thStyle + "'>附件</th>");
            sb.Append("<tr>");
            string sql = string.Format(@"select * from FLow_报价明细 where 1=1 and (是否关闭<>'是'  or 是否关闭 is null)  order by 申请日期 desc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                int num = 1;
                string sumd = "";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["createdate"].ToString() == DateTime.Now.ToString("yyyy-MM-dd") || dt.Rows[i]["mofidydate"].ToString() == DateTime.Now.ToString("yyyy-MM-dd"))
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                    }
                    else
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:black;
                        background-color: #ffffff;";
                    }
                    string times = "";
                    int sum = i + 1;


                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    if (dt.Rows[i]["申请日期"].ToString() != "")
                    {
                        if (i != 0)
                        {
                            times = Convert.ToDateTime(dt.Rows[i - 1]["申请日期"]).ToString("yyMMdd");
                            if (times == Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd"))
                            {
                                num++;
                            }
                            else
                            {
                                num = 1;
                            }
                        }
                        else
                        {
                            times = Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd");
                        }


                        if (num.ToString().Length == 1)
                        {
                            sumd = "0" + num.ToString();
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd") + sumd + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["类别"].ToString() != "&nbsp;" || dt.Rows[i]["类别"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价产品名称"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大径"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总高"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["中孔"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["来源"].ToString() + "</td>");
                    if (dt.Rows[i]["材料"].ToString() != "&nbsp;" || dt.Rows[i]["材料"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户提供信息"].ToString() + "</td>");

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价主题"].ToString() + "</td>");

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大叶片"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["小叶片"].ToString() + "</td>");
                    string sqls = string.Format(@"  select * from Base_CommonAccessory where CommonId='{0}-XSDD'", dt.Rows[i]["id"].ToString());
                    DataTable std = DataFactory.Database().FindTableBySql(sqls);
                    if (std.Rows.Count > 0)
                    {
                        sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/Saler/GDPMCDC?id=" + dt.Rows[i]["id"].ToString() + "'>下载</a></td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>暂无附件</td>");
                    }
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<tr>");
                sb.Append("</table>");
            }



            StringBuilder srb = new StringBuilder();
            tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:black;
                        background-color: #ffffff;";

            srb.Append("<br/><br/>");
            srb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            srb.Append("<tr>");
            srb.Append("<th style='" + thStyle + "'>序号</th>");
            srb.Append("<th style='" + thStyle + "'>报价序号</th>");
            srb.Append("<th style='" + thStyle + "'>类别</th>");
            srb.Append("<th style='" + thStyle + "'>客户</th>");
            srb.Append("<th style='" + thStyle + "'>报价产品名称</th>");
            srb.Append("<th style='" + thStyle + "'>客户P/N</th>");
            srb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
            srb.Append("<th style='" + thStyle + "'>大径</th>");
            srb.Append("<th style='" + thStyle + "'>总高</th>");
            srb.Append("<th style='" + thStyle + "'>中孔</th>");
            srb.Append("<th style='" + thStyle + "'>来源</th>");
            srb.Append("<th style='" + thStyle + "'>材料</th>");
            srb.Append("<th style='" + thStyle + "'>客户提供信息</th>");
            srb.Append("<th style='" + thStyle + "'>报价主题</th>");
            srb.Append("<th style='" + thStyle + "'>铣削（大）</th>");
            srb.Append("<th style='" + thStyle + "'>铣削（小）</th>");
            srb.Append("<th style='" + thStyle + "'>附件</th>");
            srb.Append("<tr>");
            string trs = string.Format(@"select * from FLow_报价明细 where 1=1 and 是否关闭='是'  and REPLACE( 申请日期,'-','/')>'{0}'  order by 申请日期 desc", DateTime.Now.AddDays(-30).ToString("yyyy/MM/dd"));
            DataTable dtt = DataFactory.Database().FindTableBySql(trs);
            if (dtt.Rows.Count > 0)
            {

                int num = 1;
                string sumd = "";
                for (int i = 0; i < dtt.Rows.Count; i++)
                {

                    string times = "";
                    int sum = i + 1;


                    srb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    if (dtt.Rows[i]["申请日期"].ToString() != "")
                    {
                        if (i != 0)
                        {
                            times = Convert.ToDateTime(dtt.Rows[i - 1]["申请日期"]).ToString("yyMMdd");
                            if (times == Convert.ToDateTime(dtt.Rows[i]["申请日期"]).ToString("yyMMdd"))
                            {
                                num++;
                            }
                            else
                            {
                                num = 1;
                            }
                        }
                        else
                        {
                            times = Convert.ToDateTime(dtt.Rows[i]["申请日期"]).ToString("yyMMdd");
                        }


                        if (num.ToString().Length == 1)
                        {
                            sumd = "0" + num.ToString();
                        }
                        srb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtt.Rows[i]["申请日期"]).ToString("yyMMdd") + sumd + "</td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dtt.Rows[i]["类别"].ToString() != "&nbsp;" || dtt.Rows[i]["类别"].ToString() != "")
                    {
                        srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["客户"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["报价产品名称"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["客户PN"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["大径"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["总高"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["中孔"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["来源"].ToString() + "</td>");
                    if (dtt.Rows[i]["材料"].ToString() != "&nbsp;" || dtt.Rows[i]["材料"].ToString() != "")
                    {
                        srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["材料"].ToString() + "</td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["客户提供信息"].ToString() + "</td>");

                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["报价主题"].ToString() + "</td>");

                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["大叶片"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["小叶片"].ToString() + "</td>");
                    string tqls = string.Format(@"  select * from Base_CommonAccessory where CommonId='{0}-XSDD'", dtt.Rows[i]["id"].ToString());
                    DataTable std = DataFactory.Database().FindTableBySql(tqls);
                    if (std.Rows.Count > 0)
                    {
                        srb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/Saler/GDPMCDC?id=" + dtt.Rows[i]["id"].ToString() + "'>下载</a></td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>暂无附件</td>");
                    }
                    srb.Append("</tr>");
                }

                srb.Append("</table>");
            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<tr>");
                sb.Append("</table>");
            }
            if (dt.Rows.Count > 0)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "allan.zhu@herm-archer.com", "liufu.pan@herm-archer.com", "pmc@herm-archer.com", "lan.ji@herm-archer.com", "lingxian.shen@herm-archer.com", "mike.wang@herm-archer.com", "bing.xie@herm-archer.com", "yi.yang@herm-archer.com", "Kelly.Ye@herm-archer.com", "bing.xie@herm-archer.com", "Jeff.Pan@herm-archer.com", "Judy.Sheng@herm-archer.com", "yi.yang@herm-archer.com"}, new List<string> { "peter.tang@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "国内报价要求（" + DateTime.Now.ToString("yyyyMMdd") + "）", sb.ToString() + "<br/>国内报价要求:<a href='http://localhost:8083/OA/Saler/SHowt'>点击进入</a><br/>历史查询页面:<a href='http://localhost:8083/OA/Saler/XNewFlowIndex'>点击进入</a><br/><br/><br/>已关闭一个月内的国内报价要求" + srb.ToString());

            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功!" }.ToString());
        }
        public ActionResult FTFForm()
        {
            return View();
        }
        //public ActionResult EmailXS(string id)
        //{
        //    string[] str = id.Split(',');
        //    string txt = "";
        //    for (int i = 0; i < str.Length; i++)
        //    {
        //        if (str.Length - 1 == i)
        //        {
        //            txt += "'" + str[i] + "'";
        //        }
        //        else
        //        {
        //            txt += "'" + str[i] + "',";
        //        }

        //    }
        //    string gridtableStyle = @"font-family: verdana,arial,sans-serif;
        //                  font-size:15px;
        //                  color:#333333;
        //                  border-width: 1px;
        //                  border-color: #666666;
        //                  border-collapse: collapse;";
        //    string thStyle = @"border-width: 1px;
        //                padding: 8px;
        //                border-style: solid;
        //                border-color: #666666;
        //                background-color: #97CBFF;";

        //    string tdStyle = @"border-width: 1px;
        //                padding: 8px;
        //                border-style: solid;
        //                border-color: #666666;
        //                background-color: #ffffff;";

        //    StringBuilder sb = new StringBuilder();
        //    List<string> attement = new List<string>();
        //    string sql = string.Format(@"select * from FLow_报价明细 where 1=1 and (是否关闭<>'是'  or 是否关闭 is null) and id in({0})  order by 申请日期 desc", txt);
        //    DataTable dt = DataFactory.Database().FindTableBySql(sql);
        //    if (dt.Rows.Count > 0)
        //    {
        //        sb.Append("<br/><br/>");
        //        sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
        //        sb.Append("<tr>");
        //        sb.Append("<th style='" + thStyle + "'>序号</th>");
        //        sb.Append("<th style='" + thStyle + "'>报价序号</th>");
        //        sb.Append("<th style='" + thStyle + "'>类别</th>");
        //        sb.Append("<th style='" + thStyle + "'>客户</th>");
        //        sb.Append("<th style='" + thStyle + "'>报价产品名称</th>");
        //        sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
        //        sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
        //        sb.Append("<th style='" + thStyle + "'>大径</th>");
        //        sb.Append("<th style='" + thStyle + "'>总高</th>");
        //        sb.Append("<th style='" + thStyle + "'>中孔</th>");
        //        sb.Append("<th style='" + thStyle + "'>材料</th>");
        //        sb.Append("<th style='" + thStyle + "'>客户提供信息</th>");
        //        sb.Append("<th style='" + thStyle + "'>备注</th>");
        //        sb.Append("<th style='" + thStyle + "'>报价主题</th>");
        //        sb.Append("<th style='" + thStyle + "'>铣削（大）</th>");
        //        sb.Append("<th style='" + thStyle + "'>铣削（小）</th>");
        //        sb.Append("<th style='" + thStyle + "'>附件</th>");
        //        int num = 1;
        //        string sumd = "";

        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {




        //            string times = "";
        //            int sum = i + 1;

        //            sb.Append("<tr>");
        //            sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
        //            if (dt.Rows[i]["申请日期"].ToString() != "")
        //            {
        //                if (i != 0)
        //                {
        //                    times = Convert.ToDateTime(dt.Rows[i - 1]["申请日期"]).ToString("yyMMdd");
        //                    if (times == Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd"))
        //                    {
        //                        num++;
        //                    }
        //                    else
        //                    {
        //                        num = 1;
        //                    }
        //                }
        //                else
        //                {
        //                    times = Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd");
        //                }


        //                if (num.ToString().Length == 1)
        //                {
        //                    sumd = "0" + num.ToString();
        //                }
        //                sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd") + sumd + "</td>");
        //            }
        //            else
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
        //            }

        //            if (dt.Rows[i]["类别"].ToString() != "&nbsp;" || dt.Rows[i]["类别"].ToString() != "")
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
        //            }
        //            else
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
        //            }

        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价产品名称"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大径"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总高"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["中孔"].ToString() + "</td>");

        //            if (dt.Rows[i]["材料"].ToString() != "&nbsp;" || dt.Rows[i]["材料"].ToString() != "")
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
        //            }
        //            else
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
        //            }
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户提供信息"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["备注"].ToString() + "</td>");
        //            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价主题"].ToString() + "</td>");


        //            if (dt.Rows[i]["大叶片"].ToString() != "&nbsp;" || dt.Rows[i]["大叶片"].ToString() != "")
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大叶片"].ToString() + "</td>");
        //            }
        //            else
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
        //            }
        //            if (dt.Rows[i]["小叶片"].ToString() != "&nbsp;" || dt.Rows[i]["小叶片"].ToString() != "")
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["小叶片"].ToString() + "</td>");
        //            }
        //            else
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
        //            }
        //            string sqls = string.Format(@"  select * from Base_CommonAccessory where CommonId='{0}-XSDD'", dt.Rows[i]["id"].ToString());
        //            DataTable std = DataFactory.Database().FindTableBySql(sqls);
        //            if (std.Rows.Count > 0)
        //            {
        //                sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/Saler/GDPMCDC?id=" + dt.Rows[i]["id"].ToString() + "'>下载</a></td>");
        //            }
        //            else
        //            {
        //                sb.Append("<td style='" + tdStyle + "'>暂无附件</td>");
        //            }
        //            sb.Append("</tr>");
        //        }

        //        sb.Append("</table>");
        //    }


        //    if (dt.Rows.Count > 0)
        //    {

      


        //    }
        //    return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功!" }.ToString());
        //}
        public string ShowExcel(string id)
        {

            string filename = "2018年物料收货清单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sqls = string.Format(@"  select * from PMC_WLSHTZ where id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            if (dt.Rows.Count > 0)
            {
                di1.Add(new int[] { 4, 2 }, dt.Rows[0]["供应商"].ToString());
                di1.Add(new int[] { 4, 10 }, DateTime.Now.ToShortDateString());
                di1.Add(new int[] { 5, 3 }, dt.Rows[0]["采购订单号"].ToString());
                di1.Add(new int[] { 8, 1 }, dt.Rows[0]["规格"].ToString());
                di1.Add(new int[] { 8, 3 }, dt.Rows[0]["件号"].ToString());
                di1.Add(new int[] { 8, 5 }, "EA/KG");
                di1.Add(new int[] { 8, 6 }, dt.Rows[0]["来料数量"].ToString());
                di1.Add(new int[] { 8, 7 }, "1");
                di1.Add(new int[] { 8, 8 }, dt.Rows[0]["汉捷批号"].ToString());
                di1.Add(new int[] { 19, 2 }, ManageProvider.Provider.Current().UserName);
            }



            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\2018年物料收货清单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "送检单", di1, di2);

            filepath = downFileNewPath;//文件虚拟路径
            return fileNewPath;
        }
        public ActionResult PMCSubmitFormToo(PMC_WLSHTZ entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_WLSHTZ Oldentity = DataFactory.Database().FindEntity<PMC_WLSHTZ>(KeyValue);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    if (entity.NGY == "==请选择==")
                    {
                        entity.NGY = "";
                    }
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = "";
                    }
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    if (entity.NGY == "==请选择==")
                    {
                        entity.NGY = "";
                    }
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = "";
                    }
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult PMCSubmitFormaq(Base_安全库存 entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_安全库存 Oldentity = DataFactory.Database().FindEntity<Base_安全库存>(KeyValue);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    entity.修改时间 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    IsOk = DataFactory.Database().Update(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SubmitFormToo(Base_FolwGL entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (entity.类别排序 == "==请选择==")
                {
                    entity.类别排序 = null;
                }
                if (entity.客户排序 == "==请选择==")
                {
                    entity.客户排序 = null;
                }
                
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_FolwGL Oldentity = DataFactory.Database().FindEntity<Base_FolwGL>(KeyValue);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = "开灯中";
                    }
                    if (entity.预计交期 != "" && entity.预计交期 != null && entity.预计交期 != "&nbsp;")
                    {
                        string sql = string.Format(@"select * from Base_SCJGD where S_CPJM='{0}' order by S_JHSCRQ desc", entity.汉捷PC);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (dt.Rows.Count > 0)
                        {
                            string sqls = string.Format(@"	select * from pmc_jhjh where pc='{0}' and jq='{1}'and sl='{2}'", entity.汉捷PC, entity.预计交期, entity.数量);
                            DataTable sdt = DataFactory.Database().FindTableBySql(sqls);
                            sqls = string.Format(@"	delete from pmc_jhjh where pc='{0}' and jq='{1}'and sl='{2}'", entity.汉捷PC, entity.预计交期, entity.数量);
                            DataFactory.Database().FindTableBySql(sqls);
                            PMC_JHJH pmc = new PMC_JHJH();
                            pmc.id = Guid.NewGuid().ToString();
                            pmc.jq = Convert.ToDateTime(entity.预计交期);
                            pmc.sl = Convert.ToInt32(entity.数量);
                            pmc.pc = entity.汉捷PC;
                            pmc.so = dt.Rows[0]["S_SO"].ToString();
                            pmc.wo = dt.Rows[0]["S_JGD"].ToString();
                            DataFactory.Database().Insert(pmc);

                        }
                    }
                    if (entity.Ordertype != "试")
                    {
                        OA.Controllers.SalerController.DataSynWebService("Item Master");
                        OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                        string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", entity.销售订单, entity.汉捷PC);
                        DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                        if (ddt.Rows.Count == 0)
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Judy.Sheng@herm-archer.com", "lingxian.shen@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.销售订单 + ":事项顺序（7.1）【国内订单汇总检测开灯事项7.1】", "HI Team,请查看<br/>件码为：" + entity.汉捷PC + "事项号（7.1）、QAD未录入销售订单信息!<br/>");
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "QAD未录入销售订单信息!" }.ToString());
                        }
                    }
                    IsOk = DataFactory.Database().Update(entity);
                    //国内ID stateReason  
                    string sqlt = string.Format(@"select * from PMC_ProductionGreenLight where	stateReason='{0}'  ", KeyValue);
                    DataTable kdsql = DataFactory.Database().FindTableBySql(sqlt);
                    if (kdsql.Rows.Count > 0)
                    {
                        string sql = string.Format(@" update PMC_ProductionGreenLight set custemname='{0}',Ordertype='{1}',jlsl='{3}',khjq='{4}' where stateReason='{2}'", entity.客户, entity.Ordertype, entity.id, entity.数量, entity.交期);
                        DataFactory.Database().FindTableBySql(sql);
                    }
                    else
                    {
                       


                        //数量、交期、材料，三项字段不为空 就新增
                        if (entity.数量 != "" && entity.材料 != "" && entity.交期 != "" && entity.数量 != "&nbsp;" && entity.材料 != "&nbsp;" && entity.交期 != "&nbsp;" && entity.Ordertype != "&nbsp;" && entity.Ordertype != "")
                        {
                            string sqlSelesOrder = string.Format(@"     select case when  max(salesord) is null then '{0}' else '99-'+RIGHT('0000'+cast((max(replace(salesord,'99-',''))+1) as varchar(50)),4)  end as salesord
  from 临时销售单 where salesord like '99-%'  and len(salesord)=7", "99-0001");
                            if (entity.汉捷PC != "" && entity.汉捷PC != null && entity.汉捷PC != "&nbsp;")
                            {
                                DataTable da = DataFactory.Database().FindTableBySql(sqlSelesOrder);
                                PMC_ProductionGreenLight pmcentity = new PMC_ProductionGreenLight();
                                pmcentity.id = Guid.NewGuid().ToString();
                                pmcentity.itemnum = entity.汉捷PC;
                                pmcentity.tsjs = "3";
                                pmcentity.Prioritylevel = "99";
                                pmcentity.custemname = entity.客户;
                                pmcentity.salenum = "";
                                pmcentity.yjtime = DateTime.Now.ToString("yyyy-MM-dd");
                                pmcentity.khjq = entity.交期;
                                pmcentity.stateReason = KeyValue;
                                pmcentity.Ordertype = entity.Ordertype;
                                pmcentity.salesord = da.Rows[0]["salesord"].ToString();
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into 临时销售单 values('{0}')", da.Rows[0]["salesord"].ToString()));
                                pmcentity.jlsl = entity.数量;
                                pmcentity.staff = 0;
                                pmcentity.qdkd = 0;
                                pmcentity.qadpmc = 0;
                                pmcentity.materials = 0;
                                pmcentity.ddjqad = 0;
                                pmcentity.gyfb = 0;
                                pmcentity.mbom = 0;
                                pmcentity.jmqad = 0;
                                pmcentity.equipment = 0;
                                pmcentity.pfmea = 0;
                                pmcentity.gng = 0;
                                pmcentity.gngg = 0;
                                pmcentity.xdd = 0;
                                pmcentity.environment = 0;
                                pmcentity.safety = 0;
                                pmcentity.drawing = 0;
                                pmcentity.kjrpc = 0;
                                pmcentity.procedures = 0;
                                pmcentity.pc = 0;
                                pmcentity.process = "OP04-OP40";
                                pmcentity.CreateDate = DateTime.Now;
                                pmcentity.CreateUserName = "超级管理员";
                                pmcentity.state = "0";
                                //  pmcentity.safetyremark = 0;
                                DataFactory.Database().Insert(pmcentity);

                                //从表
                                PMC_ProState prost = new PMC_ProState();
                                PMC_ProStateALL ppsall = new PMC_ProStateALL();
                                prost.id = Guid.NewGuid().ToString();
                                prost.Sid = pmcentity.id;
                                prost = InitSubmit(prost, ppsall);
                                DataFactory.Database().Insert(prost);

                               
                                //string ghd = string.Format(@"select * from Base_SCJGD where S_CPJM='{0}'", pmcentity.itemnum);
                                //DataTable str = DataFactory.Database().FindTableBySql(ghd);
                                //if (str.Rows.Count == 0)
                                //{
                                Base_SCJGD items = new Base_SCJGD();
                                List<string> list = new List<string>();
                                string ghsw = string.Format(@" select  * from [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where marks='1' and mecode='{0}'", pmcentity.itemnum);
                                DataTable gye = DataFactory.Database().FindTableBySql(ghsw);
                                if (gye.Rows.Count > 0)
                                {
                                    for (int i = 0; i < gye.Rows.Count; i++)
                                    {
                                        list.Add(gye.Rows[i]["MeNum"].ToString());
                                    }
                                }
                                else
                                {
                                    list.Add("5");
                                    list.Add("10");
                                    list.Add("20");
                                    list.Add("30");
                                    list.Add("40");
                                }

                                for (int i = 0; i < list.Count; i++)
                                {
                                    items.Create();
                                    items.id = Guid.NewGuid().ToString();
                                    items.S_JGD = pmcentity.salenum;
                                    items.S_CPJM = pmcentity.itemnum;
                                    items.S_SO = pmcentity.salesord;
                                    items.S_GX = Convert.ToInt32(list[i]);
                                    items.S_LD = "R";
                                    items.S_JHSL = pmcentity.jlsl;
                                    items.S_JISL = pmcentity.jlsl;
                                    if (items.S_JISL != "" && items.S_JISL != "N/A" && items.S_JISL != "&nbsp;")
                                    {
                                        items.S_SYJGSL = (Convert.ToInt32(items.S_JISL) + 3).ToString();
                                    }
                                    items.S_KDID = pmcentity.id;

                                    DataFactory.Database().Insert<Base_SCJGD>(items);
                                }
                                if (entity.Ordertype != "试")
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com","Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, null, "自动开灯数据（" + DateTime.Now.ToString("yyyyMMdd") + "）", "<br/>产品件码为：" + entity.汉捷PC + "、销售单号为：" + pmcentity.salesord + "订单类型为:" + entity.Ordertype + "、请进入生产开灯进行操作!<br/><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/Index?wlname=" + pmcentity.salesord + "'>点击进入</a>");
                                }


                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Judy.Sheng@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, null, new List<string> {  "kyle.sun@herm-archer.com" }, null, "开灯、计划流程启动通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", "<br/>产品件码为：" + entity.汉捷PC + "、销售单号为：" + pmcentity.salesord + "订单类型为:" + entity.Ordertype + "、工单开灯及生产计划两个流程，都已启动!<br/>");

                                //}
                            }
                        }

                    }

                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = null;
                    }
                

                    IsOk = DataFactory.Database().Insert(entity);
                }


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult FSubmitFormToo(Base_FolwGL entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "复制成功。" : "复制成功。";
                if (entity.类别排序 == "==请选择==")
                {
                    entity.类别排序 = null;
                }
                if (entity.客户排序 == "==请选择==")
                {
                    entity.客户排序 = null;
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_FolwGL Oldentity = DataFactory.Database().FindEntity<Base_FolwGL>(KeyValue);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = "开灯中";
                    }
                    if (entity.预计交期 != "" && entity.预计交期 != null && entity.预计交期 != "&nbsp;")
                    {
                        string sql = string.Format(@"select * from Base_SCJGD where S_CPJM='{0}' order by S_JHSCRQ desc", entity.汉捷PC);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (dt.Rows.Count > 0)
                        {
                            string sqls = string.Format(@"	select * from pmc_jhjh where pc='{0}' and jq='{1}'and sl='{2}'", entity.汉捷PC, entity.预计交期, entity.数量);
                            DataTable sdt = DataFactory.Database().FindTableBySql(sqls);
                            sqls = string.Format(@"	delete from pmc_jhjh where pc='{0}' and jq='{1}'and sl='{2}'", entity.汉捷PC, entity.预计交期, entity.数量);
                            DataFactory.Database().FindTableBySql(sqls);
                            PMC_JHJH pmc = new PMC_JHJH();
                            pmc.id = Guid.NewGuid().ToString();
                            pmc.jq = Convert.ToDateTime(entity.预计交期);
                            pmc.sl = Convert.ToInt32(entity.数量);
                            pmc.pc = entity.汉捷PC;
                            pmc.so = dt.Rows[0]["S_SO"].ToString();
                            pmc.wo = dt.Rows[0]["S_JGD"].ToString();
                            DataFactory.Database().Insert(pmc);

                        }
                    }
                    if (entity.Ordertype != "试")
                    {
                        OA.Controllers.SalerController.DataSynWebService("Item Master");
                        OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                        string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", entity.销售订单, entity.汉捷PC);
                        DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                        if (ddt.Rows.Count == 0)
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Judy.Sheng@herm-archer.com", "lingxian.shen@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.销售订单 + ":事项顺序（7.1）【国内订单汇总检测开灯事项7.1】", "HI Team,请查看<br/>件码为：" + entity.汉捷PC + "事项号（7.1）、QAD未录入销售订单信息!<br/>");
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "QAD未录入销售订单信息!" }.ToString());
                        }
                    }
                    entity.id = Guid.NewGuid().ToString();
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = null;
                    }

                    IsOk = DataFactory.Database().Insert(entity);
                    //国内ID stateReason  
                    string sqlt = string.Format(@"select * from PMC_ProductionGreenLight where	stateReason='{0}'  ", KeyValue);
                    DataTable kdsql = DataFactory.Database().FindTableBySql(sqlt);
                    if (kdsql.Rows.Count > 0)
                    {
                        string sql = string.Format(@" update PMC_ProductionGreenLight set custemname='{0}',Ordertype='{1}',jlsl='{3}',khjq='{4}' where stateReason='{2}'", entity.客户, entity.Ordertype, entity.id, entity.数量, entity.交期);
                        DataFactory.Database().FindTableBySql(sql);
                    }
                    else
                    {

                        //数量、交期、材料，三项字段不为空 就新增
                        if (entity.数量 != "" && entity.材料 != "" && entity.交期 != "" && entity.数量 != "&nbsp;" && entity.材料 != "&nbsp;" && entity.交期 != "&nbsp;" && entity.Ordertype != "&nbsp;" && entity.Ordertype != "")
                        {
                            string sqlSelesOrder = string.Format(@"     select case when  max(salesord) is null then '{0}' else '99-'+RIGHT('0000'+cast((max(replace(salesord,'99-',''))+1) as varchar(50)),4)  end as salesord
  from 临时销售单 where salesord like '99-%'  and len(salesord)=7", "99-0001");
                            if (entity.汉捷PC != "" && entity.汉捷PC != null && entity.汉捷PC != "&nbsp;")
                            {
                                DataTable da = DataFactory.Database().FindTableBySql(sqlSelesOrder);
                                PMC_ProductionGreenLight pmcentity = new PMC_ProductionGreenLight();
                                pmcentity.id = Guid.NewGuid().ToString();
                                pmcentity.itemnum = entity.汉捷PC;
                                pmcentity.tsjs = "3";
                                pmcentity.Prioritylevel = "99";
                                pmcentity.custemname = entity.客户;
                                pmcentity.salenum = "";
                                pmcentity.yjtime = DateTime.Now.ToString("yyyy-MM-dd");
                                pmcentity.khjq = entity.交期;
                                pmcentity.stateReason = KeyValue;
                                pmcentity.Ordertype = entity.Ordertype;
                                pmcentity.salesord = da.Rows[0]["salesord"].ToString();
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into 临时销售单 values('{0}')", da.Rows[0]["salesord"].ToString()));
                                pmcentity.jlsl = entity.数量;
                                pmcentity.staff = 0;
                                pmcentity.qdkd = 0;
                                pmcentity.qadpmc = 0;
                                pmcentity.materials = 0;
                                pmcentity.ddjqad = 0;
                                pmcentity.gyfb = 0;
                                pmcentity.mbom = 0;
                                pmcentity.jmqad = 0;
                                pmcentity.equipment = 0;
                                pmcentity.pfmea = 0;
                                pmcentity.gng = 0;
                                pmcentity.gngg = 0;
                                pmcentity.xdd = 0;
                                pmcentity.environment = 0;
                                pmcentity.safety = 0;
                                pmcentity.drawing = 0;
                                pmcentity.kjrpc = 0;
                                pmcentity.procedures = 0;
                                pmcentity.pc = 0;
                                pmcentity.process = "OP04-OP40";
                                pmcentity.CreateDate = DateTime.Now;
                                pmcentity.CreateUserName = "超级管理员";
                                pmcentity.state = "0";
                                //  pmcentity.safetyremark = 0;
                                DataFactory.Database().Insert(pmcentity);

                                //从表
                                PMC_ProState prost = new PMC_ProState();
                                PMC_ProStateALL ppsall = new PMC_ProStateALL();
                                prost.id = Guid.NewGuid().ToString();
                                prost.Sid = pmcentity.id;
                                prost = InitSubmit(prost, ppsall);
                                DataFactory.Database().Insert(prost);
                                
                                //string ghd = string.Format(@"select * from Base_SCJGD where S_CPJM='{0}'", pmcentity.itemnum);
                                //DataTable str = DataFactory.Database().FindTableBySql(ghd);
                                //if (str.Rows.Count == 0)
                                //{
                                Base_SCJGD items = new Base_SCJGD();
                                List<string> list = new List<string>();
                                string ghsw = string.Format(@" select  * from [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where marks='1' and mecode='{0}'", pmcentity.itemnum);
                                DataTable gye = DataFactory.Database().FindTableBySql(ghsw);
                                if (gye.Rows.Count > 0)
                                {
                                    for (int i = 0; i < gye.Rows.Count; i++)
                                    {
                                        list.Add(gye.Rows[i]["MeNum"].ToString());
                                    }
                                }
                                else
                                {
                                    list.Add("5");
                                    list.Add("10");
                                    list.Add("20");
                                    list.Add("30");
                                    list.Add("40");
                                }

                                for (int i = 0; i < list.Count; i++)
                                {
                                    items.Create();
                                    items.id = Guid.NewGuid().ToString();
                                    items.S_JGD = pmcentity.salenum;
                                    items.S_CPJM = pmcentity.itemnum;
                                    items.S_SO = pmcentity.salesord;
                                    items.S_GX = Convert.ToInt32(list[i]);
                                    items.S_LD = "R";
                                    items.S_JHSL = pmcentity.jlsl;
                                    items.S_JISL = pmcentity.jlsl;
                                    if (items.S_JISL != "" && items.S_JISL != "N/A" && items.S_JISL != "&nbsp;")
                                    {
                                        items.S_SYJGSL = (Convert.ToInt32(items.S_JISL) + 3).ToString();
                                    }
                                    items.S_KDID = pmcentity.id;

                                    DataFactory.Database().Insert<Base_SCJGD>(items);
                                }
                                if (entity.Ordertype != "试")
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com","Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, null, "自动开灯数据（" + DateTime.Now.ToString("yyyyMMdd") + "）", "<br/>产品件码为：" + entity.汉捷PC + "、销售单号为：" + pmcentity.salesord + "订单类型为:" + entity.Ordertype + "、请进入生产开灯进行操作!<br/><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/Index?wlname=" + pmcentity.salesord + "'>点击进入</a>");
                                }


                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Judy.Sheng@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "开灯、计划流程启动通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", "<br/>产品件码为：" + entity.汉捷PC + "、销售单号为：" + pmcentity.salesord + "订单类型为:" + entity.Ordertype + "、工单开灯及生产计划两个流程，都已启动!<br/>");

                                //}
                            }
                        }

                    }

                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    if (entity.状态 == "==请选择==")
                    {
                        entity.状态 = null;
                    }

                    IsOk = DataFactory.Database().Insert(entity);
                }


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult MFGSubmitFormToo(Base_FolwGL entity, string KeyValue, string gdh)
        {
            try
            {
                string tsql = string.Format(@" select * from  Base_FolwGL  where id='{0}'", KeyValue);
                DataTable dt = DataFactory.Database().FindTableBySql(tsql);
                string num = "";
                if (dt.Rows[0]["MFG时间"].ToString() == "" || dt.Rows[0]["MFG时间"].ToString() == "&nbsp;")
                {
                    num = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    num = dt.Rows[0]["MFG时间"].ToString();
                }
                string sql = string.Format(@" update Base_FolwGL set 预计交期='{0}',上机日期='{1}',MFG时间='{3}' where id='{2}'", entity.预计交期, entity.上机日期, KeyValue, num.ToString());
                DataFactory.Database().FindTableBySql(sql);


                return Content(new JsonMessage { Success = true, Code = "1", Message = "编辑成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult ZDSCKDSJ(string KeyValue)
        {
            try
            {
                string sqlst = string.Format(@"SELECT a.id,'' 类别,(select top 1  CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where QADCusID=Buyer) 客户, OrderNo 销售订单,REF_No 客户PN,HAT_Code 件码,Quantity 数量 ,Required_Date 交期,'' 材料, '' 生产排序,'' 备注,'','','','','','','','',''   FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1'  and b.Currency='人民币'  and a.id  not in(select c.id from Base_FolwGL c)  order by 客户 desc");
                DataTable dtr = DataFactory.Database().FindTableBySql(sqlst);

                string jkfdjkfgs = string.Format(@"   update Base_FolwGL set 生产排序='2' where 生产排序='&nbsp;'
insert into Base_FolwGL
SELECT a.id,'' 类别,(select top 1  CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where QADCusID=Buyer) 客户, OrderNo 销售订单,REF_No 客户PN,HAT_Code 件码,Quantity 数量 ,Required_Date 交期,'' 材料, '' 生产排序,'' 备注,'','','','','','','','','','',''   FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1' and a.id  not in(select c.id from Base_FolwGL c)  order by 客户 desc");
                DataFactory.Database().FindTableBySql(jkfdjkfgs);

            }
            catch (Exception )
            {

                throw;
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "同步成功!" }.ToString());
        }

        public ActionResult MFGFrom()
        {
            return View();
        }
        public PMC_ProState InitSubmit(PMC_ProState prost, PMC_ProStateALL prostall)
        {
            #region 初始化
            if (prost.qdkd == "" || prost.qdkd == null)
            {
                prost.qdkd = "申请中";
            }
            if (prost.qadpmc == "" || prost.qadpmc == null)
            {
                prost.qadpmc = "申请中";
            }
            if (prost.kjrpc == "" || prost.kjrpc == null)
            {
                prost.kjrpc = "申请中";
            }
            if (prost.gng == "" || prost.gng == null)
            {
                prost.gng = "申请中";
            }
            if (prost.gngs == "" || prost.gngs == null)
            {
                prost.gngs = "申请中";
            }
            if (prost.gyfb == "" || prost.gyfb == null)
            {
                prost.gyfb = "申请中";
            }
            if (prost.jmqad == "" || prost.jmqad == null)
            {
                prost.jmqad = "申请中";
            }
            if (prost.materials == "" || prost.materials == null)
            {
                prost.materials = "申请中";
            }
            if (prost.mbom == "" || prost.mbom == null)
            {
                prost.mbom = "申请中";
            }
            if (prost.pc == "" || prost.pc == null)
            {
                prost.pc = "申请中";
            }
            if (prost.pfmea == "" || prost.pfmea == null)
            {
                prost.pfmea = "申请中";
            }
            if (prost.procedures == "" || prost.procedures == null)
            {
                prost.procedures = "申请中";
            }
            if (prost.safety == "" || prost.safety == null)
            {
                prost.safety = "申请中";
            }
            if (prost.sop == "" || prost.sop == null)
            {
                prost.sop = "申请中";
            }
            if (prost.staff == "" || prost.staff == null)
            {
                prost.staff = "申请中";
            }
            if (prost.tooling == "" || prost.tooling == null)
            {
                prost.tooling = "申请中";
            }
            if (prost.ddjqad == "" || prost.ddjqad == null)
            {
                prost.ddjqad = "申请中";
            }
            if (prost.drawing == "" || prost.drawing == null)
            {
                prost.drawing = "申请中";
            }
            if (prost.environment == "" || prost.environment == null)
            {
                prost.environment = "申请中";
            }
            if (prost.equipment == "" || prost.equipment == null)
            {
                prost.equipment = "申请中";
            }
            if (prost.fixture == "" || prost.fixture == null)
            {
                prost.fixture = "申请中";
            }
            if (prost.kzjh == "" || prost.kzjh == null)
            {
                prost.kzjh = "申请中";
            }
            if (prost.xdd == "" || prost.xdd == null)
            {
                prost.xdd = "申请中";
            }
            if (prost.gngg == "" || prost.gngg == null)
            {
                prost.gngg = "申请中";
            }
            #endregion

            #region 初始化返工同意数据
            if (prostall.qdkdALL == "0")
            {
                prost.qdkd = "已同意";
            }
            if (prostall.qadpmcALL == "0")
            {
                prost.qadpmc = "已同意";
            }
            if (prostall.kjrpcALL == "0")
            {
                prost.kjrpc = "已同意";
            }
            if (prostall.gngALL == "0")
            {
                prost.gng = "已同意";
            }
            if (prostall.gngsALL == "0")
            {
                prost.gngs = "已同意";
            }
            if (prostall.gyfbALL == "0")
            {
                prost.gyfb = "已同意";
            }
            if (prostall.jmqadALL == "0")
            {
                prost.jmqad = "已同意";
            }
            if (prostall.materialsALL == "0")
            {
                prost.materials = "已同意";
            }
            if (prostall.mbomALL == "0")
            {
                prost.mbom = "已同意";
            }

            if (prostall.pfmeaALL == "0")
            {
                prost.pfmea = "已同意";
            }
            if (prostall.proceduresALL == "0")
            {
                prost.procedures = "已同意";
            }
            if (prostall.safetyALL == "0")
            {
                prost.safety = "已同意";
            }
            if (prostall.sopALL == "0")
            {
                prost.sop = "已同意";
            }
            if (prostall.staffALL == "0")
            {
                prost.staff = "已同意";
            }
            if (prostall.toolingALL == "0")
            {
                prost.tooling = "已同意";
            }
            if (prostall.ddjqadALL == "0")
            {
                prost.ddjqad = "已同意";
            }
            if (prostall.drawingALL == "0")
            {
                prost.drawing = "已同意";
            }
            if (prostall.environmentALL == "0")
            {
                prost.environment = "已同意";
            }
            if (prostall.equipmentALL == "0")
            {
                prost.equipment = "已同意";
            }
            if (prostall.fixtureALL == "0")
            {
                prost.fixture = "已同意";
            }
            if (prostall.kzjhALL == "0")
            {
                prost.kzjh = "已同意";
            }
            if (prostall.xddALL == "0")
            {
                prost.xdd = "已同意";
            }
            if (prostall.gnggALL == "0")
            {
                prost.gngg = "已同意";
            }
            #endregion
            return prost;
        }
        public ActionResult SubmitFormTo(FLow_报价明细 entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (entity.大叶片 == "==请选择==")
                {
                    entity.大叶片 = "";
                }
                if (entity.小叶片 == "==请选择==")
                {
                    entity.小叶片 = "";
                }
                if (entity.来源 == " ==请选择== ")
                {
                    entity.来源 = "";
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    FLow_报价明细 Oldentity = DataFactory.Database().FindEntity<FLow_报价明细>(KeyValue);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    entity.mofidydate = DateTime.Now.ToString("yyyy-MM-dd");
                    IsOk = DataFactory.Database().Update(entity);
                    if (entity.是否关闭 == "是")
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

                        string sql = string.Format(@"	select * from FLow_报价明细 where 1=1  and id='{0}'", KeyValue);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (dt.Rows.Count > 0)
                        {
                            sb.Append("<br/><br/>");
                            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                            sb.Append("<tr>");
                            sb.Append("<th style='" + thStyle + "'>序号</th>");
                            sb.Append("<th style='" + thStyle + "'>报价序号</th>");
                            sb.Append("<th style='" + thStyle + "'>类别</th>");
                            sb.Append("<th style='" + thStyle + "'>客户</th>");
                            sb.Append("<th style='" + thStyle + "'>报价产品名称</th>");
                            sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
                            sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
                            sb.Append("<th style='" + thStyle + "'>大径</th>");
                            sb.Append("<th style='" + thStyle + "'>总高</th>");
                            sb.Append("<th style='" + thStyle + "'>中孔</th>");
                            sb.Append("<th style='" + thStyle + "'>材料</th>");
                            sb.Append("<th style='" + thStyle + "'>客户提供信息</th>");
                            sb.Append("<th style='" + thStyle + "'>备注</th>");
                            sb.Append("<th style='" + thStyle + "'>报价主题</th>");
                            sb.Append("<th style='" + thStyle + "'>需购买工装刀具</th>");
                            sb.Append("<th style='" + thStyle + "'>订单状况</th>");
                            int num = 1;
                            string sumd = "";
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string times = "";
                                int sum = i + 1;

                                sb.Append("<tr>");
                                sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                                if (dt.Rows[i]["申请日期"].ToString() != "")
                                {
                                    if (i != 0)
                                    {
                                        times = Convert.ToDateTime(dt.Rows[i - 1]["申请日期"]).ToString("yyMMdd");
                                        if (times == Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd"))
                                        {
                                            num++;
                                        }
                                        else
                                        {
                                            num = 1;
                                        }
                                    }
                                    else
                                    {
                                        times = Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd");
                                    }


                                    if (num.ToString().Length == 1)
                                    {
                                        sumd = "0" + num.ToString();
                                    }
                                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd") + sumd + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                }

                                if (dt.Rows[i]["类别"].ToString() != "&nbsp;" || dt.Rows[i]["类别"].ToString() != "")
                                {
                                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                }

                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价产品名称"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大径"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总高"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["中孔"].ToString() + "</td>");

                                if (dt.Rows[i]["材料"].ToString() != "&nbsp;" || dt.Rows[i]["材料"].ToString() != "")
                                {
                                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                }
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户提供信息"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["备注"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价主题"].ToString() + "</td>");

                                if (dt.Rows[i]["需购买工装刀具"].ToString() != "&nbsp;" || dt.Rows[i]["需购买工装刀具"].ToString() != "")
                                {
                                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["需购买工装刀具"].ToString() + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                }
                                if (dt.Rows[i]["订单状况"].ToString() != "&nbsp;" || dt.Rows[i]["订单状况"].ToString() != "")
                                {
                                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["订单状况"].ToString() + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                }

                                sb.Append("</tr>");
                            }


                        }

                        sb.Append("</table>");
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Judy.Sheng@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "allan.zhu@herm-archer.com", "lingxian.shen@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, "已关闭国内报价要求（" + DateTime.Now.ToString("yyyyMMdd") + "）", sb.ToString() + "<br/>国内报价要求:<a href='http://localhost:8083/OA/Saler/SHowt'>点击进入</a><br/>历史查询页面:<a href='http://localhost:8083/OA/Saler/FlowIndex'>点击进入</a><br/>");
                    }
                }
                else
                {
                    entity.Create();
                    entity.createdate = DateTime.Now.ToString("yyyy-MM-dd");
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult KFDelete(string KeyValue)
        {
            string sql = string.Format(@" delete from FLow_报价明细 where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult KFDeleteTo(string KeyValue)
        {
            //string name = ManageProvider.Provider.Current().UserName;
            //if (name != "超级管理员")
            //{
            //    return Content(new JsonMessage { Success = false, Code = "-1", Message = "删除失败、你没有权限删除！" }.ToString());
            //}
            string sql = string.Format(@" delete from Base_FolwGL where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult PMCKFDelete(string KeyValue)
        {
            string sql = string.Format(@" delete from PMC_WLSHTZ where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult PMCKFDeleteTo(string KeyValue)
        {
            string sql = string.Format(@" delete from PMC_WLEJBM where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult SHowT()
        {
            return View();
        }
        public ActionResult SHowTo()
        {
            return View();
        }
        public ActionResult LSSHowTo()
        {
            return View();
        }
        public ActionResult SHowsTo()
        {
            return View();
        }
        public ActionResult TFForm()
        {
            return View();
        }

        public ActionResult PMCFForm()
        {
            return View();
        }
        public ActionResult PMCFFormTo()
        {
            return View();
        }
        public ActionResult GLBJ(string taskId)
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
            sb.Append("<br/><br/>");
            sb.Append("<h1>国内报价要求</h1>");
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>序号</th>");
            sb.Append("<th style='" + thStyle + "'>报价序号</th>");
            sb.Append("<th style='" + thStyle + "'>类别</th>");
            sb.Append("<th style='" + thStyle + "'>客户</th>");
            sb.Append("<th style='" + thStyle + "'>报价产品名称</th>");
            sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
            sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
            sb.Append("<th style='" + thStyle + "'>大径</th>");
            sb.Append("<th style='" + thStyle + "'>总高</th>");
            sb.Append("<th style='" + thStyle + "'>中孔</th>");
            sb.Append("<th style='" + thStyle + "'>来源</th>");
            sb.Append("<th style='" + thStyle + "'>材料</th>");
            sb.Append("<th style='" + thStyle + "'>客户提供信息</th>");
            sb.Append("<th style='" + thStyle + "'>报价主题</th>");
            sb.Append("<th style='" + thStyle + "'>铣削（大）</th>");
            sb.Append("<th style='" + thStyle + "'>铣削（小）</th>");
            sb.Append("<th style='" + thStyle + "'>附件</th>");
            sb.Append("<tr>");
            string sql = string.Format(@"select * from FLow_报价明细 where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  order by 客户 desc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                int num = 1;
                string sumd = "";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string times = "";
                    int sum = i + 1;


                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    if (dt.Rows[i]["申请日期"].ToString() != "")
                    {
                        if (i != 0)
                        {
                            times = Convert.ToDateTime(dt.Rows[i - 1]["申请日期"]).ToString("yyMMdd");
                            if (times == Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd"))
                            {
                                num++;
                            }
                            else
                            {
                                num = 1;
                            }
                        }
                        else
                        {
                            times = Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd");
                        }


                        if (num.ToString().Length == 1)
                        {
                            sumd = "0" + num.ToString();
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["申请日期"]).ToString("yyMMdd") + sumd + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["类别"].ToString() != "&nbsp;" || dt.Rows[i]["类别"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价产品名称"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大径"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总高"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["中孔"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["来源"].ToString() + "</td>");
                    if (dt.Rows[i]["材料"].ToString() != "&nbsp;" || dt.Rows[i]["材料"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户提供信息"].ToString() + "</td>");

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价主题"].ToString() + "</td>");

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["大叶片"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["小叶片"].ToString() + "</td>");

                    string sqls = string.Format(@"  select * from Base_CommonAccessory where CommonId='{0}-XSDD'", dt.Rows[i]["id"].ToString());
                    DataTable std = DataFactory.Database().FindTableBySql(sqls);
                    if (std.Rows.Count > 0)
                    {
                        sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/Saler/GDPMCDC?id=" + dt.Rows[i]["id"].ToString() + "'>下载</a></td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>暂无附件</td>");
                    }

                    sb.Append("</tr>");
                }

                sb.Append("</table>");


            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<tr>");
                sb.Append("</table>");
            }
            StringBuilder srb = new StringBuilder();
            string trs = string.Format(@"select * from FLow_报价明细 where 1=1 and 是否关闭='是'  and REPLACE( 申请日期,'-','/')>'{0}'  order by 申请日期 desc", DateTime.Now.AddDays(-30).ToString("yyyy/MM/dd"));
            DataTable dtt = DataFactory.Database().FindTableBySql(trs);
            if (dtt.Rows.Count > 0)
            {
                srb.Append("<br/><br/>");
                srb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                srb.Append("<tr>");
                srb.Append("<th style='" + thStyle + "'>序号</th>");
                srb.Append("<th style='" + thStyle + "'>报价序号</th>");
                srb.Append("<th style='" + thStyle + "'>类别</th>");
                srb.Append("<th style='" + thStyle + "'>客户</th>");
                srb.Append("<th style='" + thStyle + "'>报价产品名称</th>");
                srb.Append("<th style='" + thStyle + "'>客户P/N</th>");
                srb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
                srb.Append("<th style='" + thStyle + "'>大径</th>");
                srb.Append("<th style='" + thStyle + "'>总高</th>");
                srb.Append("<th style='" + thStyle + "'>中孔</th>");
                srb.Append("<th style='" + thStyle + "'>来源</th>");
                srb.Append("<th style='" + thStyle + "'>材料</th>");
                srb.Append("<th style='" + thStyle + "'>客户提供信息</th>");
                srb.Append("<th style='" + thStyle + "'>报价主题</th>");
                srb.Append("<th style='" + thStyle + "'>铣削（大）</th>");
                srb.Append("<th style='" + thStyle + "'>铣削（小）</th>");
                srb.Append("<th style='" + thStyle + "'>附件</th>");
                int num = 1;
                string sumd = "";
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    string times = "";
                    int sum = i + 1;

                    srb.Append("<tr>");
                    srb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    if (dtt.Rows[i]["申请日期"].ToString() != "")
                    {
                        if (i != 0)
                        {
                            times = Convert.ToDateTime(dtt.Rows[i - 1]["申请日期"]).ToString("yyMMdd");
                            if (times == Convert.ToDateTime(dtt.Rows[i]["申请日期"]).ToString("yyMMdd"))
                            {
                                num++;
                            }
                            else
                            {
                                num = 1;
                            }
                        }
                        else
                        {
                            times = Convert.ToDateTime(dtt.Rows[i]["申请日期"]).ToString("yyMMdd");
                        }


                        if (num.ToString().Length == 1)
                        {
                            sumd = "0" + num.ToString();
                        }
                        srb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtt.Rows[i]["申请日期"]).ToString("yyMMdd") + sumd + "</td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dtt.Rows[i]["类别"].ToString() != "&nbsp;" || dtt.Rows[i]["类别"].ToString() != "")
                    {
                        srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["客户"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["报价产品名称"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["客户PN"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["大径"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["总高"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["中孔"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["来源"].ToString() + "</td>");
                    if (dtt.Rows[i]["材料"].ToString() != "&nbsp;" || dtt.Rows[i]["材料"].ToString() != "")
                    {
                        srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["材料"].ToString() + "</td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["客户提供信息"].ToString() + "</td>");

                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["报价主题"].ToString() + "</td>");

                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["大叶片"].ToString() + "</td>");
                    srb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["小叶片"].ToString() + "</td>");
                    string tqls = string.Format(@"  select * from Base_CommonAccessory where CommonId='{0}-XSDD'", dtt.Rows[i]["id"].ToString());
                    DataTable std = DataFactory.Database().FindTableBySql(tqls);
                    if (std.Rows.Count > 0)
                    {
                        srb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/Saler/GDPMCDC?id=" + dtt.Rows[i]["id"].ToString() + "'>下载</a></td>");
                    }
                    else
                    {
                        srb.Append("<td style='" + tdStyle + "'>暂无附件</td>");
                    }
                    srb.Append("</tr>");
                }

                srb.Append("</table>");
                sb.Append("</br></br></br><h1>已关闭一个月内的国内报价要求</h1></br>");
                sb.Append(srb);
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());

        }

        public ActionResult GDPMCDC(string id)
        {
            Dictionary<string, Stream> test = new Dictionary<string, Stream>();
            string sql = string.Format(@" select * from Base_CommonAccessory where CommonId='{0}-XSDD'", id);
            DataTable Sdt = DataFactory.Database().FindTableBySql(sql);
            if (Sdt.Rows.Count > 0)
            {
                FileStream fs = new FileStream(Server.MapPath(Sdt.Rows[0]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                Stream stream = fs;
                test.Add(Sdt.Rows[0]["filename"].ToString() + Sdt.Rows[0]["filetype"].ToString(), stream);

                if (Sdt.Rows.Count > 1)
                {
                    FileStream fs1 = new FileStream(Server.MapPath(Sdt.Rows[1]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                    Stream stream1 = fs1;
                    test.Add(Sdt.Rows[1]["filename"].ToString() + Sdt.Rows[1]["filetype"].ToString(), stream1);
                }
                if (Sdt.Rows.Count > 2)
                {
                    FileStream fs2 = new FileStream(Server.MapPath(Sdt.Rows[2]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                    Stream stream2 = fs2;
                    test.Add(Sdt.Rows[2]["filename"].ToString() + Sdt.Rows[2]["filetype"].ToString(), stream2);
                }
                if (Sdt.Rows.Count > 3)
                {
                    FileStream fs3 = new FileStream(Server.MapPath(Sdt.Rows[3]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                    Stream stream3 = fs3;
                    test.Add(Sdt.Rows[3]["filename"].ToString() + Sdt.Rows[3]["filetype"].ToString(), stream3);
                }
                if (Sdt.Rows.Count > 4)
                {
                    FileStream fs4 = new FileStream(Server.MapPath(Sdt.Rows[4]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                    Stream stream4 = fs4;
                    test.Add(Sdt.Rows[4]["filename"].ToString() + Sdt.Rows[4]["filetype"].ToString(), stream4);
                }
                if (Sdt.Rows.Count > 5)
                {
                    FileStream fs5 = new FileStream(Server.MapPath(Sdt.Rows[5]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                    Stream stream5 = fs5;
                    test.Add(Sdt.Rows[5]["filename"].ToString() + Sdt.Rows[5]["filetype"].ToString(), stream5);
                }
            }


            return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode("附件压缩包" + ".zip"));//压缩文件下载 
        }
        public ActionResult GLBJTo(string taskId)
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
            string thStyleTo = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #E8FFC4;";

            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            string GNStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string redtdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;
                        color:red";

            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"   update  Base_FolwGL set MFG时间=NULL where MFG时间='0'   select * from (
select *,(case when 状态='已出货' then '1' else '2' end) px from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null) ) t  order by px desc, 交期 asc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                sb.Append("<br/><span style='color:red;background-color:yellow; font-size:20px';> 以下是国内订单汇总、请慎重对待！红字为当天新增项</span>");
                sb.Append("<br/><br/>");
                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>类别</th>");
                sb.Append("<th style='" + thStyle + "'>客户</th>");
                sb.Append("<th style='" + thStyle + "'>销售订单</th>");
                sb.Append("<th style='" + thStyle + "'>项目号</th>");
                sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
                sb.Append("<th style='" + thStyle + "'>数量</th>");
                sb.Append("<th style='" + thStyle + "'>交期</th>");
                sb.Append("<th style='" + thStyle + "'>材料</th>");
                sb.Append("<th style='" + thStyle + "'>生产排序</th>");
                sb.Append("<th style='" + thStyle + "'>状态</th>");
                sb.Append("<th style='" + thStyleTo + "'>预计交期</th>");
                sb.Append("<th style='" + thStyleTo + "'>备注</th>");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["id"].ToString().Contains(DateTime.Now.ToString("yyyyMMdd")))
                    {
                        GNStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                    }
                    else
                    {
                        GNStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:black;
                        background-color: #ffffff;";
                    }
                    int sum = i + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + GNStyle + "'>" + sum + "</td>");
                    if (dt.Rows[i]["类别"].ToString() != "&nbsp;" && dt.Rows[i]["类别"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }

                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["销售订单"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["项目号"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["数量"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["交期"].ToString() + "</td>");
                    if (dt.Rows[i]["材料"].ToString() != "&nbsp;" || dt.Rows[i]["材料"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["生产排序"].ToString() != "&nbsp;" && dt.Rows[i]["生产排序"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["生产排序"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["状态"].ToString() != "&nbsp;" && dt.Rows[i]["状态"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["状态"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["预计交期"].ToString() != "&nbsp;" && dt.Rows[i]["预计交期"].ToString() != "")
                    {
                        if (dt.Rows[i]["MFG时间"].ToString() != "&nbsp;" && dt.Rows[i]["MFG时间"].ToString() != "" && dt.Rows[i]["MFG时间"].ToString() != "0")
                        {
                            if (DateTime.Now <= Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["MFG时间"]).AddDays(1).ToString("yyyy-MM-dd") + " 08:30:00"))
                            {
                                sb.Append("<td style='" + redtdStyle + "'>" + dt.Rows[i]["预计交期"] + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["预计交期"] + "</td>");
                            }
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["预计交期"] + "</td>");
                        }

                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["备注"].ToString() != "&nbsp;" && dt.Rows[i]["备注"].ToString() != "")
                    {
                        string sqlJHJH = @"select top 1 * from pmc_jhjh where so = '" + dt.Rows[i]["销售订单"].ToString() + "' and pc = '" + dt.Rows[i]["汉捷PC"].ToString() + "' order by jq desc";

                        DataTable dtJHJH = DataFactory.Database().FindTableBySql(sqlJHJH);
                        string txts = "";
                        if (DataHelper.IsExistRows(dtJHJH))
                        {

                            for (int k = 0; k < dtJHJH.Rows.Count; k++)
                            {
                                if (dtJHJH.Rows[k]["jq"].ToString() != "" && dtJHJH.Rows[k]["jq"].ToString() != "&nbsp;")
                                {
                                    txts += "交期：" + Convert.ToDateTime(dtJHJH.Rows[k]["jq"]).ToString("yyMMdd") + "/数量" + dtJHJH.Rows[k]["sl"] + "</br>";
                                }

                            }

                        }

                        if (dt.Rows[i]["MFG时间"].ToString() != "&nbsp;" && dt.Rows[i]["MFG时间"].ToString() != "")
                        {
                            if (DateTime.Now <= Convert.ToDateTime(dt.Rows[i]["MFG时间"]).AddDays(1))
                            {
                                sb.Append("<td style='" + redtdStyle + "'>" + txts + "</br>" + dt.Rows[i]["备注"].ToString() + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>" + txts + "</br>" + dt.Rows[i]["备注"].ToString() + "</td>");
                            }
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + txts + "</br>" + dt.Rows[i]["备注"].ToString() + "</td>");
                        }



                    }
                    else
                    {
                        sb.Append(@"<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());

        }

        public ActionResult LSGLBJTo(string taskId)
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
            string thStyleTo = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #E8FFC4;";

            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            string GNStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string redtdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;
                        color:red";

            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"  update  Base_FolwGL set 交期=NULL where 交期='&nbsp;'   update  Base_FolwGL set MFG时间=NULL where MFG时间='0'    select * from (
  select ( RIGHT('0'+CAST( Year(交期) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(交期) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(交期) AS nvarchar(50)),2)) sjjq,* from Base_FolwGL 
  where 1=1 and 是否关闭='是' and 类别<>'' and 类别<>'&nbsp;' and id not in('202110131559402399','a099c055-837b-4a4c-95a9-d77df49eedb2') ) t order by  交期 asc  ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                sb.Append("<br/><br/>");
                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>类别</th>");
                sb.Append("<th style='" + thStyle + "'>客户</th>");
                sb.Append("<th style='" + thStyle + "'>销售订单</th>");
                sb.Append("<th style='" + thStyle + "'>项目号</th>");
                sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");
                sb.Append("<th style='" + thStyle + "'>数量</th>");
                sb.Append("<th style='" + thStyle + "'>交期</th>");
                sb.Append("<th style='" + thStyle + "'>材料</th>");
                sb.Append("<th style='" + thStyle + "'>生产排序</th>");
                sb.Append("<th style='" + thStyle + "'>状态</th>");
                sb.Append("<th style='" + thStyleTo + "'>预计交期</th>");
                sb.Append("<th style='" + thStyleTo + "'>备注</th>");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["id"].ToString().Contains(DateTime.Now.ToString("yyyyMMdd")))
                    {
                        GNStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                    }
                    else
                    {
                        GNStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:black;
                        background-color: #ffffff;";
                    }
                    int sum = i + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + GNStyle + "'>" + sum + "</td>");
                    if (dt.Rows[i]["类别"].ToString() != "&nbsp;" && dt.Rows[i]["类别"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }

                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["销售订单"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["项目号"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["数量"].ToString() + "</td>");
                    sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["交期"].ToString() + "</td>");
                    if (dt.Rows[i]["材料"].ToString() != "&nbsp;" || dt.Rows[i]["材料"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["生产排序"].ToString() != "&nbsp;" && dt.Rows[i]["生产排序"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["生产排序"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["状态"].ToString() != "&nbsp;" && dt.Rows[i]["状态"].ToString() != "")
                    {
                        sb.Append("<td style='" + GNStyle + "'>" + dt.Rows[i]["状态"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + GNStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["预计交期"].ToString() != "&nbsp;" && dt.Rows[i]["预计交期"].ToString() != "")
                    {
                        if (dt.Rows[i]["MFG时间"].ToString() != "&nbsp;" && dt.Rows[i]["MFG时间"].ToString() != "" && dt.Rows[i]["MFG时间"].ToString() != "0")
                        {
                            if (DateTime.Now <= Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["MFG时间"]).AddDays(1).ToString("yyyy-MM-dd") + " 08:30:00"))
                            {
                                sb.Append("<td style='" + redtdStyle + "'>" + dt.Rows[i]["预计交期"] + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["预计交期"] + "</td>");
                            }
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["预计交期"] + "</td>");
                        }

                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["备注"].ToString() != "&nbsp;" && dt.Rows[i]["备注"].ToString() != "")
                    {
                        string sqlJHJH = @"select top 1 * from pmc_jhjh where so = '" + dt.Rows[i]["销售订单"].ToString() + "' and pc = '" + dt.Rows[i]["汉捷PC"].ToString() + "' order by jq desc";

                        DataTable dtJHJH = DataFactory.Database().FindTableBySql(sqlJHJH);
                        string txts = "";
                        if (DataHelper.IsExistRows(dtJHJH))
                        {
                            for (int k = 0; k < dtJHJH.Rows.Count; k++)
                            {
                                txts += "交期：" + Convert.ToDateTime(dtJHJH.Rows[k]["jq"]).ToString("yyMMdd") + "/数量" + dtJHJH.Rows[k]["sl"] + "</br>";
                            }

                        }

                        if (dt.Rows[i]["MFG时间"].ToString() != "&nbsp;" && dt.Rows[i]["MFG时间"].ToString() != "")
                        {
                            if (DateTime.Now <= Convert.ToDateTime(dt.Rows[i]["MFG时间"]).AddDays(1))
                            {
                                sb.Append("<td style='" + redtdStyle + "'>" + txts + "</br>" + dt.Rows[i]["备注"].ToString() + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>" + txts + "</br>" + dt.Rows[i]["备注"].ToString() + "</td>");
                            }
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + txts + "</br>" + dt.Rows[i]["备注"].ToString() + "</td>");
                        }



                    }
                    else
                    {
                        sb.Append(@"<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());

        }
        public ActionResult GLBJTos(string taskId)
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
            string sql = string.Format(@"  select * from Base_FolwGL where 是否关闭 <>'是' and 类别<>'IAM' and 类别 <>'新能源' and 客户 <>'REL' order by 类别,交期");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                sb.Append("<br/><br/>");
                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>类别</th>");
                sb.Append("<th style='" + thStyle + "'>客户</th>");
                sb.Append("<th style='" + thStyle + "'>项目号</th>");
                sb.Append("<th style='" + thStyle + "'>客户P/N</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷P/C</th>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int sum = i + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    if (dt.Rows[i]["类别"].ToString() != "&nbsp;" && dt.Rows[i]["类别"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["类别"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["项目号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["客户PN"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷PC"].ToString() + "</td>");
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());
        }

        public ActionResult DownloadProductionOrderNumberExcel(string number)
        {
            Dictionary<int[], DataTable> intDic = new Dictionary<int[], DataTable>();
            string sql = string.Format(@" select 类别,客户,销售订单,项目号,客户PN,汉捷PC,数量,交期,材料,生产排序,状态,备注  from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  order by  id desc ,类别 asc ,客户 asc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            string name = "国内外自制订单汇总" + DateTime.Now.ToString("yyyyMMddmmss");
            intDic.Add(new int[] { 1, 0 }, dt);
            //读取本地模板并复制一份到客户端下载路径
            FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\国内订单汇总.xls");
            string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
            string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
            newFileInfo.CopyTo(absoluteFileName, true);
            //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
            DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", null, intDic);
            //使用流向前端响应
            FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
            return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
        }
        public ActionResult DownloadProductionOrderNumberQAD(string id)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            string sql = string.Format(@" select *  from Base_FolwGL where 1=1 and id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            string name = "QAD加工单" + DateTime.Now.ToString("yyyyMMddmmss");
            intDic.Add(new int[] { 1, 2 }, DateTime.Now.ToString("MMddHHmm"));
            intDic.Add(new int[] { 2, 2 }, dt.Rows[0]["汉捷PC"].ToString());
            intDic.Add(new int[] { 3, 2 }, "8020");
            intDic.Add(new int[] { 4, 2 }, (Convert.ToInt32(dt.Rows[0]["数量"]) + 3).ToString());
            string tsql = string.Format(@"select OrdDate from [10.2.50.27].[Qadprod].[dbo].SalesOrdMaster
            where SalesOrd='21110401'");
            DataTable sd = DataFactory.Database().FindTableBySql(tsql);
            if (sd.Rows.Count > 0)
            {
                intDic.Add(new int[] { 5, 2 }, sd.Rows[0]["OrdDate"].ToString());
            }
            else
            {
                intDic.Add(new int[] { 5, 2 }, "");
            }

            intDic.Add(new int[] { 6, 2 }, dt.Rows[0]["交期"].ToString());
            intDic.Add(new int[] { 7, 2 }, dt.Rows[0]["交期"].ToString());
            intDic.Add(new int[] { 8, 2 }, "R");
            intDic.Add(new int[] { 9, 2 }, dt.Rows[0]["销售订单"].ToString());
            //读取本地模板并复制一份到客户端下载路径
            FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\QAD加工单添加模板.xls");
            string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
            string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
            newFileInfo.CopyTo(absoluteFileName, true);
            //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
            DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", intDic, null);
            //使用流向前端响应
            FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
            return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
        }

        public ActionResult EflowIndex()
        {
            return View();
        }

        public ActionResult EflowBind()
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
           
            StringBuilder strTable = new StringBuilder();
            strTable.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            strTable.Append("<tr>");
            strTable.Append("<th style='" + thStyle + "'>序号</th>");
            strTable.Append("<th style='" + thStyle + "'>客户代号</th>");
            strTable.Append("<th style='" + thStyle + "'>汉捷件码</th>");
            strTable.Append("<th style='" + thStyle + "'>文件</th>");
            strTable.Append("</tr>");

            string sql = string.Format(@"select *  from ( SELECT DISTINCT   
INS.InsID,ins.ITEM8 value,ins.Item10 khdh,ins.Item13 bjm, ins.ITEM43 sl,ins.item7 as sqr,ins.ITEM9 as sqrq,           
ins.ITEM8 + '-' + CONVERT(VARCHAR(12), CAST(ins.item9 AS DATE), 101) [text],          
ins.ITEM9,ins.ITEM14, ( select top 1 a.item144 from  流程优先级表 a where ins.ITEM8=a.value and ins.ITEM10=a.khdh and ins.ITEM13= a.bjm ) ITEM144      
FROM    [10.2.50.27].Flowprod.dbo.Task task          INNER JOIN [10.2.50.27].Flowprod.dbo.Task tRoot ON tRoot.TskID = task.RootID                                   
    INNER JOIN [10.2.50.27].Flowprod.dbo.Task_ArtIns art ON art.TskID = task.TskID          
INNER JOIN [10.2.50.27].Flowprod.dbo.ART00291456108776998_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM8 <> ''  
WHERE 1=1  AND DATEDIFF(day,CAST('2017-09-01 00:00:00' AS DATE),DATEADD(S, CAST(tRoot.StartTime AS BIGINT) / 1000 + 8 * 3600, '1970-01-01 00:00:00')) >= 0
AND DATEDIFF(day,DATEADD(S, CAST(tRoot.StartTime AS BIGINT) / 1000 + 8 * 3600, '1970-01-01 00:00:00'),CAST('2022/1/12 16:06:31' AS DATE)) >= 0 ) t where ITEM144 is not null and ITEM144 <> ''   order by ITEM144 asc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                strTable.Append("<tr>");
                int num = j + 1;
                strTable.Append("<td style='" + tdStyle + "'>" + num + "</td>");
                strTable.Append("<td style='" + tdStyle + "'>" + dt.Rows[j]["khdh"].ToString() + "</td>");
                strTable.Append("<td style='" + tdStyle + "'>" + dt.Rows[j]["item14"].ToString() + "</td>");
                string 询单评审 = "";
                string 技术评审 = "";
                string tsql = string.Format(@"select * from  [10.2.50.27].Flowprod.dbo.ART00291456108776998_Ins where InsID='{0}'", dt.Rows[j]["InsID"].ToString());// item.InsID
                DataTable dta = DataFactory.Database().FindTableBySql(tsql);
                bool P件 = false;
                P件 = Convert.ToBoolean(dta.Rows[0]["ITEM73"]);
                string[] text = dta.Rows[0]["ITEM149"].ToString().Replace("		", ",").Split(',');
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i].Contains("询单评审"))
                    {
                        if (text[i].ToString() != "询单评审单")
                        {
                            询单评审 = text[i].ToString();
                        }

                    }
                    if (text[i].Contains("技术评审"))
                    {
                        技术评审 = text[i].ToString().Replace("\n\n", "");
                    }
                }
                if (询单评审 != "")
                {
                    strTable.AppendFormat("<td {0}><a href='http://10.2.50.26:8002/ART00291456108776998/" + dt.Rows[j]["InsID"].ToString() + "ITEM149/" + 询单评审 + "'>下载</a></td>", tdStyle);
                }
                else
                {
                    strTable.AppendFormat("<td {0}>暂无</td>", tdStyle);
                }
                if (技术评审 != "")
                {
                    strTable.AppendFormat("<td {0}><a href='http://10.2.50.26:8002/ART00291456108776998/" + dt.Rows[j]["InsID"].ToString() + "ITEM149/" + 技术评审 + "'>下载</a></td>", tdStyle);
                }
                else
                {
                    strTable.AppendFormat("<td {0}>暂无</td>", tdStyle);
                }
                strTable.Append("</tr>");
            }
            strTable.Append("</table>");
            return Content(new JsonMessage { Success = true, Code = "1", Message = strTable.ToString() }.ToString());
        }
    }
}