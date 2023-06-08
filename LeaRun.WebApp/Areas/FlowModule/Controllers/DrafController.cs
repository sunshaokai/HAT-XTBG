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
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using ViewAndShare;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    public class DrafController : PublicController<Flow_Form>
    {
        Base_CodeRuleBll base_coderulebll = new Base_CodeRuleBll();
        /// <summary>
        /// 获取自动单据编码
        /// </summary>
        /// <returns></returns>
        private string BillCode(string id)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            return base_coderulebll.GetBillCode(UserId, id);
        }
        private string BillCodeMobile(string id, string UserId)
        {
            return base_coderulebll.GetBillCode(UserId, id);
        }
        Flow_FormContentBll formContentBLL = new Flow_FormContentBll();
        Flow_FormContentStepCheckBll stepCheckBLL = new Flow_FormContentStepCheckBll();
        Flow_FormContentStepCheckStateBll stepCheckStateBLL = new Flow_FormContentStepCheckStateBll();
        public override ActionResult Index()
        {
            List<Flow_TypeModel> list = new List<Flow_TypeModel>();
            List<Base_DataDictionaryDetail> listTemp = DataFactory.Database().FindListBySql<Base_DataDictionaryDetail>("select b.Code,b.FullName from Base_DataDictionary a left join Base_DataDictionaryDetail b on a.DataDictionaryId=b.DataDictionaryId where a.DataDictionaryId='5519e11e-4702-4105-86b4-ea525dd8fac4'");
            for (int i = 0; i < listTemp.Count; i++)
            {
                Flow_TypeModel entity = new Flow_TypeModel();
                entity.Name = listTemp[i].FullName;
                entity.Remark = listTemp[i].Remark;

                entity.formList = new List<Flow_Form>();
                List<Flow_Form> formList = repositoryfactory.Repository().FindList("TypeId", listTemp[i].Code);
                if (ManageProvider.Provider.Current().IsSystem)
                {
                    entity.formList = formList;
                }
                else
                {
                    string UserId = ManageProvider.Provider.Current().UserId;
                    List<Flow_Form> formListNew = new List<Flow_Form>();
                    foreach (Flow_Form dr in formList)
                    {
                        System.Data.DataTable dt = DataFactory.Database().FindTableBySql(@"select r.RoleId,r.Code,r.FullName,r.SortCode,r.ldzm,ou.ObjectId from Base_Roles r inner join Base_ObjectUserRelation ou on ou.ObjectId=r.RoleId and ou.UserId='" + UserId + "'and ou.Category = 2 where r.RoleId='" + dr.UsingDep + "'");
                        if (DataHelper.IsExistRows(dt))
                        {
                            formListNew.Add(dr);
                        }
                    }
                    entity.formList = formListNew;
                }
                
                list.Add(entity);
            }
            ViewBag.DrafList = list;
            return View();
        }
        [System.Web.Http.HttpPost]
        public JsonResult getDrafListData(string userId)
        {
            List<Flow_TypeModel> list = new List<Flow_TypeModel>();
            List<Base_DataDictionaryDetail> listTemp = DataFactory.Database().FindListBySql<Base_DataDictionaryDetail>("select b.Code,b.FullName from Base_DataDictionary a left join Base_DataDictionaryDetail b on a.DataDictionaryId=b.DataDictionaryId where a.DataDictionaryId='5519e11e-4702-4105-86b4-ea525dd8fac4'");
            for (int i = 0; i < listTemp.Count; i++)
            {
                Flow_TypeModel entity = new Flow_TypeModel();
                entity.Name = listTemp[i].FullName;
                entity.Remark = listTemp[i].Remark;

                entity.formList = new List<Flow_Form>();
                List<Flow_Form> formList = DataFactory.Database().FindList<Flow_Form>("TypeId", listTemp[i].Code);
                if (userId == "admin")
                {
                    entity.formList = formList;
                }
                else
                {
                    string UserId = userId;
                    List<Flow_Form> formListNew = new List<Flow_Form>();
                    foreach (Flow_Form dr in formList)
                    {
                        System.Data.DataTable dt = DataFactory.Database().FindTableBySql(@"select r.RoleId,r.Code,r.FullName,r.SortCode,r.ldzm,ou.ObjectId from Base_Roles r inner join Base_ObjectUserRelation ou on ou.ObjectId=r.RoleId and ou.UserId='" + UserId + "'and ou.Category = 2 where r.RoleId='" + dr.UsingDep + "'");
                        if (DataHelper.IsExistRows(dt))
                        {
                            formListNew.Add(dr);
                        }
                    }
                    entity.formList = formListNew;
                }

                list.Add(entity);
            }
            var json = new
            {
                total = list.Count(),
                rows = list.ToArray()
            };

            JsonResult result = new JsonResult();
            result.Data = json;
            return result;
        }


        #region 外部表单
        //外部的表单
        public ActionResult CreateExternal(string id)
        {
            ViewBag.BillNo = this.BillCode(id);
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(id);
            //属于外部的页面，直接用于外部
            ViewBag.Html = formModel.ExternalURL.Split(',')[0];
            FormContentModel model = new FormContentModel();
            model.FormId = id;
            ViewBag.FormId = id;
            //创建成功取出步骤
            List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId",model.FormId).OrderBy(a => a.Sort).ToList();
            Flow_Step stepModel = DataFactory.Database().FindEntity<Flow_Step>(stepModelList[0].Id);
            if (stepModel.FlowRule == (int)FlowRuleEnum.Customer)
            {
                ViewBag.Checker = null;
            }
            else
            {
                List<string> users = GetStepCheckMemberList(stepModel.Id, id);
                ViewBag.Checker = users;
            }
            return View(model);
        }
        public ActionResult CreateExternalMobile(string id, string UserId)
        {
            UserId = UserId ?? ManageProvider.Provider.Current().UserId;
            ViewBag.BillNo = this.BillCodeMobile(id, UserId);
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(id);
            //属于外部的页面，直接用于外部
            ViewBag.Html = formModel.ExternalURL.Split(',')[0];
            FormContentModel model = new FormContentModel();
            model.FormId = id;
            ViewBag.FormId = id;
            //创建成功取出步骤
            List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId", model.FormId).OrderBy(a => a.Sort).ToList();
            Flow_Step stepModel = DataFactory.Database().FindEntity<Flow_Step>(stepModelList[0].Id);
            if (stepModel.FlowRule == (int)FlowRuleEnum.Customer)
            {
                ViewBag.Checker = null;
            }
            else
            {
                List<string> users = GetStepCheckMemberList(stepModel.Id, id);
                ViewBag.Checker = users;
            }
            model.UserId = UserId;
            return View(model);
        }
        public ActionResult ResultIndex()
        {
            return View();
        }
        [HttpPost]
        public JsonResult CreateExternal(FormContentModel model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            //流程编号
            if (model.OrdNo == null)
            {
                model.OrdNo = this.BillCode(model.FormId);
            }
            //当前的Form模版
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(model.FormId);
            DesignJSON designJSONs = formModel.DesignJSON.FromJson<DesignJSON>();
            //初始化部分数据
            //model.CustomMember = model.CustomMember.TrimEnd(',');
            //model.Id = CommonHelper.GetGuid;
            model.IsDelete = false;
            model.CreateTime = DateTime.Now;
            model.UserId = ManageProvider.Provider.Current().UserId;
            model.Title = formModel.Name;
            model.TimeOut = DateTime.Now.AddDays(30);
            model.IsExternal = true;
          
            if (model != null && ModelState.IsValid)
            {
                //内容提交数据库
                if (formContentBLL.Create(model))
                {
                    try
                    {
                        List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId", model.FormId).OrderBy(a => a.Sort).ToList(); 
                        //查询步骤
                        int listCount = stepModelList.Count();
                        bool IsEnd = false;
                        //循环表单的所有步骤
                        for (int i = 1; i < listCount; i++)
                        {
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
                                if (stepRuleModel.SQLWhere != "")
                                {
                                    //获取需要判断的数值，比如请假天数
                                    string sql = string.Format(@"select count(*) as val from {2} where id='{0}' and {1}", model.Id, stepRuleModel.SQLWhere, formModel.OrdName);
                                    System.Data.DataTable dtStepRuleDt = DataFactory.Database().FindTableBySql(sql);
                                    if (DataHelper.IsExistRows(dtStepRuleDt))
                                    {
                                        if (Convert.ToInt32(dtStepRuleDt.Rows[0][0]) > 0)
                                        {
                                            Thread.Sleep(1000);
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
                                                for (int k = 0; k < designJSONs.lines.Count; k++)
                                                {
                                                    if (designJSONs.lines[k].from == stepRuleModel.NextStep)
                                                    {
                                                        //跳转后的下一步
                                                        for (int j = 1; j < listCount; j++)
                                                        {
                                                            //看看当前步骤是哪一步
                                                            if (stepModelList[j].Id == designJSONs.lines[k].to)
                                                            {
                                                                i = j - 1;//跳到分支后的下一步，从这一步开始循环
                                                                continue;
                                                            }
                                                        }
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
                                }
                            }
                            #region 插入步骤
                            if (IsEnd)//如果是最后一步就无需要下面继续了
                            {
                                break;
                            }
                            #endregion
                            Thread.Sleep(1000);
                        }
                        base_coderulebll.OccupyBillCode(ManageProvider.Provider.Current().UserId, model.FormId, isOpenTrans);
                        database.Commit();
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "插入成功" });
                    }
                    catch
                    {
                        //创建失败，删除表单
                        DataFactory.Database().Delete<Flow_FormContent>("Id", model.Id);
                        return Json(new JsonMessage { Success = true, Code = "0", Message = "流程发生异常，请联系管理员" });
                    }
                }
                else if (formContentBLL.Edit(model))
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
                        for (int i = 1; i < listCount; i++)
                        {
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
                                if (stepRuleModel.SQLWhere != "")
                                {
                                    //获取需要判断的数值，比如请假天数
                                    string sql = string.Format(@"select count(*) as val from {2} where id='{0}' and {1}", model.Id, stepRuleModel.SQLWhere, formModel.OrdName);
                                    System.Data.DataTable dtStepRuleDt = DataFactory.Database().FindTableBySql(sql);
                                    if (DataHelper.IsExistRows(dtStepRuleDt))
                                    {
                                        if (Convert.ToInt32(dtStepRuleDt.Rows[0][0]) > 0)
                                        {
                                            Thread.Sleep(1000);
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
                                                for (int k = 0; k < designJSONs.lines.Count; k++)
                                                {
                                                    if (designJSONs.lines[k].from == stepRuleModel.NextStep)
                                                    {
                                                        //跳转后的下一步
                                                        for (int j = 1; j < listCount; j++)
                                                        {
                                                            //看看当前步骤是哪一步
                                                            if (stepModelList[j].Id == designJSONs.lines[k].to)
                                                            {
                                                                i = j - 1;//跳到分支后的下一步，从这一步开始循环
                                                                continue;
                                                            }
                                                        }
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
        [HttpPost]
        public JsonResult CreateExternalMobile(FormContentModel model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            model.UserId = model.UserId ?? ManageProvider.Provider.Current().UserId;
            //流程编号
            if (model.OrdNo == null)
            {
                model.OrdNo = this.BillCodeMobile(model.FormId, model.UserId);
            }
            //当前的Form模版
            Flow_Form formModel = DataFactory.Database().FindEntity<Flow_Form>(model.FormId);
            DesignJSON designJSONs = formModel.DesignJSON.FromJson<DesignJSON>();
            //初始化部分数据
            //model.CustomMember = model.CustomMember.TrimEnd(',');
            //model.Id = CommonHelper.GetGuid;
            model.IsDelete = false;
            model.CreateTime = DateTime.Now;
            model.Title = formModel.Name;
            model.TimeOut = DateTime.Now.AddDays(30);
            model.IsExternal = true;

            if (model != null && ModelState.IsValid)
            {
                //内容提交数据库
                if (formContentBLL.Create(model))
                {
                    try
                    {
                        List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId", model.FormId).OrderBy(a => a.Sort).ToList();
                        //查询步骤
                        int listCount = stepModelList.Count();
                        bool IsEnd = false;
                        //循环表单的所有步骤
                        for (int i = 1; i < listCount; i++)
                        {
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
                                if (stepRuleModel.SQLWhere != "")
                                {
                                    //获取需要判断的数值，比如请假天数
                                    string sql = string.Format(@"select count(*) as val from {2} where id='{0}' and {1}", model.Id, stepRuleModel.SQLWhere, formModel.OrdName);
                                    System.Data.DataTable dtStepRuleDt = DataFactory.Database().FindTableBySql(sql);
                                    if (DataHelper.IsExistRows(dtStepRuleDt))
                                    {
                                        if (Convert.ToInt32(dtStepRuleDt.Rows[0][0]) > 0)
                                        {
                                            Thread.Sleep(1000);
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
                                                for (int k = 0; k < designJSONs.lines.Count; k++)
                                                {
                                                    if (designJSONs.lines[k].from == stepRuleModel.NextStep)
                                                    {
                                                        //跳转后的下一步
                                                        for (int j = 1; j < listCount; j++)
                                                        {
                                                            //看看当前步骤是哪一步
                                                            if (stepModelList[j].Id == designJSONs.lines[k].to)
                                                            {
                                                                i = j - 1;//跳到分支后的下一步，从这一步开始循环
                                                                continue;
                                                            }
                                                        }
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
                                }
                            }
                            #region 插入步骤
                            if (IsEnd)//如果是最后一步就无需要下面继续了
                            {
                                break;
                            }
                            #endregion
                            Thread.Sleep(1000);
                        }
                        base_coderulebll.OccupyBillCode(model.UserId, model.FormId, isOpenTrans);
                        database.Commit();
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "插入成功" });
                    }
                    catch
                    {
                        //创建失败，删除表单
                        DataFactory.Database().Delete<Flow_FormContent>("Id", model.Id);
                        return Json(new JsonMessage { Success = true, Code = "0", Message = "流程发生异常，请联系管理员" });
                    }
                }
                else if (formContentBLL.Edit(model))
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
                        for (int i = 1; i < listCount; i++)
                        {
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
                                if (stepRuleModel.SQLWhere != "")
                                {
                                    //获取需要判断的数值，比如请假天数
                                    string sql = string.Format(@"select count(*) as val from {2} where id='{0}' and {1}", model.Id, stepRuleModel.SQLWhere, formModel.OrdName);
                                    System.Data.DataTable dtStepRuleDt = DataFactory.Database().FindTableBySql(sql);
                                    if (DataHelper.IsExistRows(dtStepRuleDt))
                                    {
                                        if (Convert.ToInt32(dtStepRuleDt.Rows[0][0]) > 0)
                                        {
                                            Thread.Sleep(1000);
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
                                                for (int k = 0; k < designJSONs.lines.Count; k++)
                                                {
                                                    if (designJSONs.lines[k].from == stepRuleModel.NextStep)
                                                    {
                                                        //跳转后的下一步
                                                        for (int j = 1; j < listCount; j++)
                                                        {
                                                            //看看当前步骤是哪一步
                                                            if (stepModelList[j].Id == designJSONs.lines[k].to)
                                                            {
                                                                i = j - 1;//跳到分支后的下一步，从这一步开始循环
                                                                continue;
                                                            }
                                                        }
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
        #endregion

        #region 内部表单
        //内部的表单
        public ActionResult Create(string id)
        {
            ViewBag.BillNo = this.BillCode(id);
            Flow_Form formModel = repositoryfactory.Repository().FindEntity("Id", id);
            //是否已经设置布局
            if (!string.IsNullOrEmpty(formModel.HtmlForm))
            {
                ViewBag.Html = formModel.HtmlForm;
            }
            else
            {
                ViewBag.Html = ExceHtmlJs(id);
            }

            FormContentModel model = new FormContentModel();
            model.FormId = id;
            //创建成功取出步骤
            List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId",id).OrderBy(a => a.Sort).ToList();
            Flow_Step stepModel = DataFactory.Database().FindEntity<Flow_Step>("Id",stepModelList[0].Id);
            if (stepModel.FlowRule == (int)FlowRuleEnum.Customer)
            {
                ViewBag.Checker = null;
            }
            else
            {
                List<string> users = GetStepCheckMemberList(stepModel.Id, id);
                ViewBag.Checker = users;
            }
            return View(model);
        }
        [HttpPost]
        public JsonResult Create(Flow_FormContent model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            //当前的Form模版
            Flow_Form formModel = repositoryfactory.Repository().FindEntity("Id", model.FormId);
           
            DesignJSON designJSONs = formModel.DesignJSON.FromJson<DesignJSON>();
            //初始化部分数据
            model.Id = CommonHelper.GetGuid;
            model.CreateTime = DateTime.Now;
            model.UserId = ManageProvider.Provider.Current().UserId;
            model.Title = formModel.Name;
            model.TimeOut = DateTime.Now.AddDays(30);
            model.IsDelete = false;
            if (model != null && ModelState.IsValid)
            {
                //内容提交数据库
                if (formContentBLL.Create(model))
                {
                    try
                    {
                        List<Flow_Step> stepModelList = DataFactory.Database().FindList<Flow_Step>("FormId", model.FormId).OrderBy(a => a.Sort).ToList();
                        //查询步骤
                        int listCount = stepModelList.Count();
                        bool IsEnd = false;
                        //循环表单的所有步骤
                        for (int i = 1; i < listCount; i++)
                        {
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
                                        for (int k = 0; k < designJSONs.lines.Count; k++)
                                        {
                                            if (designJSONs.lines[k].from == stepRuleModel.NextStep)
                                            {
                                                //跳转后的下一步
                                                for (int j = 1; j < listCount; j++)
                                                {
                                                    //看看当前步骤是哪一步
                                                    if (stepModelList[j].Id == designJSONs.lines[k].to)
                                                    {
                                                        i = j - 1;//跳到分支后的下一步，从这一步开始循环
                                                        continue;
                                                    }
                                                }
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
                        base_coderulebll.OccupyBillCode(ManageProvider.Provider.Current().UserId, model.FormId, isOpenTrans);
                        database.Commit();
                        return Json(new JsonMessage { Success = true, Code = "1", Message = "创建成功" });
                    }
                    catch (Exception)
                    {
                        //创建失败，删除表单
                        DataFactory.Database().Delete<Flow_FormContent>("Id", model.Id);
                        return Json(new JsonMessage { Success = true, Code = "0", Message = "流程发生异常，请联系管理员" });
                    }
                }
                else
                {
                    return Json(new JsonMessage { Success = true, Code = "0", Message = "创建失败" });
                }
            }
            else
            {
                return Json(new JsonMessage { Success = true, Code = "0", Message = "创建失败" });
            }
        }

        #endregion

        //根据设定公文，生成表单及控制条件
        private string ExceHtmlJs(string id)
        {
            //定义一个sb为生成HTML表单
            StringBuilder sbHtml = new StringBuilder();
            sbHtml.Append("<table class=\"formtable\">");
            StringBuilder sbJS = new StringBuilder();
            sbJS.Append("<script type='text/javascript'>function CheckForm(){");
            Flow_Form model = repositoryfactory.Repository().FindEntity("Id", id);

            #region 判断流程是否有字段,有就生成HTML表单
            //获得对象的类型，model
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
                    sbHtml.Append(JuageExc(o.ToString(), str, ref sbJS));
                }
            }
            #endregion
            sbJS.Append("return true}</script>");
            sbHtml.Append("</table>");
            return sbHtml.ToString() + sbJS.ToString();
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
            Flow_FormAttr attrModel = DataFactory.Database().FindEntity<Flow_FormAttr>("Id",id);
            sb.AppendFormat("<tr><th>{0} :</th>", attrModel.Title);
            //获取指定类型的HTML表单
            sb.AppendFormat("<td>{0}</td></tr>", new FlowHelper().GetInput(attrModel.AttrType, attrModel.Name, no, attrModel.OptionList, true));
            sbJS.Append(attrModel.CheckJS);

            if (!string.IsNullOrEmpty(attrModel.CheckRule))
            {
                //非空
                if (attrModel.CheckRule.Contains("NotNull"))
                {
                    sbJS.Append(@"if($('#" + attrModel.Name + @"').val()=='')
                                  {
                                       $.messageBox5s('提示', '" + attrModel.Title + @"不能为空！')
                                       $('#" + attrModel.Name + @"').focus();
                                       return false;
                                  }");
                }
                //日期
                if (attrModel.CheckRule.Contains("IsDate"))
                {
                    sbJS.Append(@"if($('#" + attrModel.Name + @"').val()!='')
                                  {
                                      if(!checkDate($('#" + attrModel.Name + @"').val()))
                                      {
                                            $.messageBox5s('提示', '确保输入正确的日期！')
                                            $('#" + attrModel.Name + @"').focus();
                                            return false;
                                      }
                                     
                                  }");
                }
                //数字
                if (attrModel.CheckRule.Contains("IsNaN"))
                {
                    sbJS.Append(@"if($('#" + attrModel.Name + @"').val()!='')
                                  {
                                      if(isNaN(val)){
                                           $.messageBox5s('提示', '确保输入正确的数字！')
                                            $('#" + attrModel.Name + @"').focus();
                                            return false;
                                      }
                                  }");
                }

            }
            sbJS = sbJS.Replace("&nbsp;","");
            return sb.ToString();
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
       
       
        private bool JudgeVal(string attrId, string rVal, string cVal, string lVal)
        {
            string attrType = DataFactory.Database().FindEntity<Flow_FormAttr>("Id", attrId).AttrType;
            return new FlowHelper().Judge(attrType, rVal, cVal, lVal);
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
                    stepCheckModelState.ArrivalTime = DateTime.Now;
                    stepCheckModelState.LookTime = DateTime.Now;
                    stepCheckStateBLL.Create(stepCheckModelState);
                }
            }
        }

    }
}