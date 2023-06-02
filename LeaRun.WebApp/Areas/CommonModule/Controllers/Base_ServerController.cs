using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.CommonModule.Models;
using LeaRun.WebApp.Areas.FlowModule.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// Base_Server[服务器数据]控制器
    /// </summary>
    public class Base_ServerController : PublicController<Base_Server>
    {
        Base_ServerBll base_serverbll = new Base_ServerBll();
        //public override ActionResult Form()
        //{
        //    Flow_Form formModel = DataFactory.Database().FindEntityBySql<Flow_Form>(string.Format("select * from Flow_Form where OrdName='{0}'", "Base_Server"));
        //    ViewBag.FormId = formModel.Id;
        //    if (Request.Params["KeyValue"] == null)
        //    {
        //        return View(new Base_Server());
        //    }
        //    else
        //    {
        //        return View(DataFactory.Database().FindEntity<Base_Server>(Request.Params["KeyValue"]));
        //    }
        //}
        /// <summary>
        /// 明细视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult DetailNew()
        {
            return View(DataFactory.Database().FindEntity<Base_Server>(Request.Params["KeyValue"]));
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult SetFormNew(string KeyValue)
        {
            Base_Server entity = repositoryfactory.Repository().FindEntity(KeyValue);
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = base_serverbll.GetPageList(keywords, ref jqgridparam);
              
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        Flow_FormContentBll formContentBLL = new Flow_FormContentBll();
        public ActionResult GetCurrentState(string id){
            List<Flow_FormContent> list = DataFactory.Database().FindListBySql<Flow_FormContent>(string.Format("select * from Flow_FormContent where id='{0}'",id));
            var json = new
            {
                rows = (from r in list
                        select new FormContentModel()
                        {
                            Id = r.Id,
                            OrdNo = r.OrdNo,
                            Title = r.Title,
                            UserId = r.UserId,
                            UserName = DataFactory.Database().FindEntity<Base_User>("UserId", r.UserId).RealName,
                            FormId = r.FormId,
                            FormLevel = r.FormLevel,
                            CreateTime = r.CreateTime,
                            TimeOut = r.TimeOut,
                            CurrentStep = formContentBLL.GetCurrentFormStep(r),
                            CurrentStepUserId = formContentBLL.GetCurrentFormStepUserId(r),
                            CurrentState = formContentBLL.GetCurrentFormState(r)
                        }).ToArray()

            };
            return Json(json);
        }

    }
}