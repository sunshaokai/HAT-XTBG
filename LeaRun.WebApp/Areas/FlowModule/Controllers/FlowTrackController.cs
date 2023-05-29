using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using ServiceStack;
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
using ViewAndShare;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    public class FlowTrackController : PublicController<Flow_Form>
    {
        Flow_FormContentBll formContentBLL = new Flow_FormContentBll();
        Flow_FormContentStepCheckBll stepCheckBLL = new Flow_FormContentStepCheckBll();
        Flow_FormContentStepCheckStateBll stepCheckStateBLL = new Flow_FormContentStepCheckStateBll();
        public override ActionResult Index()
        {
            List<FormContentModel> list = AutoMapperHelper.MapToList<Flow_FormContent, FormContentModel>(DataFactory.Database().FindList<Flow_FormContent>("IsDelete", "1"));
            foreach (var model in list)
            {
                List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId, model.Id);
                model.CurrentState = formContentBLL.GetCurrentFormState(model);
            }
            FlowStateCountModel stateModel = new FlowStateCountModel();
            stateModel.requestCount = list.Count();
            stateModel.passCount = list.Where(a => a.CurrentState == (int)FlowStateEnum.Pass).Count();
            stateModel.rejectCount = list.Where(a => a.CurrentState == (int)FlowStateEnum.Reject).Count();
            stateModel.processCount = list.Where(a => a.CurrentState == (int)FlowStateEnum.Progress).Count();
            stateModel.closedCount = list.Where(a => a.TimeOut < DateTime.Now).Count();
            return View(stateModel);
        }
        [HttpPost]
        public JsonResult GetList(GridPager pager, string queryStr)
        {
            List<Flow_FormContent> list = DataFactory.Database().FindList<Flow_FormContent>("IsDelete","1");
            var json = new
            {
                total = pager.totalRows,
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
                            CurrentStepStateId = formContentBLL.GetCurrentFormStepStateId(r),
                            CurrentStepUserId = formContentBLL.GetCurrentFormStepUserId(r),
                            CurrentState = formContentBLL.GetCurrentFormState(r),
                            IsExternal = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).IsExternal,
                            ExternalURL = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).ExternalURL

                        }).ToArray()

            };
            return Json(json);
        }
        public ActionResult IndexDelete()
        {
            List<FormContentModel> list = AutoMapperHelper.MapToList<Flow_FormContent, FormContentModel>(DataFactory.Database().FindList<Flow_FormContent>("IsDelete", "0"));
            foreach (var model in list)
            {
                List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId, model.Id);
                model.CurrentState = formContentBLL.GetCurrentFormState(model);
            }
            FlowStateCountModel stateModel = new FlowStateCountModel();
            stateModel.requestCount = list.Count();
            stateModel.passCount = list.Where(a => a.CurrentState == (int)FlowStateEnum.Pass).Count();
            stateModel.rejectCount = list.Where(a => a.CurrentState == (int)FlowStateEnum.Reject).Count();
            stateModel.processCount = list.Where(a => a.CurrentState == (int)FlowStateEnum.Progress).Count();
            stateModel.closedCount = list.Where(a => a.TimeOut < DateTime.Now).Count();
            return View(stateModel);
        }
        [HttpPost]
        public JsonResult GetListDelete(GridPager pager, string queryStr)
        {
            List<Flow_FormContent> list = DataFactory.Database().FindList<Flow_FormContent>("IsDelete", "0");
            var json = new
            {
                total = pager.totalRows,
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
                            CurrentStepStateId = formContentBLL.GetCurrentFormStepStateId(r),
                            CurrentStepUserId = formContentBLL.GetCurrentFormStepUserId(r),
                            CurrentState = formContentBLL.GetCurrentFormState(r),
                            IsExternal = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).IsExternal,
                            ExternalURL = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).ExternalURL

                        }).ToArray()

            };
            return Json(json);
        }
        /// <summary>
        /// 转发
        /// </summary>
        /// <returns></returns>
        public ActionResult UserSelect()
        {
            return View();
        }
        public ActionResult SetCurrentStepStateUserId(string CurrentStepStateId,string UserId)
        {
            Flow_FormContentStepCheckState entity = DataFactory.Database().FindEntity<Flow_FormContentStepCheckState>("Id", CurrentStepStateId);
            entity.UserId = UserId;
            int IsOk = DataFactory.Database().Update(entity);
            return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "转发成功" }.ToString());
        }
        public string GetCurrentStep(FormContentModel model)
        {
            string str = "结束";
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId, model.Id);
            for (int i = stepCheckModelList.Count() - 1; i >= 0; i--)
            {
                if (stepCheckModelList[i].State == 2)
                {
                    str = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckModelList[i].StepId).Name; 
                }
            }
            return str;
        }

        #region 详细
        public ActionResult Details(string id, string contentId)
        {
            FormModel flowFormModel = new FormModel();
            Flow_FormContent centent = DataFactory.Database().FindEntity<Flow_FormContent>(contentId);
            string currentStepName = formContentBLL.GetCurrentFormStep(centent);

            Flow_Form formTemp = DataFactory.Database().FindEntity<Flow_Form>(id);
            flowFormModel.Name = formTemp.Name;

            List<Flow_Step> formStepTemp = DataFactory.Database().FindList<Flow_Step>("FormId", id).OrderBy(a => a.Sort).ToList();

            List<FormStepModel> stepTemp = new List<FormStepModel>();
            for (int i = 0; i < formStepTemp.Count; i++)//获取步骤下面的步骤规则
            {
                FormStepModel step = new FormStepModel();
                if (formStepTemp[i].Name == currentStepName)
                {
                    formStepTemp[i].Name = "<span class='label label-green'>" + currentStepName + "</span>";
                }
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
            return View(flowFormModel);
        }
        //获取步骤下面的规则
        private List<Flow_StepRule> GetStepRuleListByStepId(string stepId)
        {
            List<Flow_StepRule> list = DataFactory.Database().FindList<Flow_StepRule>("StepId", stepId); 
            return list;
        }

        public ActionResult DetailNew(string contentId)
        {
            Flow_FormContent content = DataFactory.Database().FindEntity<Flow_FormContent>(contentId);
            List<Flow_FormContentStepCheck> formStepTemp = DataFactory.Database().FindList<Flow_FormContentStepCheck>("ContentId", content.Id);
            return View(formStepTemp);
        }

        #endregion

        public ActionResult Edit(string formId, string id)
        {
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(formId); 
            //是否已经设置布局
            if (!string.IsNullOrEmpty(formModel.HtmlForm))
            {
                ViewBag.Html = formModel.HtmlForm;
            }
            else
            {
                ViewBag.Html = ExceHtmlJs(formId);
            }
            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes( formId, id, ManageProvider.Provider.Current().UserId);
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>(id);
            return View(model);
        }

        //根据设定公文，生成表单及控制条件
        private string ExceHtmlJs(string id)
        {
            //定义一个sb为生成HTML表单
            StringBuilder sbHtml = new StringBuilder();
            StringBuilder sbJS = new StringBuilder();
            sbJS.Append("<script type='text/javascript'>function CheckForm(){");
            Flow_Form model = DataFactory.Database().FindEntity<Flow_Form>(id);
            #region 判断流程是否有字段,有就生成HTML表单
            Type formType = model.GetType();
            //查找名称为"A-Z"的属性
            string[] arrStr = { "AttrA", "AttrB", "AttrC", "AttrD", "AttrE", "AttrF", "AttrG", "AttrH", "AttrI", "AttrJ", "AttrK"
                                  , "AttrL", "AttrM", "AttrN", "AttrO", "AttrP", "AttrQ", "AttrR", "AttrS", "AttrT", "AttrU"
                                  , "AttrV", "AttrW", "AttrX", "AttrY", "AttrZ"};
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
            ViewBag.HtmlJS = sbJS.ToString();
            return sbHtml.ToString();
        }

        //对比
        private bool JudgeVal(string attrId, string rVal, string cVal, string lVal)
        {
            string attrType = DataFactory.Database().FindEntity<Flow_FormAttr>("Id", attrId).AttrType;
            return new FlowHelper().Judge(attrType, rVal, cVal, lVal);
        }

        //获取指定名称的HTML表单
        private string GetHtml(string id, string no, ref StringBuilder sbJS)
        {
            StringBuilder sb = new StringBuilder();
            Flow_FormAttr attrModel = DataFactory.Database().FindEntity<Flow_FormAttr>("Id", id);
            sb.AppendFormat("<tr><td style='width:100px; text-align:right;'>{0} :</td>", attrModel.Title);
            //获取指定类型的HTML表单
            sb.AppendFormat("<td>{0}</td></tr>", new FlowHelper().GetInput(attrModel.AttrType, attrModel.Name, no, attrModel.OptionList,false));
            sbJS.Append(attrModel.CheckJS);
            return sb.ToString();
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteFlowContent(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;

                string KeyField = DatabaseCommon.GetKeyField<Flow_FormContent>().ToString();
                Flow_FormContent entity = new Flow_FormContent();
                Type type = entity.GetType();
                Hashtable ht_DeleteMark = new Hashtable();
                ht_DeleteMark[KeyField] = KeyValue;
                ht_DeleteMark["IsDelete"] = 0;
                IsOk = repositoryfactory.Repository().Update(type.Name, ht_DeleteMark, KeyField);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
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

        /// <summary>
        /// 恢复数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult RestoreFlowContent(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "恢复失败。";
                int IsOk = 0;

                string KeyField = DatabaseCommon.GetKeyField<Flow_FormContent>().ToString();
                Flow_FormContent entity = new Flow_FormContent();
                Type type = entity.GetType();
                Hashtable ht_DeleteMark = new Hashtable();
                ht_DeleteMark[KeyField] = KeyValue;
                ht_DeleteMark["IsDelete"] = 1;
                IsOk = repositoryfactory.Repository().Update(type.Name, ht_DeleteMark, KeyField);
                if (IsOk > 0)
                {
                    Message = "恢复成功。";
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

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteFlowTrueContent(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                string sql = string.Format(@"delete from Flow_FormContentStepCheckStateHistory where StepCheckId in (select id from Flow_FormContentStepCheck where ContentId='{0}')
delete from Flow_FormContentStepCheckHistory where ContentId='{0}'
delete from Flow_FormContentStepCheckState where StepCheckId in (select id from Flow_FormContentStepCheck where ContentId='{0}')
delete from Flow_FormContentStepCheck where ContentId='{0}'
delete from Flow_FormContent where id='{0}'", KeyValue);
                IsOk = DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
               
                if (IsOk > 0)
                {
                    Message = "删除成功。";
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

    }
}