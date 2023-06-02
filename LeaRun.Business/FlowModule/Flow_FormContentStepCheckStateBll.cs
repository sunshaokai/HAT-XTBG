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
    public class Flow_FormContentStepCheckStateBll : RepositoryFactory<Flow_FormContentStepCheckState>
    {
        public bool Create(Flow_FormContentStepCheckState model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                Flow_FormContentStepCheckState entity = new Flow_FormContentStepCheckState();
                entity.Id = model.Id;
                entity.StepCheckId = model.StepCheckId;
                entity.UserId = model.UserId;
                entity.CheckFlag = model.CheckFlag;
                entity.Reamrk = model.Reamrk;
                entity.TheSeal = model.TheSeal;
                entity.CreateTime = model.CreateTime;
                entity.ArrivalTime = model.ArrivalTime;
                entity.LookTime = model.LookTime;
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
        public bool Edit(Flow_FormContentStepCheckState model)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                Flow_FormContentStepCheckState entity = new Flow_FormContentStepCheckState();
                entity.Id = model.Id;
                entity.StepCheckId = model.StepCheckId;
                entity.UserId = model.UserId;
                entity.CheckFlag = model.CheckFlag;
                entity.Reamrk = model.Reamrk;
                entity.TheSeal = model.TheSeal;
                entity.CreateTime = model.CreateTime;
                entity.ArrivalTime = model.ArrivalTime;
                entity.LookTime = model.LookTime;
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

    }
}