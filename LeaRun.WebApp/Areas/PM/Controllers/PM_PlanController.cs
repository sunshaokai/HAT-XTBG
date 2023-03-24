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
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 项目计划信息控制器
    /// </summary>
    public class PM_PlanController : PublicController<PM_Plan>
    {
        PM_PlanBll pp_bll = new PM_PlanBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pp_bll.GetPageList(keywords, ref jqgridparam);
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

        public virtual ActionResult SubmitFormVersion(PM_Plan entity, string ptid, int planidkey)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            PM_Plan pp = new PM_Plan();
            try
            {
                int IsOk = 0;
                string Message = "调整成功";
                //pp.planid = planidkey;
                //pp.DeleteMark = 0;
                //pp.ModifyDate = DateTime.Now;
                //pp.ModifyUserId = ManageProvider.Provider.Current().UserId;
                //pp.ModifyUserName = ManageProvider.Provider.Current().UserName;
                //IsOk = database.Update(pp, isOpenTrans);//更新旧数据
                //entity.Create();
                //IsOk = database.Insert(entity, isOpenTrans);//插入新数据

                DateTime createdate = DateTime.Now;
                string createname = ManageProvider.Provider.Current().UserName;
                string userid = ManageProvider.Provider.Current().UserId;
                StringBuilder strSql = new StringBuilder();

                PM_Plan Oldentity = repositoryfactory.Repository().FindEntity(planidkey);//版本调整，templateid沿用

                strSql.Append(@"update PM_Plan set CurrentMark=0 where planid='" + planidkey + "';");
                strSql.Append(@"insert into PM_Plan (ptid,version,versionremark,CreateDate,CreateUserName,CreateUserId,templateid)values('" + ptid + "','" + entity.version + "','" + entity.versionremark + "','" + createdate + "','" + createname + "','" + userid + "','" + Oldentity.templateid + "');");
                strSql.Append(@"SET IDENTITY_INSERT task ON;insert into task ([id],[end_date],[percent_done],[name],[priority],[baseline_start_date],[baseline_end_date],[parent_id],[duration],[duration_unit],[other_field],[pid]
      ,[start_date],[indexsort],[warning_type] ,[warning_days],[warning_important],[ptype],[isLeaf],[wbs])
 select [id],[end_date],[percent_done],[name],[priority],[baseline_start_date],[baseline_end_date],[parent_id],[duration],[duration_unit],[other_field],(Select SCOPE_IDENTITY()),[start_date],[indexsort],[warning_type] ,[warning_days],[warning_important],[ptype],[isLeaf],[wbs] from task where [pid]=" + planidkey);
                database.ExecuteBySql(strSql, isOpenTrans);//复制任务表数据
                IsOk = 1;

                database.Commit();
                this.WriteLog(IsOk, entity, null, ptid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, ptid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 计划审批
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public virtual ActionResult Examine(PM_Plan entity, string KeyValue, string status)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            PM_Plan pp = new PM_Plan();
            try
            {
                int IsOk = 0;
                string Message = "审批成功";
                StringBuilder strSql = new StringBuilder();
                if (status == "已审批")
                {
                    strSql.Append(@"update PM_Plan set status='0' where planid='" + KeyValue + "';");
                }
                else
                {
                    strSql.Append(@"update PM_Plan set status='1' where planid='" + KeyValue + "';");
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                IsOk = 1;
                database.Commit();
                this.WriteLog(IsOk, entity, null, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 导入计划模版到项目计划
        /// </summary>
        /// <param name="KeyValue">计划id</param>
        /// <param name="PlanTempleteId">计划模板id</param>
        /// <returns></returns>        
        [LoginAuthorize]
        public ActionResult ImportPlanTemplete(string KeyValue, string PlanTempleteId)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                database.Delete<task>("pid", KeyValue, isOpenTrans);
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"SET IDENTITY_INSERT task ON;
                            insert into task ([id],[end_date],[percent_done],[name],[priority],[baseline_start_date],[baseline_end_date],[parent_id],[duration],[duration_unit],[other_field],[pid]
                            ,[start_date],[indexsort],[warning_type] ,[warning_days],[warning_important],[ptype],[isLeaf],[wbs])
                             select [id],null,0,[name],1,null,null,[parent_id],null,'d',null,'" + KeyValue + "',null,[indexsort],null ,null,null,[ptype],[isLeaf],[wbs] from PM_PlanTempleteDetail where [ptid]='" + PlanTempleteId + "'");
                strSql.Append(@"update PM_Plan set templateid='" + PlanTempleteId + "' where planid='" + KeyValue + "';");//更新计划的模板ID
                database.ExecuteBySql(strSql, isOpenTrans);//复制任务表数据
                // PM_PlanTempleteDetail entity=database.FindEntity<PM_PlanTempleteDetail>(KeyValue);
                database.Commit();
            }
            catch (Exception )
            {
                database.Rollback();
            }
            return Content("");
        }

        public virtual ActionResult History()
        {
            return View();
        }

        public ActionResult HistoryGridPageListJson(string ptid)
        {
            IDatabase database = DataFactory.Database();
            try
            {
                //DataTable ListData = database.FindTableBySql("select * from PM_Plan where ptid='" + ptid + "'");
                DataTable ListData = database.FindTableBySql(@"select * from ( select u.planid ,					
                                                u.ptid ,					
                                                u.status ,					
                                                u.version ,				
                                                u.versionremark,                    
                                                u.CurrentMark ,					
                                                u.CreateDate ,					
                                                u.CreateUserName,				
                                                c.pname AS pname,
                                                u.WorkID from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where u.ptid='" + ptid + "') T where 1=1");
                var JsonData = new
                {
                    rows = ListData
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
    }
}