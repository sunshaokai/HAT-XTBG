using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_CPSJGL[产品件码升级表]控制器
    /// </summary>
    public class OA_CPSJGLController : PublicController<OA_CPSJGL>
    {
        OA_CPSJGLBll bll = new OA_CPSJGLBll();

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

        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(OA_CPSJGL entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_CPSJGL Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                if (entity.State == "启用")
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("update T_Pmc_Pur set itemnum='{0}' where SaleOrd='{1}' and line={2} and Marks=1 and PItemNum=''", entity.NewPartcode, entity.So, entity.Line);
                    sb.AppendFormat("update T_Pmc_Pur set PItemNum = '{0}' where SaleOrd = '{1}' and line = {2} and Marks = 1 and PItemNum='{0}'", entity.NewPartcode, entity.So, entity.Line);
                    sb.AppendFormat("UPDATE T_QAD_SalesOrdDetail SET ItemNum='{0}' WHERE SalesOrd='{1}' and line={2}",entity.NewPartcode, entity.So, entity.Line);
                    sb.AppendFormat("UPDATE QADProd.dbo.SalesOrdDetail SET ItemNum='{0}' WHERE SalesOrd='{1}' and line={2}", entity.NewPartcode, entity.So, entity.Line);
                    sb.AppendFormat("UPDATE T_SaleOrderDetail SET HAT_Code='{0}' WHERE FormId IN (SELECT ID FROM T_SaleOrderForm WHERE OrderNo='{1}')", entity.NewPartcode,entity.So);
                    sb.AppendFormat("update  T_QAD_ProductStructureMaster set ParentItem='{0}' where SaleOrd='{1}'",entity.NewPartcode,entity.So);
                    sb.AppendFormat("update  T_Pmc_Me set ItemNum='{0}' where SaleOrd='{1}'",entity.NewPartcode,entity.So);
                    DataFactory.Database("MYOA_SqlServer").ExecuteBySql(sb);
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