using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using Newtonsoft.Json.Linq;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_FirstSubject[OA_FirstSubject]控制器
    /// </summary>
    public class MFG_SBCZController : PublicController<MFG_SBCZ>
    {
        MFG_SBCZBll bll = new MFG_SBCZBll();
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
        public ActionResult SetFormTo(string KeyValue)
        {
            PMC_最大产量表 entity = DataFactory.Database().FindEntity<PMC_最大产量表>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }

        public ActionResult UpdaForm()
        {
            return View();
        }
        public ActionResult DeleDJ(string KeyValue)
        {
            string sql = string.Format(@"delete from PMC_最大产量表 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：已删除!" }.ToString());
        }
        public ActionResult MSCCZJT()
        {
            return View();
        }

        public ActionResult FormTo()
        {
            return View();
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
        public virtual ActionResult SubmitFormTo(PMC_最大产量表 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_最大产量表 Oldentity = DataFactory.Database().FindEntity<PMC_最大产量表>(KeyValue);
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update<PMC_最大产量表>(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert<PMC_最大产量表>(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}