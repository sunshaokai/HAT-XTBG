//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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
    public class Flow_FormContentStepCheckBll : RepositoryFactory<Flow_FormContentStepCheck>
    {
        public bool Create(Flow_FormContentStepCheck model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                Flow_FormContentStepCheck entity = new Flow_FormContentStepCheck();
                entity.Id = model.Id;
                entity.ContentId = model.ContentId;
                entity.StepId = model.StepId;
                entity.State = model.State;
                entity.StateFlag = model.StateFlag;
                entity.CreateTime = model.CreateTime;
                entity.IsEnd = model.IsEnd;
                entity.IsCustom = model.IsCustom;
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

        public bool Edit(Flow_FormContentStepCheck model, Flow_FormContentStepCheckState modelState)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                Flow_FormContentStepCheck entity = new Flow_FormContentStepCheck();
                entity.Id = model.Id;
                entity.ContentId = model.ContentId;
                entity.StepId = model.StepId;
                entity.State = model.State;
                entity.StateFlag = model.StateFlag;
                entity.CreateTime = model.CreateTime;
                entity.IsEnd = model.IsEnd;
                entity.IsCustom = model.IsCustom;
                IsOk = database.Update(entity, isOpenTrans);
                database.Commit();
                string id = CommonHelper.GetGuid;
                Flow_FormContentStepCheckHistory entityHistory = new Flow_FormContentStepCheckHistory();
                entityHistory.Id = id;
                entityHistory.ContentId = model.ContentId;
                entityHistory.StepId = model.StepId;
                entityHistory.State = model.State;
                entityHistory.StateFlag = model.StateFlag;
                entityHistory.CreateTime = DateTimeHelper.Now;
                entityHistory.IsEnd = model.IsEnd;
                entityHistory.IsCustom = model.IsCustom;
                IsOk = database.Insert(entityHistory, isOpenTrans);
                database.Commit();
                Flow_FormContentStepCheckStateHistory entityStateHistory = new Flow_FormContentStepCheckStateHistory();
                entityStateHistory.Id = modelState.Id;
                entityStateHistory.StepCheckId = id;
                entityStateHistory.UserId = modelState.UserId;
                entityStateHistory.CheckFlag = modelState.CheckFlag;
                entityStateHistory.Reamrk = modelState.Reamrk;
                entityStateHistory.TheSeal = modelState.TheSeal;
                entityStateHistory.CreateTime = DateTimeHelper.Now;
                entityStateHistory.ArrivalTime = DateTimeHelper.Now;
                entityStateHistory.LookTime = DateTimeHelper.Now;
                IsOk = database.Insert(entityStateHistory, isOpenTrans);

                database.Commit();
                return true;

            }
            catch (Exception)
            {
                database.Rollback();
                return false;
            }
        }
        public List<Flow_FormContentStepCheck> GetListByFormId(string formId, string contentId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from Flow_FormContentStepCheck a left join Flow_Step b on a.StepId=b.Id where b.FormId='"+formId+"' and a.ContentId='"+contentId+ "' order by sort ");
            return Repository().FindListBySql(strSql.ToString());
        }

        public void ResetCheckStateByFormCententId(string stepCheckId, string contentId, int checkState, int checkFlag)
        {
            string sql = string.Format(@"update Flow_FormContentStepCheck set State={2} where ContentId='{1}' and id<>'{0}'
                        update Flow_FormContentStepCheckState set CheckFlag = {3} where Id in (select Id from Flow_FormContentStepCheckState where StepCheckId in
	                    (
                            select Id from Flow_FormContentStepCheck where ContentId = '{1}' and id!= '{0}'
	                    ))", stepCheckId, contentId, checkState, checkFlag);

            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
        }
    }
}