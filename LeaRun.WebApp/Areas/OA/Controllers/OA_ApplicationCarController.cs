using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// 用车申请控制器
    /// </summary>
    public class OA_ApplicationCarController : PublicController<OA_ApplicationCar>
    {
        OA_ApplicationCarBll mOA_ApplicationCarBll = new OA_ApplicationCarBll();
       
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult ApplicationCarIndex(string id)
        {
            ViewBag.FlowID = id;
            return View("Index");
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GridPageListJson(string keywords, string FlowID, string StartTime, string EndTime, string SelType, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mOA_ApplicationCarBll.GetPageList(keywords, FlowID, StartTime, EndTime, SelType, ref jqgridparam);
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
        public ActionResult GridPageListJsonNoSel(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mOA_ApplicationCarBll.GridPageListJsonNoSel(keywords, ref jqgridparam);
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
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult SetApplicationCarForm(string KeyValue)
        {
            OA_ApplicationCar oA_ApplicationCar = DataFactory.Database().FindEntity<OA_ApplicationCar>(KeyValue);
            if (oA_ApplicationCar == null)
            {
                return Content("");
            }
            Base_User base_User = DataFactory.Database().FindEntity<Base_User>(oA_ApplicationCar.CreateUserId);
            Base_Company base_Company = DataFactory.Database().FindEntity<Base_Company>(oA_ApplicationCar.CompanyId);
            Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(oA_ApplicationCar.DepartmentId);
            string strJson = oA_ApplicationCar.ToJson();
            //创建人
            strJson = strJson.Insert(1, "\"createusername\":\"" + base_User.RealName + "\",");
            //公司
            strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_Company.FullName + "\",");
            strJson = strJson.Insert(1, "\"CompanyId\":\"" + base_Company.CompanyId + "\",");
            //部门
            strJson = strJson.Insert(1, "\"departmentname\":\"" + base_Department.FullName + "\",");
            return Content(strJson);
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
        public virtual ActionResult SubmitFormNew(OA_ApplicationCar entity, string KeyValue)
        {
            try
            {
                string key = "";
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_ApplicationCar Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    OA_ApplicationCar newEntity = repositoryfactory.Repository().FindEntity("CreateDate", entity.CreateDate);
                    key = newEntity.AcId;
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
         
        public ActionResult WcIndex(string id)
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
