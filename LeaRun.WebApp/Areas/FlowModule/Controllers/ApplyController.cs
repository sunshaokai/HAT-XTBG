using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.MobileBLL;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using Microsoft.Office.Interop.Excel;
using NPOI.SS.Formula;
using ServiceStack;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ViewAndShare;
namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    public class ApplyController : PublicController<Flow_Form>
    {
        Flow_FormContentBll formContentBLL = new Flow_FormContentBll();
        Flow_FormContentStepCheckBll stepCheckBLL = new Flow_FormContentStepCheckBll();
        Flow_FormContentStepCheckStateBll stepCheckStateBLL = new Flow_FormContentStepCheckStateBll();
        public override ActionResult Index()
        {
            List<FormContentModel> list = AutoMapperHelper.MapToList<Flow_FormContent,FormContentModel>(DataFactory.Database().FindList<Flow_FormContent>("UserId", ManageProvider.Provider.Current().UserId).Where(u => u.IsDelete.Equals(true)));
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
        public JsonResult GetListByUserId(GridPager pager, string queryStr, string userId)
        {
            userId = userId ?? ManageProvider.Provider.Current().UserId;
            List<Flow_FormContent> list = formContentBLL.GeApplyListByUserId( queryStr, userId);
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
                            FormId = r.FormId,
                            FormLevel = r.FormLevel,
                            CreateTime = r.CreateTime,
                            TimeOut = r.TimeOut,
                            CurrentStep = formContentBLL.GetCurrentFormStep(r),
                            CurrentState = formContentBLL.GetCurrentFormState(r),
                            IsExternal = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).IsExternal,
                            ExternalURL = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).ExternalURL
                        }).ToArray()
            };
            return Json(json);
        }
        public string GetCurrentStep(FormContentModel model)
        {
            string str = "结束";
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId,model.Id);
            for (int i = stepCheckModelList.Count()-1;i>=0;i--)
            {
                if (stepCheckModelList[i].State == 2)
                {
                    str = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckModelList[i].StepId).Name;
                }
            }
            return str;
        }
        #region 详细
        public ActionResult Details(string id,string contentId)
        {
            FormModel flowFormModel = new FormModel();
            Flow_FormContent centent = DataFactory.Database().FindEntity<Flow_FormContent>(contentId);
            string currentStepName = formContentBLL.GetCurrentFormStep(centent);
            Flow_Form formTemp = DataFactory.Database().FindEntity<Flow_Form>(id);
            flowFormModel.Name = formTemp.Name;
            List<Flow_Step> formStepTemp = DataFactory.Database().FindList<Flow_Step>("FormId", id);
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
        #endregion
        public ActionResult Edit(string formId,string id)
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
            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes(formId, id, ManageProvider.Provider.Current().UserId);
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>(id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;
            return View(modelNew);
        }
        public ActionResult EditExternal(string formId, string id)
        {
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(formId);
            //是否已经设置布局获得详细页面
            ViewBag.Html = formModel.ExternalURL.Split(',')[1];
            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes(formId, id, ManageProvider.Provider.Current().UserId);
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>("Id", id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;
            ViewBag.FormId = formId;
            //来自外部，所有情况都需要枚举，每加一个，这里加一句，必须的，与前端相互对应
            if (formModel.ExternalURL.Contains("/External/"))
            {
                modelNew.external = DataFactory.Database().FindEntity<Flow_External>(id);
            }
            else if (formModel.ExternalURL.Contains("/Base_Server/"))
            {
                modelNew.server = DataFactory.Database().FindEntity<Base_Server>(id);
            }
            else if (formModel.ExternalURL.Contains("/OA_SQDKF/"))
            {
                modelNew.oa_sqdkf = DataFactory.Database().FindEntity<OA_SQDKF>(id);
            }
            return View(modelNew);
        }
        public ActionResult EditExternalMobile(string formId, string id,string UserId)
        {
            string userId = UserId ?? ManageProvider.Provider.Current().UserId;
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(formId);
            //是否已经设置布局获得详细页面
            ViewBag.Html = formModel.ExternalURL.Split(',')[2];
            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes(formId, id, userId);
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>("Id", id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;
            ViewBag.FormId = formId;
            //来自外部，所有情况都需要枚举，每加一个，这里加一句，必须的，与前端相互对应
            if (formModel.ExternalURL.Contains("/External/"))
            {
                modelNew.external = DataFactory.Database().FindEntity<Flow_External>(id);
            }
            else if (formModel.ExternalURL.Contains("/Base_Server/"))
            {
                modelNew.server = DataFactory.Database().FindEntity<Base_Server>(id);
            }
            else if (formModel.ExternalURL.Contains("/OA_SQDKF/"))
            {
                modelNew.oa_sqdkf = DataFactory.Database().FindEntity<OA_SQDKF>(id);
            }
            return View(modelNew);
        }
        [HttpPost]
        public JsonResult EditExternal(FormContentModel model)
        {
            //当前的Form模版
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(model.FormId);
            //初始化部分数据
            //model.CustomMember = model.CustomMember.TrimEnd(',');
            //model.Id = CommonHelper.GetGuid;
            model.IsDelete = false;
            model.CreateTime = DateTime.Now;
            model.UserId = ManageProvider.Provider.Current().UserId;
            model.Title = formModel.Name;
            model.TimeOut = DateTime.Now.AddDays(30);
            if (model != null && ModelState.IsValid)
            {
                //内容提交数据库
                if (formContentBLL.Edit(model))
                {
                    try
                    {
                        //将原有数据保存到历史数据表中
                        //DataFactory.Database().ExecuteBySql(new StringBuilder("insert into Flow_FormContentStepCheckHistory select * from Flow_FormContentStepCheck where ContentId='"+model.Id+"'"));
                        //DataFactory.Database().ExecuteBySql(new StringBuilder("insert into Flow_FormContentStepCheckStateHistory select a.* from Flow_FormContentStepCheckState a left join Flow_FormContentStepCheck b on a.StepCheckId=b.Id where b.ContentId='" + model.Id + "'"));
                        DataFactory.Database().ExecuteBySql(new StringBuilder("delete from Flow_FormContentStepCheckState where StepCheckId in (select id from Flow_FormContentStepCheck where ContentId='" + model.Id + "') "));
                        DataFactory.Database().ExecuteBySql(new StringBuilder("delete from Flow_FormContentStepCheck where ContentId='" + model.Id + "'"));
                        List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId", model.FormId).OrderBy(a => a.Sort).ToList();
                        //查询步骤
                        int listCount = stepModelList.Count();
                        bool IsEnd = false;
                        //循环表单的所有步骤
                        for (int i = 0; i < listCount; i++)
                        {
                            string nextStep = "";
                            Flow_Step stepModel = stepModelList[i];
                            //插入步骤审核表
                            Flow_FormContentStepCheck stepCheckModel = new Flow_FormContentStepCheck();
                            stepCheckModel.Id = CommonHelper.GetGuid;
                            stepCheckModel.ContentId = model.Id;
                            stepCheckModel.StepId = stepModel.Id;
                            stepCheckModel.State = (int)FlowStateEnum.Progress;
                            stepCheckModel.StateFlag = false;//true此步骤审核完成
                            stepCheckModel.CreateTime = DateTime.Now;
                            stepCheckModel.IsEnd = IsEnd;
                            stepCheckModel.IsCustom = stepModel.FlowRule == (int)FlowRuleEnum.Customer ? true : false;
                            if (stepCheckBLL.Create(stepCheckModel))//新建步骤成功
                            {
                                InsertChecker(model, i, stepModel, stepCheckModel);
                            }
                            //获得步骤对应的规则
                            List<Flow_StepRule> stepRuleModelList = DataFactory.Database().FindList<Flow_StepRule>("StepId", stepModel.Id);
                            //获取规则判断流转方向
                            foreach (Flow_StepRule stepRuleModel in stepRuleModelList)
                            {
                                //获取需要判断的数值，比如请假天数
                                string val = new FlowHelper().GetFormAttrVal(stepRuleModel.AttrId, formModel, model);
                                //有满足流程结束的条件，判断请假天数是否处于这个规则内
                                if (!JudgeVal(stepRuleModel.AttrId, val, stepRuleModel.Operator, stepRuleModel.Result))
                                {
                                    //插入步骤审核表
                                    Flow_FormContentStepCheck stepCheckModelSon = new Flow_FormContentStepCheck();
                                    stepCheckModelSon.Id = CommonHelper.GetGuid;
                                    stepCheckModelSon.ContentId = model.Id;
                                    stepCheckModelSon.StepId = stepRuleModel.NextStep;
                                    stepCheckModelSon.State = (int)FlowStateEnum.Progress;
                                    stepCheckModelSon.StateFlag = false;//true此步骤审核完成
                                    stepCheckModelSon.CreateTime = DateTime.Now;
                                    stepCheckModelSon.IsEnd = IsEnd;
                                    stepCheckModelSon.IsCustom = stepModel.FlowRule == (int)FlowRuleEnum.Customer ? true : false;
                                    if (stepCheckBLL.Create(stepCheckModelSon))//新建步骤成功
                                    {
                                        InsertChecker(model, i, stepModel, stepCheckModelSon);
                                    }
                                    //如果符合规则，判断是否还有下一步
                                    if (stepRuleModel.NextStep != "0")
                                    {
                                        //跳转后的下一步
                                        for (int j = 0; j < listCount; j++)
                                        {
                                            //看看当前步骤是哪一步
                                            if (stepModelList[j].Id == nextStep)
                                            {
                                                i = j;//跳到分支后的下一步，从这一步开始循环
                                                continue;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        IsEnd = true;
                                        continue;
                                    }
                                }
                            }
                            #region 插入步骤
                            if (IsEnd)//如果是最后一步就无需要下面继续了
                            {
                                break;
                            }
                            #endregion
                        }
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "插入成功" });
                    }
                    catch
                    {
                        //创建失败，删除表单
                        DataFactory.Database().Delete<Flow_FormContent>("Id", model.Id);
                        return Json(new JsonMessage { Success = true, Code = "0", Message = "流程发生异常，请联系管理员" });
                    }
                }
                else
                {
                    return Json(new JsonMessage { Success = true, Code = "0", Message = "操作失败" });
                }
            }
            else
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "插入失败" });
            }
        }
        private void InsertChecker(Flow_FormContent model, int i, Flow_Step stepModel, Flow_FormContentStepCheck stepCheckModel)
        {
            //获得流转规则下的审核人员
            List<string> userIdList = new List<string>();
            if (stepModel.FlowRule == (int)FlowRuleEnum.Customer)
            {
                string[] arrUserList = model.CustomMember.TrimEnd(',').Split(',');
                foreach (string s in arrUserList)
                {
                    userIdList.Add(s);
                }
            }
            else
            {
                userIdList = GetStepCheckMemberList(stepModel.Id, model.Id);
            }
            for (int j = 0; j < userIdList.Count(); j++)
            {
                //只有第一条记录 或者是非自选人才会插入
                if (j == i || !stepCheckModel.IsCustom)
                {
                    //批量建立步骤审核人表
                    Flow_FormContentStepCheckState stepCheckModelState = new Flow_FormContentStepCheckState();
                    stepCheckModelState.Id = CommonHelper.GetGuid;
                    stepCheckModelState.StepCheckId = stepCheckModel.Id;
                    stepCheckModelState.UserId = userIdList[j];
                    stepCheckModelState.CheckFlag = 2;
                    stepCheckModelState.Reamrk = "";
                    stepCheckModelState.TheSeal = "";
                    stepCheckModelState.CreateTime = DateTime.Now;
                    stepCheckStateBLL.Create(stepCheckModelState);
                }
            }
        }
        //获取步骤审核人
        public List<string> GetStepCheckMemberList(string stepId, string formContentId)
        {
            List<string> userModelList = new List<string>();
            Flow_Step model = DataFactory.Database().FindEntity<Flow_Step>("Id", stepId);
            if (model.FlowRule == (int)FlowRuleEnum.Lead)
            {
                string lead = ManageProvider.Provider.Current().Leader;
                string[] array = lead.Split(',');//获得领导，可能有多个领导
                foreach (string str in array)
                {
                    userModelList.Add(str);
                }
            }
            else if (model.FlowRule == (int)FlowRuleEnum.Position)
            {
                string[] array = model.Execution.TrimEnd(',').Split(',');//获得领导，可能有多个领导
                foreach (string str in array)
                {
                    System.Data.DataTable dt = DataFactory.Database().FindTableBySql("select UserId from Base_ObjectUserRelation where Category=3 and ObjectId='" + str + "'");
                    if (DataHelper.IsExistRows(dt))
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            userModelList.Add(dt.Rows[i]["userid"].ToString());
                        }
                    }
                }
            }
            else if (model.FlowRule == (int)FlowRuleEnum.Department)
            {
                GridPager pager = new GridPager()
                {
                    rows = 10000,
                    page = 1,
                    sort = "Id",
                    order = "desc"
                };
                string[] array = model.Execution.TrimEnd(',').Split(',');
                foreach (string str in array)
                {
                    System.Data.DataTable dt = DataFactory.Database().FindTableBySql("select UserId from Base_ObjectUserRelation where Category=1 and ObjectId='" + str + "'");
                    if (DataHelper.IsExistRows(dt))
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            userModelList.Add(dt.Rows[i]["userid"].ToString());
                        }
                    }
                }
            }
            else if (model.FlowRule == (int)FlowRuleEnum.Person)
            {
                string[] array = model.Execution.TrimEnd(',').Split(',');//获得自选人员，可能有多个人员
                foreach (string str in array)
                {
                    userModelList.Add(str);
                }
            }
            else if (model.FlowRule == (int)FlowRuleEnum.Customer)
            {
                string users = DataFactory.Database().FindEntity<Flow_FormContent>("Id", formContentId).CustomMember;
                string[] array = users.TrimEnd(',').Split(',');//获得领导，可能有多个领导
                foreach (string str in array)
                {
                    userModelList.Add(str);
                }
            }
            return userModelList;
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
            sb.AppendFormat("<td>{0}</td></tr>", new FlowHelper().GetInput(attrModel.AttrType, attrModel.Name, no, attrModel.OptionList, false));
            sbJS.Append(attrModel.CheckJS);
            return sb.ToString();
        }
    }
}
