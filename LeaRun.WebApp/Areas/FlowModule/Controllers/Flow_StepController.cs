using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    /// <summary>
    /// Flow_Step[Flow_Step]控制器
    /// </summary>
    public class Flow_StepController : PublicController<Flow_Step>
    {
        #region 设计步骤
        Flow_StepBll stepBll = new Flow_StepBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GetList(string FormId, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                System.Data.DataTable ListData = stepBll.GetList(FormId, ref jqgridparam);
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
        public virtual ActionResult SubmitFormTX(Flow_Step entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                Flow_Step Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                if (Oldentity.Id != "" && Oldentity.Id != null)
                {
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Id = KeyValue;
                    if (entity.RejectStep == null)
                    {
                        entity.RejectStep = "1";
                    }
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
        #endregion

        public ActionResult FormNew(string FormId)
        {
            List<Flow_Step> stepList = DataFactory.Database().FindListBySql<Flow_Step>(string.Format(@"select * from Flow_Step where FormId='{0}'
and Sort < (select Sort from Flow_Step where Id='{1}' and  FormId='{0}')
order by Sort", FormId, Request.Params["KeyValue"].ToString()));
            ViewBag.StepList = stepList;
            return View("Form");
        }
        #region 设计布局
        public ActionResult FormLayout(string FormId)
        {
            if (string.IsNullOrEmpty(FormId))
            {
                return View();
            }
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(FormId);
            //是否已经设置布局
            if (!string.IsNullOrEmpty(formModel.HtmlForm))
            {
                ViewBag.Html = formModel.HtmlForm;
            }
            else
            {
                ViewBag.Html = ExceHtmlJs(FormId);
            }
            ViewBag.FormId = FormId;
            return View();
        }
        private string ExceHtmlJs(string FormId)
        {
            //定义一个sb为生成HTML表单
            StringBuilder sbHtml = new StringBuilder();
            StringBuilder sbJS = new StringBuilder();
            sbJS.Append("<script type='text/javascript'>function CheckForm(){");
            Flow_Form model = DataFactory.Database().FindEntity<Flow_Form>(FormId);
            #region 判断流程是否有字段,有就生成HTML表单
            Type formType = model.GetType();
            //查找名称为"A-Z"的属性
            string[] arrStr = { "AttrA", "AttrB", "AttrC", "AttrD", "AttrE", "AttrF", "AttrG", "AttrH", "AttrI", "AttrJ", "AttrK"
                                  , "AttrL", "AttrM", "AttrN", "AttrO", "AttrP", "AttrQ", "AttrR", "AttrS", "AttrT", "AttrU"
                                  , "AttrV", "AttrW", "AttrX", "AttrY", "AttrZ"};
            sbHtml.AppendFormat("<div class='easyui-draggable' data-option='onDrag:onDrag'><table class='inputtable'><tr><td style='text-align:center'>{0}</td></tr></table></div>", model.Name);
            foreach (string str in arrStr)
            {
                object o = formType.GetProperty(str).GetValue(model, null);
                if (o != null)
                {
                    //查找model类的Class对象的"str"属性的值
                    sbHtml.Append(GetHtml(o.ToString(), str, ref sbJS));
                }
            }
            #endregion
            sbJS.Append("return true}</script>");
            return sbHtml.ToString() + sbJS.ToString();
        }
        private string GetHtml(string id, string no, ref StringBuilder sbJS)
        {
            StringBuilder sb = new StringBuilder();
            Flow_FormAttr attrModel = DataFactory.Database().FindEntity<Flow_FormAttr>(id);
            sb.AppendFormat("<div class='easyui-draggable' data-option='onDrag:onDrag'><table class='inputtable'><tr><td style='vertical-align:middle' class='inputtitle'>{0}</td>", attrModel.Title);
            //获取指定类型的HTML表单
            sb.AppendFormat("<td class='inputcontent'>{0}</td></tr></table></div>", new FlowHelper().GetInput(attrModel.AttrType, attrModel.Name, no, attrModel.OptionList, false));
            sbJS.Append(attrModel.CheckJS);
            return sb.ToString();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SaveLayout(string html, string FormId)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            Flow_Form entity = DataFactory.Database().FindEntity<Flow_Form>(FormId);
            entity.HtmlForm = html;
            int IsOk = database.Update(entity, isOpenTrans);
            database.Commit();
            return Content(new JsonMessage { Success = true, Code = "1", Message = "更新成功" }.ToString());
        }
        public ActionResult Details(string FormId)
        {
            FormModel flowFormModel = new FormModel();

            Flow_Form formTemp = DataFactory.Database().FindEntity<Flow_Form>(FormId);
            flowFormModel.Name = formTemp.Name;

            List<Flow_Step> formStepTemp = DataFactory.Database().FindList<Flow_Step>("FormId", FormId);

            List<FormStepModel> stepTemp = new List<FormStepModel>();
            for (int i = 0; i < formStepTemp.Count; i++)//获取步骤下面的步骤规则
            {
                FormStepModel step = new FormStepModel();
                step.Name = formStepTemp[i].Name;
                step.FlowRule = formStepTemp[i].FlowRule;
                step.Id = formStepTemp[i].Id;
                step.Execution = formStepTemp[i].Execution;

                List<FormStepRuleModel> ruleList = new List<FormStepRuleModel>();
               
                List<Flow_StepRule> rule = DataFactory.Database().FindList<Flow_StepRule>("StepId", formStepTemp[i].Id);

                for (int j = 0; j < rule.Count; j++)
                {
                    FormStepRuleModel fsrm = new FormStepRuleModel();
                    fsrm.AttrId = rule[j].AttrId;
                    fsrm.StepId = rule[j].StepId;
                    fsrm.Operator = rule[j].Operator;
                    fsrm.Result = rule[j].Result;
                    fsrm.NextStep = rule[j].NextStep;
                    Flow_FormAttr attrTemp = DataFactory.Database().FindEntityByWhere<Flow_FormAttr>(" and Id='" + rule[j].AttrId + "'");
                    fsrm.AttrName = attrTemp.Title;
                    Flow_Step stepTempNew = DataFactory.Database().FindEntityByWhere<Flow_Step>(" and Id='" + rule[j].NextStep + "'");

                    fsrm.NextStepName = stepTempNew.Name;
                    ruleList.Add(fsrm);
                }

                step.stepRuleList = ruleList;
                stepTemp.Add(step);
            }
            flowFormModel.stepList = stepTemp;
            ViewBag.flowFormModel = flowFormModel;
            return View();
        }
        #endregion
    }
}