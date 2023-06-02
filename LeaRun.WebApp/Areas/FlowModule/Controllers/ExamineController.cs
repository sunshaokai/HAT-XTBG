using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.MobileBLL;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Interop.Excel;
using NPOI.SS.Formula;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ViewAndShare;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    public class ExamineController : PublicController<Flow_Form>
    {
        Flow_FormContentBll formContentBLL = new Flow_FormContentBll();
        public override ActionResult Index()
        {
            List<FormContentModel> list = AutoMapperHelper.MapToList<Flow_FormContent, FormContentModel>(DataFactory.Database().FindList<Flow_FormContent>("UserId", ManageProvider.Provider.Current().UserId).Where(u => u.IsDelete.Equals(true)));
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
        public JsonResult GetListByUserId(GridPager pager, string queryStr)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            List<Flow_FormContent> list = formContentBLL.GeExaminetListByUserId(queryStr, userId);

            var query = (from r in list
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
                             CurrentAngetUserId = formContentBLL.GetCurrentFormAngetUserId(r, userId),
                             CurrentState = formContentBLL.GetCurrentFormState(r),
                             IsExternal = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).IsExternal,
                             ExternalURL = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).ExternalURL
                         });

            var json = new
            {
                total = pager.totalRows,
                rows = query.Where(u => (u.CurrentStepUserId.Contains(userId)) || u.CurrentAngetUserId.Contains(userId)).ToArray()
            };
            return Json(json);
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
        #endregion

        public ActionResult Edit(string formId, string id)
        {
            //获得当前步骤ID
            string currentStepId = formContentBLL.GetCurrentStepCheckId(formId, id);
            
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
            //获取可审核步骤的人
            List<Flow_FormContentStepCheckState> stepCheckStateModel = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", currentStepId); 
            //决定是否显示审核框
            string currentUser = ManageProvider.Provider.Current().UserId;
            if (stepCheckStateModel.Where(a => a.UserId == currentUser).Count() == 0)
            {
                ViewBag.StepCheckId = "";
            }
            else
            {
                ViewBag.StepCheckId = currentStepId;
            }


            ViewBag.IsCustomMember = false;

            if(!string.IsNullOrEmpty(currentStepId))
            { 
                List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(formId,id);
                int j = 0;//下一个步骤
                for (int i = 0; i < stepCheckModelList.Count(); i++)
                {
                    if (currentStepId == stepCheckModelList[i].Id)
                    {
                        j = i;
                    }
                }
                //获得下个步骤
                if (j + 1 < stepCheckModelList.Count())
                { 
                    //查询第二步是否是自选
                    Flow_FormContentStepCheck stepModel = stepCheckModelList[j + 1];
                    if (stepModel.IsCustom)
                    {
                        ViewBag.IsCustomMember = true;
                    }
                }
            }
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>("Id",id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;

            return View(modelNew);
        }

        public ActionResult EditMobile(string formId, string id, string userId)
        {
            ViewBag.UserId = userId;
            //获得当前步骤ID
            string currentStepId = formContentBLL.GetCurrentStepCheckId(formId, id);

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
            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes(formId, id, userId);
            //获取可审核步骤的人
            List<Flow_FormContentStepCheckState> stepCheckStateModel = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", currentStepId);
            //决定是否显示审核框
            string currentUser = userId;
            if (stepCheckStateModel.Where(a => a.UserId == currentUser).Count() == 0)
            {
                ViewBag.StepCheckId = "";
            }
            else
            {
                ViewBag.StepCheckId = currentStepId;
            }


            ViewBag.IsCustomMember = false;

            if (!string.IsNullOrEmpty(currentStepId))
            {
                List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(formId, id);
                int j = 0;//下一个步骤
                for (int i = 0; i < stepCheckModelList.Count(); i++)
                {
                    if (currentStepId == stepCheckModelList[i].Id)
                    {
                        j = i;
                    }
                }
                //获得下个步骤
                if (j + 1 < stepCheckModelList.Count())
                {
                    //查询第二步是否是自选
                    Flow_FormContentStepCheck stepModel = stepCheckModelList[j + 1];
                    if (stepModel.IsCustom)
                    {
                        ViewBag.IsCustomMember = true;
                    }
                }
            }
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>("Id", id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;

            return View(modelNew);
        }
        //批阅
        [HttpPost]
        public JsonResult Edit(string Remark, string TheSeal, string FormId, int Flag, string ContentId,string UserList)
        {
            string stepCheckId = formContentBLL.GetCurrentStepCheckId(FormId, ContentId);
            if (stepCheckId == "")
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "编辑失败" });
            }
            string currentUser = ManageProvider.Provider.Current().UserId;
            List<Flow_FormContentStepCheckState> stepCheckStateModelList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckId);
            OA_DLRSD dlr = DataFactory.Database().FindEntityBySql<OA_DLRSD>(string.Format("select * from oa_dlrsd where angetuserid='{0}' and getdate() between starttime and endtime and (dllc='{1}' or dllc='0')", currentUser, FormId));
            Flow_FormContentStepCheckState stepCheckStateModel = stepCheckStateModelList.SingleOrDefault(a => a.UserId == currentUser);
            if (dlr.id != null)
            {
                stepCheckStateModel = stepCheckStateModelList.SingleOrDefault(a => a.UserId == dlr.userid);
            }
            
            //决定是否显示审核框
            if (stepCheckStateModel == null)
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "越权操作" });
            }
            stepCheckStateModel.Reamrk = Remark;
            stepCheckStateModel.TheSeal = TheSeal;
            stepCheckStateModel.CheckFlag = Flag;
            if (stepCheckStateBLL.Edit(stepCheckStateModel))
            {
                //获取当前步骤
                Flow_FormContentStepCheck stepCheckModel = DataFactory.Database().FindEntity<Flow_FormContentStepCheck>("Id", stepCheckStateModel.StepCheckId); 
                //获得当前的步骤模板
                Flow_Step currentStepModel = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckModel.StepId);
                //驳回直接终止审核
                if(Flag==(int)FlowStateEnum.Reject && (currentStepModel.RejectStep != "0"))
                {
                    stepCheckModel.State = Flag;
                    stepCheckModel.StateFlag = false;
                    stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                    //退回上一步
                    if (currentStepModel.RejectStep == "1" || currentStepModel.RejectStep == null)
                    {
                        //先找到上一步的ID
                        string sqlS = string.Format(@"	select top 1 a.*,b.Name from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id  where ContentId='{0}' and cast(b.Sort as int)<(select cast(b.Sort as int) from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and a.Id='{1}' )
	order by b.Sort desc", ContentId, stepCheckModel.Id);
                        System.Data.DataTable dtS = DataFactory.Database().FindTableBySql(sqlS);
                        if (DataHelper.IsExistRows(dtS))
                        {
                            //把上一步和他以后的步骤都设置为进行中，相当于执行了跳回操作
                            string sql = string.Format(@"	update Flow_FormContentStepCheck set State=2,StateFlag=0 where Id in (select a.Id from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and cast(b.Sort as int)>=(select cast(b.Sort as int) from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and a.Id='{1}' )
	)

	update Flow_FormContentStepCheckState set CheckFlag=2 where StepCheckId in (select a.Id from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and cast(b.Sort as int)>=(select cast(b.Sort as int) from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and a.Id='{1}' )
	)", ContentId, dtS.Rows[0]["Id"]);
                            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
                        }
                       
                        
                    }
                    //重置所有步骤的状态
                    //stepCheckBLL.ResetCheckStateByFormCententId(stepCheckModel.Id, ContentId, (int)FlowStateEnum.Progress, (int)FlowStateEnum.Progress);

                    return Json(new JsonMessage { Success = true, Code = "1", Message = "驳回成功" });
                }
                else if (currentStepModel.IsAllCheck)
                {
                    //启用会签
                    //获得同步骤的同批审核人
                    List<Flow_FormContentStepCheckState> stepCheckStateList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckStateModel.StepCheckId); 
                    //查看自己是否是最后一个审核人
                    bool complete = stepCheckStateList.Where(a => a.CheckFlag == (int)FlowStateEnum.Progress).Count() == 1;
                    if (complete)
                    {
                        stepCheckModel.State = Flag;
                        stepCheckModel.StateFlag = true;
                        stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                    }
                    else {
                        //让审核人继续执行这个步骤直到完成
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "审批成功" });
                    }
                }
                else
                {
                    //不是会签，任何一个审批都通过
                    stepCheckModel.State = Flag;
                    stepCheckModel.StateFlag = true;
                    stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                }
                //查看下一步是否为自创建
                if (!stepCheckModel.IsEnd && !string.IsNullOrEmpty(UserList))
                {
                    List<Flow_FormContentStepCheck> stepCheckList = stepCheckBLL.GetListByFormId(FormId, ContentId);
                    int j = 0;
                    for (int i = stepCheckList.Count() - 1; i >= 0; i--)
                    {
                        if (stepCheckId == stepCheckList[i].Id)
                        {
                            j = i;
                        }
                    }
                    //查看是否还有下一步步骤
                    if(j-1<=stepCheckList.Count())
                    {
                        //查有第二步骤，查看是否是自选
                        Flow_Step stepModel = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckList[j + 1].StepId);
                        if (stepModel.FlowRule==(int)FlowRuleEnum.Customer)
                        {
                            UserList = UserList.TrimEnd(',');
                            foreach (string userId in UserList.Split(','))
                            {
                                //批量建立步骤审核人表
                                CreateCheckState(stepCheckList[j + 1].Id, userId);
                            }
                        }
                        else {
                            //批量建立审核人员表
                            foreach (string userId in GetStepCheckMemberList(stepCheckList[j + 1].StepId))
                            {
                                //批量建立步骤审核人表
                                CreateCheckState(stepCheckList[j + 1].Id, userId);
                            }
                        }
                    }
                }
                return Json(new JsonMessage { Success = true, Code = "1", Message = "审批成功" });
            }
            else
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "审批失败" });
            }

        }
       
        [HttpPost]
        public JsonResult EditMobile(string Remark, string TheSeal, string FormId, int Flag, string ContentId, string UserList, string userId)
        {
            string stepCheckId = formContentBLL.GetCurrentStepCheckId(FormId, ContentId);
            if (stepCheckId == "")
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "编辑失败" });
            }
            string currentUser = userId;
            List<Flow_FormContentStepCheckState> stepCheckStateModelList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckId);
            OA_DLRSD dlr = DataFactory.Database().FindEntityBySql<OA_DLRSD>(string.Format("select * from oa_dlrsd where angetuserid='{0}' and getdate() between starttime and endtime and (dllc='{1}' or dllc='0')", currentUser, FormId));
            Flow_FormContentStepCheckState stepCheckStateModel = stepCheckStateModelList.SingleOrDefault(a => a.UserId == currentUser);
            if (dlr.id != null)
            {
                stepCheckStateModel = stepCheckStateModelList.SingleOrDefault(a => a.UserId == dlr.userid);
            }

            //决定是否显示审核框
            if (stepCheckStateModel == null)
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "越权操作" });
            }
            stepCheckStateModel.Reamrk = Remark;
            stepCheckStateModel.TheSeal = TheSeal;
            stepCheckStateModel.CheckFlag = Flag;
            if (stepCheckStateBLL.Edit(stepCheckStateModel))
            {
                //获取当前步骤
                Flow_FormContentStepCheck stepCheckModel = DataFactory.Database().FindEntity<Flow_FormContentStepCheck>("Id", stepCheckStateModel.StepCheckId);
                //获得当前的步骤模板
                Flow_Step currentStepModel = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckModel.StepId);
                //驳回直接终止审核
                if (Flag == (int)FlowStateEnum.Reject && (currentStepModel.RejectStep != "0"))
                {
                    stepCheckModel.State = Flag;
                    stepCheckModel.StateFlag = false;
                    stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                    //退回上一步
                    if (currentStepModel.RejectStep == "1" || currentStepModel.RejectStep == null)
                    {
                        //先找到上一步的ID
                        string sqlS = string.Format(@"	select top 1 a.*,b.Name from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id  where ContentId='{0}' and cast(b.Sort as int)<(select cast(b.Sort as int) from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and a.Id='{1}' )
	order by b.Sort desc", ContentId, stepCheckModel.Id);
                        System.Data.DataTable dtS = DataFactory.Database().FindTableBySql(sqlS);
                        if (DataHelper.IsExistRows(dtS))
                        {
                            //把上一步和他以后的步骤都设置为进行中，相当于执行了跳回操作
                            string sql = string.Format(@"	update Flow_FormContentStepCheck set State=2,StateFlag=0 where Id in (select a.Id from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and cast(b.Sort as int)>=(select cast(b.Sort as int) from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and a.Id='{1}' )
	)

	update Flow_FormContentStepCheckState set CheckFlag=2 where StepCheckId in (select a.Id from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and cast(b.Sort as int)>=(select cast(b.Sort as int) from Flow_FormContentStepCheck a 
	left join Flow_Step b on a.StepId=b.Id 
	where ContentId='{0}' and a.Id='{1}' )
	)", ContentId, dtS.Rows[0]["Id"]);
                            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
                        }
                    }
                    return Json(new JsonMessage { Success = true, Code = "1", Message = "驳回成功" });
                }
                else if (currentStepModel.IsAllCheck)
                {
                    //启用会签
                    //获得同步骤的同批审核人
                    List<Flow_FormContentStepCheckState> stepCheckStateList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckStateModel.StepCheckId);
                    //查看自己是否是最后一个审核人
                    bool complete = stepCheckStateList.Where(a => a.CheckFlag == (int)FlowStateEnum.Progress).Count() == 1;
                    if (complete)
                    {
                        stepCheckModel.State = Flag;
                        stepCheckModel.StateFlag = true;
                        stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                    }
                    else
                    {
                        //让审核人继续执行这个步骤直到完成
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "审批成功" });
                    }
                }
                else
                {
                    //不是会签，任何一个审批都通过
                    stepCheckModel.State = Flag;
                    stepCheckModel.StateFlag = true;
                    stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                }
                //查看下一步是否为自创建
                if (!stepCheckModel.IsEnd && !string.IsNullOrEmpty(UserList))
                {
                    List<Flow_FormContentStepCheck> stepCheckList = stepCheckBLL.GetListByFormId(FormId, ContentId);
                    int j = 0;
                    for (int i = stepCheckList.Count() - 1; i >= 0; i--)
                    {
                        if (stepCheckId == stepCheckList[i].Id)
                        {
                            j = i;
                        }
                    }
                    //查看是否还有下一步步骤
                    if (j - 1 <= stepCheckList.Count())
                    {
                        //查有第二步骤，查看是否是自选
                        Flow_Step stepModel = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckList[j + 1].StepId);
                        if (stepModel.FlowRule == (int)FlowRuleEnum.Customer)
                        {
                            UserList = UserList.TrimEnd(',');
                            foreach (string uId in UserList.Split(','))
                            {
                                //批量建立步骤审核人表
                                CreateCheckState(stepCheckList[j + 1].Id, uId);
                            }
                        }
                        else
                        {
                            //批量建立审核人员表
                            foreach (string uId in GetStepCheckMemberList(stepCheckList[j + 1].StepId))
                            {
                                //批量建立步骤审核人表
                                CreateCheckState(stepCheckList[j + 1].Id, uId);
                            }
                        }
                    }
                }
                return Json(new JsonMessage { Success = true, Code = "1", Message = "审批成功" });
            }
            else
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "审批失败" });
            }

        }

        public ActionResult EditExternal(string formId, string id)
        {
            //获得当前步骤ID
            string currentStepId = formContentBLL.GetCurrentStepCheckId(formId, id);

            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(formId);

            ViewBag.Html = formModel.ExternalURL.Split(',')[2];
       
            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes(formId, id, ManageProvider.Provider.Current().UserId);
            //获取可审核步骤的人
            List<Flow_FormContentStepCheckState> stepCheckStateModel = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", currentStepId); 
            //决定是否显示审核框
            string currentUser = ManageProvider.Provider.Current().UserId;
            OA_DLRSD dlr = DataFactory.Database().FindEntityBySql<OA_DLRSD>(string.Format("select * from oa_dlrsd where angetuserid='{0}' and getdate() between starttime and endtime and (dllc='{1}' or dllc='0')", currentUser, formId));
            int sfxs = 0;
            if (dlr.id != null)
            {
                sfxs = stepCheckStateModel.Where(a => a.UserId == currentUser || a.UserId == dlr.userid).Count();
            }
            else
            {
                sfxs = stepCheckStateModel.Where(a => a.UserId == currentUser).Count();
            }
            if (sfxs == 0)
            {
                ViewBag.StepCheckId = "";
            }
            else
            {
                ViewBag.StepCheckId = currentStepId;
            }


            ViewBag.IsCustomMember = false;

            if (!string.IsNullOrEmpty(currentStepId))
            {
                List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(formId, id);
                int j = 0;//下一个步骤
                for (int i = 0; i < stepCheckModelList.Count(); i++)
                {
                    if (currentStepId == stepCheckModelList[i].Id)
                    {
                        j = i;
                    }
                }
                //获得下个步骤
                if (j + 1 < stepCheckModelList.Count())
                {
                    //查询第二步是否是自选
                    Flow_FormContentStepCheck stepModel = stepCheckModelList[j + 1];
                    if (stepModel.IsCustom)
                    {
                        ViewBag.IsCustomMember = true;
                    }

                }
            }
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>("Id", id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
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
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;
            return View(modelNew);
        }

        public ActionResult EditExternalMobile(string formId, string id, string userId)
        {
            //获得当前步骤ID
            string currentStepId = formContentBLL.GetCurrentStepCheckId(formId, id);

            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(formId);

            ViewBag.Html = formModel.ExternalURL.Split(',')[2];

            ViewBag.StepCheckMes = formContentBLL.GetCurrentStepCheckMes(formId, id, userId);
            //获取可审核步骤的人
            List<Flow_FormContentStepCheckState> stepCheckStateModel = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", currentStepId);
            //决定是否显示审核框
            string currentUser = userId;
            OA_DLRSD dlr = DataFactory.Database().FindEntityBySql<OA_DLRSD>(string.Format("select * from oa_dlrsd where angetuserid='{0}' and getdate() between starttime and endtime and (dllc='{1}' or dllc='0')", currentUser, formId));
            int sfxs = 0;
            if (dlr.id != null)
            {
                sfxs = stepCheckStateModel.Where(a => a.UserId == currentUser || a.UserId == dlr.userid).Count();
            }
            else
            {
                sfxs = stepCheckStateModel.Where(a => a.UserId == currentUser).Count();
            }
            if (sfxs == 0)
            {
                ViewBag.StepCheckId = "";
            }
            else
            {
                ViewBag.StepCheckId = currentStepId;
            }


            ViewBag.IsCustomMember = false;

            if (!string.IsNullOrEmpty(currentStepId))
            {
                List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(formId, id);
                int j = 0;//下一个步骤
                for (int i = 0; i < stepCheckModelList.Count(); i++)
                {
                    if (currentStepId == stepCheckModelList[i].Id)
                    {
                        j = i;
                    }
                }
                //获得下个步骤
                if (j + 1 < stepCheckModelList.Count())
                {
                    //查询第二步是否是自选
                    Flow_FormContentStepCheck stepModel = stepCheckModelList[j + 1];
                    if (stepModel.IsCustom)
                    {
                        ViewBag.IsCustomMember = true;
                    }

                }
            }
            Flow_FormContent model = DataFactory.Database().FindEntity<Flow_FormContent>("Id", id);
            FormContentModel modelNew = new FormContentModel();
            modelNew = AutoMapperHelper.MapperToModel(modelNew, model);
            modelNew.ExternalURL = formModel.ExternalURL;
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
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>("UserId", modelNew.UserId);
            modelNew.UserName = base_user.RealName;
            modelNew.DepName = base_user.DepartmentName;
            return View(modelNew);
        }

        Flow_FormContentStepCheckBll stepCheckBLL = new Flow_FormContentStepCheckBll();
        //批阅
        [HttpPost]
        public JsonResult EditExternal(string Remark, string TheSeal, string FormId, int Flag, string ContentId, string UserList)
        {
            string stepCheckId = formContentBLL.GetCurrentStepCheckId(FormId, ContentId);
            if (stepCheckId == "")
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "编辑失败" });
            }
            string currentUser = ManageProvider.Provider.Current().UserId;
            List<Flow_FormContentStepCheckState> stepCheckStateModelList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckId); 
            Flow_FormContentStepCheckState stepCheckStateModel = stepCheckStateModelList.SingleOrDefault(a => a.UserId == currentUser);
            //决定是否显示审核框
            if (stepCheckStateModel == null)
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "越权操作" });
            }
            stepCheckStateModel.Reamrk = Remark;
            stepCheckStateModel.TheSeal = TheSeal;
            stepCheckStateModel.CheckFlag = Flag;
            if (stepCheckStateBLL.Edit(stepCheckStateModel))
            {
                //获取当前步骤
                Flow_FormContentStepCheck stepCheckModel = DataFactory.Database().FindEntity<Flow_FormContentStepCheck>("Id", stepCheckStateModel.StepCheckId); 
                //获得当前的步骤模板
                Flow_Step currentStepModel = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckModel.StepId); 
                //驳回直接终止审核
                if (Flag == (int)FlowStateEnum.Reject)
                {
                    stepCheckModel.State = Flag;
                    stepCheckModel.StateFlag = false;
                    stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                    //重置所有步骤的状态
                    //stepCheckBLL.ResetCheckStateByFormCententId(stepCheckModel.Id, ContentId, (int)FlowStateEnum.Progress, (int)FlowStateEnum.Progress);

                    return Json(new JsonMessage { Success = true, Code = "1", Message = "创建成功" });
                }
                else if (currentStepModel.IsAllCheck)
                {
                    //启用会签
                    //获得同步骤的同批审核人
                    List<Flow_FormContentStepCheckState> stepCheckStateList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckStateModel.StepCheckId); 
                    //查看自己是否是最后一个审核人
                    bool complete = stepCheckStateList.Where(a => a.CheckFlag == (int)FlowStateEnum.Progress).Count() == 1;
                    if (complete)
                    {
                        stepCheckModel.State = Flag;
                        stepCheckModel.StateFlag = true;
                        stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                    }
                    else
                    {
                        //让审核人继续执行这个步骤直到完成
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "创建成功" });
                    }
                }
                else
                {
                    //不是会签，任何一个审批都通过
                    stepCheckModel.State = Flag;
                    stepCheckModel.StateFlag = true;
                    stepCheckBLL.Edit(stepCheckModel, stepCheckStateModel);
                }
                //查看下一步是否为自创建
                if (!stepCheckModel.IsEnd && !string.IsNullOrEmpty(UserList))
                {
                    List<Flow_FormContentStepCheck> stepCheckList = stepCheckBLL.GetListByFormId(FormId, ContentId);
                    int j = 0;
                    for (int i = stepCheckList.Count() - 1; i >= 0; i--)
                    {
                        if (stepCheckId == stepCheckList[i].Id)
                        {
                            j = i;
                        }
                    }
                    //查看是否还有下一步步骤
                    if (j - 1 <= stepCheckList.Count())
                    {
                        //查有第二步骤，查看是否是自选
                        Flow_Step stepModel = DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckList[j + 1].StepId);
                        if (stepModel.FlowRule == (int)FlowRuleEnum.Customer)
                        {
                            foreach (string userId in UserList.Split(','))
                            {
                                //批量建立步骤审核人表
                                CreateCheckState(stepCheckList[j + 1].Id, userId);
                            }
                        }
                        else
                        {
                            //批量建立审核人员表
                            foreach (string userId in GetStepCheckMemberList(stepCheckList[j + 1].StepId))
                            {
                                //批量建立步骤审核人表
                                CreateCheckState(stepCheckList[j + 1].Id, userId);
                            }
                        }
                    }
                }
                return Json(new JsonMessage { Success = true, Code = "1", Message = "创建成功" });
            }
            else
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "创建失败" });
            }
        }

       

        Flow_FormContentStepCheckStateBll stepCheckStateBLL = new Flow_FormContentStepCheckStateBll();

        //创建审核人
        private void CreateCheckState(string stepCheckId, string userId)
        {
            Flow_FormContentStepCheckState stepCheckModelState = new Flow_FormContentStepCheckState();
            stepCheckModelState.Id = CommonHelper.GetGuid;
            stepCheckModelState.StepCheckId = stepCheckId;
            stepCheckModelState.UserId = userId;
            stepCheckModelState.CheckFlag = 2;
            stepCheckModelState.Reamrk = "";
            stepCheckModelState.TheSeal = "";
            stepCheckModelState.CreateTime = DateTime.Now;
            stepCheckStateBLL.Create(stepCheckModelState);
        }
        //获得审核人列表
        private List<string> GetStepCheckMemberList(string stepId)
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
                string[] array = model.Execution.Split(',');//获得领导，可能有多个领导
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
                string[] array = model.Execution.Split(',');//获得领导，可能有多个领导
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
                string[] array = model.Execution.Split(',');//获得领导，可能有多个领导
                foreach (string str in array)
                {
                    userModelList.Add(str);
                }
            }
          
            return userModelList;
        }

        #region 获得表单
        //根据设定公文，生成表单及控制条件
        private string ExceHtmlJs(string id)
        {
            //定义一个sb为生成HTML表单
            StringBuilder sbHtml = new StringBuilder();
            StringBuilder sbJS = new StringBuilder();
            sbJS.Append("<script type='text/javascript'>function CheckForm(){");
            Flow_Form model = DataFactory.Database().FindEntity<Flow_Form>(id);

            #region 判断流程是否有字段,有就生成HTML表单
            sbHtml.Append(JuageExc(model.AttrA, "A", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrB, "B", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrC, "C", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrD, "D", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrE, "E", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrF, "F", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrG, "G", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrH, "H", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrI, "I", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrJ, "J", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrK, "K", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrL, "L", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrM, "M", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrN, "N", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrO, "O", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrP, "P", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrQ, "Q", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrR, "R", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrS, "S", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrT, "T", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrU, "U", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrV, "V", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrW, "W", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrX, "X", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrY, "Y", ref sbJS));
            sbHtml.Append(JuageExc(model.AttrZ, "Z", ref sbJS));
            #endregion
            sbJS.Append("return true}</script>");
            return sbJS.ToString()+sbHtml.ToString();
        }
        //对比
        private bool JudgeVal(string attrId, string rVal, string cVal, string lVal)
        {
            string attrType = DataFactory.Database().FindEntity<Flow_FormAttr>("Id", attrId).AttrType;
            return new FlowHelper().Judge(attrType, rVal, cVal, lVal);
        }
        private string JuageExc(string attr, string no, ref StringBuilder sbJS)
        {

            if (!string.IsNullOrEmpty(attr))
            {
                return GetHtml(attr, no, ref sbJS);

            }
            return "";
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
        #endregion

    }
}
