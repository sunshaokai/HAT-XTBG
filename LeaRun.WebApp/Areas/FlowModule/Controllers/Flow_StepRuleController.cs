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
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    /// <summary>
    /// Flow_StepRule[Flow_StepRule]控制器
    /// </summary>
    public class Flow_StepRuleController : PublicController<Flow_StepRule>
    {
        Flow_StepRuleBll stepRuleBll = new Flow_StepRuleBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string StepId, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = stepRuleBll.GridPageListJson(StepId, ref jqgridparam);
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

        public ActionResult FormNew(string KeyValue)
        {
            Flow_Form model = DataFactory.Database().FindEntity<Flow_Form>(KeyValue);
            //得到已经选择的字段
            StringBuilder sb = new StringBuilder();
            //获得对象的类型，model
            Type formType = model.GetType();
            //查找名称为"A-Z"的属性
            string[] arrStr = { "AttrA", "AttrB", "AttrC", "AttrD", "AttrE", "AttrF", "AttrG", "AttrH", "AttrI", "AttrJ", "AttrK"
                                  , "AttrL", "AttrM", "AttrN", "AttrO", "AttrP", "AttrQ", "AttrR", "AttrS", "AttrT", "AttrU"
                                  , "AttrV", "AttrW", "AttrX", "AttrY", "AttrZ"};
            List<Flow_FormAttr> li = new List<Flow_FormAttr>();
            foreach (string str in arrStr)
            {
                object o = formType.GetProperty(str).GetValue(model, null);
                if (o != null)
                {
                    Flow_FormAttr attr = DataFactory.Database().FindEntity<Flow_FormAttr>(o.ToString());
                    li.Add(attr);
                }
            }
            ViewBag.AttrList = li;

            List<Flow_Step> stepList = DataFactory.Database().FindList<Flow_Step>(" and FormId = '"+ model.Id + "'");
            ViewBag.StepList = stepList;
            return View(model);
        }

        public ActionResult FormNewTX(string FormId)
        {
            Flow_Form model = DataFactory.Database().FindEntity<Flow_Form>(FormId);
            //得到已经选择的字段
            StringBuilder sb = new StringBuilder();
            //获得对象的类型，model
            Type formType = model.GetType();
            //查找名称为"A-Z"的属性
            string[] arrStr = { "AttrA", "AttrB", "AttrC", "AttrD", "AttrE", "AttrF", "AttrG", "AttrH", "AttrI", "AttrJ", "AttrK"
                                  , "AttrL", "AttrM", "AttrN", "AttrO", "AttrP", "AttrQ", "AttrR", "AttrS", "AttrT", "AttrU"
                                  , "AttrV", "AttrW", "AttrX", "AttrY", "AttrZ"};
            List<Flow_FormAttr> li = new List<Flow_FormAttr>();
            foreach (string str in arrStr)
            {
                object o = formType.GetProperty(str).GetValue(model, null);
                if (o != null)
                {
                    Flow_FormAttr attr = DataFactory.Database().FindEntity<Flow_FormAttr>(o.ToString());
                    li.Add(attr);
                }
            }
            ViewBag.AttrList = li;

            List<Flow_Step> stepList = DataFactory.Database().FindList<Flow_Step>(" and FormId = '" + model.Id + "'");
            ViewBag.StepList = stepList;
            return View(model);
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
        public virtual ActionResult SubmitFormTX(Flow_StepRule entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string CreateId = "";
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                Flow_StepRule Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                if (Oldentity.Id != "" && Oldentity.Id != null)
                {
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Id = KeyValue;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message, CreateId = KeyValue }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}