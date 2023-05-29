//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Flow_FormContent[Flow_FormContent]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.20 09:44</date>
    /// </author>
    /// </summary>
    public class Flow_FormContentBll : RepositoryFactory<Flow_FormContent>
    {
        public bool Create(Flow_FormContent model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                Flow_FormContent entity = new Flow_FormContent();
                entity.Id = model.Id;
                entity.OrdNo = model.OrdNo;
                entity.Title = model.Title;
                entity.UserId = model.UserId;
                entity.FormId = model.FormId;
                entity.FormLevel = model.FormLevel;
                entity.CreateTime = model.CreateTime;
                entity.AttrA = model.AttrA;
                entity.AttrB = model.AttrB;
                entity.AttrC = model.AttrC;
                entity.AttrD = model.AttrD;
                entity.AttrE = model.AttrE;
                entity.AttrF = model.AttrF;
                entity.AttrG = model.AttrG;
                entity.AttrH = model.AttrH;
                entity.AttrI = model.AttrI;
                entity.AttrJ = model.AttrJ;
                entity.AttrK = model.AttrK;
                entity.AttrL = model.AttrL;
                entity.AttrM = model.AttrM;
                entity.AttrN = model.AttrN;
                entity.AttrO = model.AttrO;
                entity.AttrP = model.AttrP;
                entity.AttrQ = model.AttrQ;
                entity.AttrR = model.AttrR;
                entity.AttrS = model.AttrS;
                entity.AttrT = model.AttrT;
                entity.AttrU = model.AttrU;
                entity.AttrV = model.AttrV;
                entity.AttrW = model.AttrW;
                entity.AttrX = model.AttrX;
                entity.AttrY = model.AttrY;
                entity.AttrZ = model.AttrZ;
                entity.CustomMember = model.CustomMember;
                entity.TimeOut = model.TimeOut;
                entity.IsDelete = model.IsDelete==null?false:true;
                IsOk = database.Insert(entity, isOpenTrans);

                database.Commit();
                return true;

            }
            catch (Exception)
            {
                database.Rollback();
                return false;
            }
        }

        public bool Edit(Flow_FormContent model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                Flow_FormContent entity = new Flow_FormContent();
                entity.Id = model.Id;
                entity.Title = model.Title;
                entity.UserId = model.UserId;
                entity.FormId = model.FormId;
                entity.FormLevel = model.FormLevel;
                entity.CreateTime = model.CreateTime;
                entity.AttrA = model.AttrA;
                entity.AttrB = model.AttrB;
                entity.AttrC = model.AttrC;
                entity.AttrD = model.AttrD;
                entity.AttrE = model.AttrE;
                entity.AttrF = model.AttrF;
                entity.AttrG = model.AttrG;
                entity.AttrH = model.AttrH;
                entity.AttrI = model.AttrI;
                entity.AttrJ = model.AttrJ;
                entity.AttrK = model.AttrK;
                entity.AttrL = model.AttrL;
                entity.AttrM = model.AttrM;
                entity.AttrN = model.AttrN;
                entity.AttrO = model.AttrO;
                entity.AttrP = model.AttrP;
                entity.AttrQ = model.AttrQ;
                entity.AttrR = model.AttrR;
                entity.AttrS = model.AttrS;
                entity.AttrT = model.AttrT;
                entity.AttrU = model.AttrU;
                entity.AttrV = model.AttrV;
                entity.AttrW = model.AttrW;
                entity.AttrX = model.AttrX;
                entity.AttrY = model.AttrY;
                entity.AttrZ = model.AttrZ;
                entity.CustomMember = model.CustomMember;
                entity.TimeOut = model.TimeOut;
                entity.IsDelete = model.IsDelete == null ? false : true;
                IsOk = database.Update(entity, isOpenTrans);

                database.Commit();
                return true;

            }
            catch (Exception)
            {
                database.Rollback();
                return false;
            }
        }
        Flow_FormContentStepCheckBll stepCheckBLL = new Flow_FormContentStepCheckBll();
        public string GetCurrentStepCheckId(string formId, string contentId)
        {
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(formId, contentId);
            return new FlowHelper().GetCurrentStepCheckIdByStepCheckModelList(stepCheckModelList);

        }

        public string GetCurrentStepCheckMes( string formId, string contentId, string currentUserId)
        {
            string stepCheckMes = "";
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(formId, contentId);
            for (int i = 0; i < stepCheckModelList.Count; i++)
            {
                List<Flow_FormContentStepCheckState> stepCheckStateList = DataFactory.Database().FindList<Flow_FormContentStepCheckState>("StepCheckId", stepCheckModelList[i].Id); 
                stepCheckMes = stepCheckMes + "<tr><th style='width:150px'>第" + (i + 1) + "步▶审核人：</th><td><table >";
                foreach (Flow_FormContentStepCheckState checkStateModel in stepCheckStateList)
                {
                    Base_User user = DataFactory.Database().FindEntity<Base_User>("UserId", checkStateModel.UserId);
                    stepCheckMes += "<tr class='" + (checkStateModel.UserId == currentUserId ? "color-green" : "") + "'><td>" + user.RealName + " </td><th style='width:90px'> 审核意见：</th><td>" + checkStateModel.Reamrk + "</td><th style='width:90px'>审核结果：</th><td>" + (checkStateModel.CheckFlag == (int)FlowStateEnum.Pass ? "通过" : checkStateModel.CheckFlag == (int)FlowStateEnum.Reject ? "驳回" : "审核中") + "</td></tr>";
                }
                if (stepCheckStateList.Count == 0)
                {
                    stepCheckMes += "<tr><td>【等待上一步审核】</td><th> </th><td></td><th></th><td></td></tr>";
                }
                stepCheckMes += "</table></td></tr>";
            }
            return stepCheckMes;
        }
        /// <summary>
        /// 我的批阅（待办）
        /// </summary>
        /// <param name="queryStr"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<Flow_FormContent> GeExaminetListByUserId(string queryStr, string userId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from Flow_FormContent a where IsDelete=1 ");

            if (!string.IsNullOrEmpty(queryStr))
            {
                strSql.Append(@" AND a.title like '%" + queryStr + "%'");
            }
            
            return Repository().FindListBySql(strSql.ToString());
        }
        /// <summary>
        /// 我的申请
        /// </summary>
        /// <param name="queryStr"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<Flow_FormContent> GeApplyListByUserId(string queryStr, string userId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from Flow_FormContent where IsDelete=1 ");
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(@" AND UserId = '" + userId + "' ");
            }
            if (!string.IsNullOrEmpty(queryStr))
            {
                strSql.Append(@" AND title like '%" + queryStr + "%'");
            }

            return Repository().FindListBySql(strSql.ToString());
        }

        public string GetCurrentFormStep(Flow_FormContent model)
        {
            string stepName = GetCurrentFormStepModel(model).Name;
            if (!string.IsNullOrEmpty(stepName))
            {
                return stepName;
            }
            return "结束";
        }

        public string GetCurrentFormStepUserId(Flow_FormContent model)
        {
            string Execution = GetCurrentFormStepCheckStateModel(model).UserId;
            //string Execution = GetCurrentFormStepModel(model).Execution;
            if (!string.IsNullOrEmpty(Execution))
            {
                return Execution;
            }
            return "结束";
        }
        /// <summary>
        /// 获取当前流程代理人当前用户代理人
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public string GetCurrentFormAngetUserId(Flow_FormContent model,string userId)
        {
            List<OA_DLRSD> dlr = DataFactory.Database().FindListBySql<OA_DLRSD>(string.Format("select * from oa_dlrsd where userid='{2}' and angetuserid='{0}' and getdate() between starttime and endtime and (dllc='{1}' or dllc='0')", userId, model.FormId, GetCurrentFormStepUserId(model)));
            if(dlr.Count > 0)
            {
                return userId;
            }
            return "无";
        }
        public string GetCurrentFormStepStateId(Flow_FormContent model)
        {
            string StateId = GetCurrentFormStepCheckStateModel(model).Id;
            //string Execution = GetCurrentFormStepModel(model).Execution;
            if (!string.IsNullOrEmpty(StateId))
            {
                return StateId;
            }
            return "结束";
        }
        Flow_StepBll stepBLL = new Flow_StepBll();
        public Flow_Step GetCurrentFormStepModel(Flow_FormContent model)
        {
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId, model.Id);
            for (int i = 0; i < stepCheckModelList.Count(); i++)
            {
                if (stepCheckModelList[i].State == (int)FlowStateEnum.Progress)
                {
                    return DataFactory.Database().FindEntity<Flow_Step>("Id", stepCheckModelList[i].StepId); 
                }
            }
            return new Flow_Step();
        }

        public Flow_FormContentStepCheckState GetCurrentFormStepCheckStateModel(Flow_FormContent model)
        {
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId, model.Id);
            for (int i = 0; i < stepCheckModelList.Count(); i++)
            {
                if (stepCheckModelList[i].State == (int)FlowStateEnum.Progress)
                {
                   return DataFactory.Database().FindEntity<Flow_FormContentStepCheckState>("StepCheckId", stepCheckModelList[i].Id);
                }
            }
            return new Flow_FormContentStepCheckState();
        }

        public int GetCurrentFormState(Flow_FormContent model)
        {
            if (model.TimeOut < DateTime.Now)
            {
                return (int)FlowStateEnum.Closed;
            }
            List<Flow_FormContentStepCheck> stepCheckModelList = stepCheckBLL.GetListByFormId(model.FormId, model.Id);

            var passList = from r in stepCheckModelList where r.State == (int)FlowStateEnum.Pass select r;
            if (passList.Count() == stepCheckModelList.Count())
            {
                return (int)FlowStateEnum.Pass;
            }
            var rejectList = from r in stepCheckModelList where r.State == (int)FlowStateEnum.Reject select r;
            if (rejectList.Count() > 0)
            {
                return (int)FlowStateEnum.Reject;
            }
            return (int)FlowStateEnum.Progress;
        }
    }
}