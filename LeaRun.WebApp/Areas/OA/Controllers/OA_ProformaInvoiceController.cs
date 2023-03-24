using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ProformaInvoice[OA_ProformaInvoice]控制器
    /// </summary>
    public class OA_ProformaInvoiceController : PublicController<OA_ProformaInvoice>
    {
        private static List<OA_ProformaInvoice> dataList = new List<OA_ProformaInvoice>();
        public ActionResult SetRowData(string opi, JqGridParam jqgridparam)
        {
            dataList = opi.JonsToList<OA_ProformaInvoice>();
            
            var JsonData = new
            {
                records = 1
            };

            return Content(JsonData.ToJson());
        }
        public ActionResult OverForm(string KeyValue)
        {
            OA_ProformaInvoice opi = dataList[0];
            opi.InvoiceDate = DateTimeHelper.Now;
            OA_SalesFXForm mainEntity = DataFactory.Database().FindEntityByWhere<OA_SalesFXForm>(" and FhDh='"+opi.InvoiceNo+"'");
            List<OA_SalesFXFormDetail> sonEntityList = DataFactory.Database().FindListBySql<OA_SalesFXFormDetail>("select * from OA_SalesFXFormDetail where Salesid='"+mainEntity.id+"'");
            for (int i = 0; i < sonEntityList.Count; i++)
            {
                opi.CustomerPoNo += sonEntityList[i].REFPo + ",";
                opi.ContractNo += sonEntityList[i].SalesOrd + ",";
            }
            opi.CustomerPoNo = opi.CustomerPoNo.TrimEnd(',');
            opi.ContractNo = opi.ContractNo.TrimEnd(',');

            ViewBag.OA_ProformaInvoice = opi;
            return View("Form");
        }

        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(OA_ProformaInvoice entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_ProformaInvoice Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    OA_SalesFXForm mainEntity = DataFactory.Database().FindEntityByWhere<OA_SalesFXForm>(" and FhDh='" + entity.InvoiceNo + "'");
                    mainEntity.ProformaInvoiceId = mainEntity.id;
                    DataFactory.Database().Update(mainEntity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}