using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using LeaRun.Repository;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 考评模板控制器
    /// </summary>
    public class PM_AssessTemplateController : PublicController<PM_AssessTemplate>
    {
        private PM_AssessTemplateBll pm_templatebll = new PM_AssessTemplateBll();
        public JsonResult GetTemplateDetailGridPageJson(string atid)
        {
            List<PM_AssessTemplateDetail> list = pm_templatebll.GetAssessTemplateDetailList(atid);
            return Json(list, JsonRequestBehavior.AllowGet);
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
        public  ActionResult SubmitDetailForm(PM_AssessTemplateDetail entity)
        {
            //try
            //{
            //    IDatabase database = DataFactory.Database();
            //    //DbTransaction isOpenTrans = database.BeginTrans();
            //    //database.Insert(entity, isOpenTrans);
            //    //database.FindEntity<PM_AssessTemplateDetail>(KeyValue);
                
                int IsOk = 0;
                string Message = entity.id.Substring(0, 3) == "new" ? "新增成功。" : "编辑成功。";
            //    if (!string.IsNullOrEmpty(entity.id) && entity.id.Substring(0, 3) != "new")
            //    {
            //        PM_AssessTemplateDetail Oldentity = database.FindEntity<PM_AssessTemplateDetail>("id", entity.id); ;//获取没更新之前实体对象
            //        entity.Modify(entity.id);
            //        IsOk = database.Update(entity);
            //        //Base_SysLogBll.Instance.WriteLog(IsOk, entity, Oldentity, entity.id.ToString(), Message);
            //    }
            //    else
            //    {
            //        entity.Create();
            //        IsOk = database.Insert(entity);

            //        //this.WriteLog(IsOk, entity, null, KeyValue, Message);
            //    }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            //}
            //catch (Exception ex)
            //{
            //    //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
            //    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            //}
           
        }



        /// <summary>
        /// 批量提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SaveDetailAll(string KeyValue, PM_AssessTemplate entity, string BuildFormJson) 
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "修改成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    database.Delete<PM_AssessTemplateDetail>("atid", KeyValue, isOpenTrans);
                    entity.Modify(KeyValue); 
                    database.Update(entity, isOpenTrans);
                }
                else
                {
                    entity.Create();
                 
                    database.Insert(entity, isOpenTrans);
                }
                List<PM_AssessTemplateDetail> atdList = BuildFormJson.JonsToList<PM_AssessTemplateDetail>();
                //int index = 1;
                foreach (PM_AssessTemplateDetail row in atdList)
                {
                    //if (!string.IsNullOrEmpty(poorderentry.ItemCode))
                    //{
                        //poorderentry.SortCode = index;
                        //poorderentry.Create();
                        // poorderentry.POOrderId = entity.POOrderId;
                        row.Create();
                        row.atid = entity.atid;
                        database.Insert(row, isOpenTrans);
                        //index++;
                    //}
                }
                database.Commit();
                string JsonMessage = "{ Success : true, Code : \"1\", Message : \"" + Message + "\", OtherInfo : \"" + entity.atid + "\" }";
                return Content(JsonMessage);
                //return Content(new JsonMessage { Success = true, Code = "1", Message = Message, OtherInfo = entity.atid }.ToString()); 
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



        ///// <summary>
        ///// 删除一条明细数据
        ///// </summary>
        ///// <param name="KeyValue">主键值</param>
        ///// <returns></returns>
        //[HttpPost]
        //[ManagerPermission(PermissionMode.Enforce)]
        //public virtual ActionResult DetailDelete(PM_AssessTemplateDetail entity)
        //{
        //    //string[] array = id.Split(',');
        //    try
        //    {
        //        IDatabase database = DataFactory.Database();
        //        var Message = "删除失败。";
        //        int IsOk = 0;
        //        IsOk = database.Delete(entity);
        //        //IsOk = repositoryfactory.Repository().Delete(array);
        //        if (IsOk > 0)
        //        {
        //            Message = "删除成功。";
        //        }
        //        WriteLog(IsOk, entity.id, Message);
        //        return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        WriteLog(-1, entity.id, "操作失败：" + ex.Message);
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}


        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public virtual ActionResult DetailDelete(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;   
                RepositoryFactory<PM_AssessTemplateDetail> repositoryfactory = new RepositoryFactory<PM_AssessTemplateDetail>();
                IsOk = repositoryfactory.Repository().Delete(array);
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