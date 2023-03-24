using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_CostManager[费用管理]控制器
    /// </summary>
    public class OA_CostManagerController : PublicController<OA_CostManager>
    {
        private OA_CostManagerBll oa_CostManagerBll = new OA_CostManagerBll();

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult CostManagerIndex(string id)
        {
            ViewBag.FlowID = id;
            return View("Index");
        }

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult IndexSelect(string id)
        {
            ViewBag.FlowID = id;
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult IndexTotal(string id)
        {
            ViewBag.FlowID = id;
            return View();
        }

        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult FormCost()
        {
            ViewBag.UserName = ManageProvider.Provider.Current().UserName;
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            return View("Form");
        }

        /// <summary>
        /// (保存并发起)提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(OA_CostManager entity, string KeyValue)
        {
            try
            {
                string key = "";
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_CostManager Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    OA_CostManager newEntity = repositoryfactory.Repository().FindEntity("CreateDate", entity.CreateDate);
                    key = newEntity.CostId;
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = key, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SetFormNew(string KeyValue)
        {
            OA_CostManager entity = repositoryfactory.Repository().FindEntity(KeyValue);
            if (entity == null)
            {
                return Content("");
            }
            OA_AutomobileArchives oA_AutomobileArchives = DataFactory.Database().FindEntity<OA_AutomobileArchives>(entity.LicensePlateNum);
            Base_DataDictionaryDetail dd = DataFactory.Database().FindEntityByWhere<Base_DataDictionaryDetail>("  and code='" + entity.CostName + "'");
           
            string strJson = entity.ToJson();
            strJson = strJson.Insert(1, "\"LicensePlateNumName\":\"" + oA_AutomobileArchives.LicensePlateNum + "\",");

            strJson = strJson.Insert(1, "\"CostNameNew\":\"" + dd.FullName + "\",");

            return Content(strJson);
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonNew(string keywords, string FlowID, string StartTime, string EndTime, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_CostManagerBll.GetPageList(keywords, FlowID, StartTime, EndTime, ParameterJson, ref jqgridparam);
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
        public ActionResult GridPageJsonNewSelect(string fymc, string userid, string FlowID, string StartTime, string EndTime, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_CostManagerBll.GetPageListSelect(fymc, userid, FlowID, StartTime, EndTime, ParameterJson, ref jqgridparam);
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
        public ActionResult GridTotalData(string FlowID, string StartTime, string EndTime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_CostManagerBll.GetTotalData(FlowID, StartTime, EndTime, ref jqgridparam);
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
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult CarListSelect()
        {
            return View();
        }

        public ActionResult SpIndex(string id)
        {

            ViewBag.flowNo = id;
            //System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
            //DataRow[] drs = dt_task.Select("No='" + id + "'");
            //if (drs.Length > 0) ViewBag.IsFlow = true;
            ViewBag.IsFlow = false;
            //if (ViewBag.IsFlow == true)
            //{
                ViewBag.No = id;
                //ViewBag.Name = drs[0]["Name"];


            //}
            return View();
        }
    }
}