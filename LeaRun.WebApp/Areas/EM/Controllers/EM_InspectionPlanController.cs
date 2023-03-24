using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
  
    /// <summary>
    /// EM_InspectionPlan[消防巡检-巡检计划]控制器
    /// </summary>
    public class EM_InspectionPlanController : PublicController<EM_InspectionPlan>
    {
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="shigong"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [LoginAuthorize]
        [ValidateInput(false)]
       
        public ActionResult SubmitFormNew(List<EM_InspectionPlanPoint> sub,string sube,  string KeyValue)
        {
            //EM_InspectionPlan entity,
            List<EM_InspectionPlanPoint> subs = JsonHelper.JonsToList<EM_InspectionPlanPoint>(sube);
           // List<EM_InspectionPlanPoint> subs = new List<EM_InspectionPlanPoint>();
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                if (subs != null)
                {
                    foreach (EM_InspectionPlanPoint sg in subs)
                    {
                        sg.Create();
                       
                        sg.inspectionplanid = KeyValue;
                    }
                    database.Insert<EM_InspectionPlanPoint>(subs, isOpenTrans);
                }
                database.Commit();
                // this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = "", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
               // this.WriteLog(-1, "", null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult GetInspectionPlanSelect()
        {
            List<EM_InspectionPlan> list = DataFactory.Database().FindList<EM_InspectionPlan>();
            return Content(list.ToJson());
        }
        public ActionResult FormPlan()
        {
            return View();
        }
        EM_InspectionPlanPointBll tEM_InspectionPlanPointBll = new EM_InspectionPlanPointBll();
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public  ActionResult DeleteInfo(string KeyValue)
        {
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
               
                //直接删除
                IsOk = repositoryfactory.Repository().Delete(KeyValue);
                if (IsOk > 0)
                 {
                      Message = "删除成功。";
                 }
                tEM_InspectionPlanPointBll.DeleteByinspectionplanid(KeyValue);
                WriteLog(IsOk, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
 
    }
}