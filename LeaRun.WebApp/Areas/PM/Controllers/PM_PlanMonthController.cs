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
    /// PM_PlanMonth控制器
    /// </summary>
    public class PM_PlanMonthController : PublicController<PM_PlanMonth>
    {
        PM_PlanMonthBll ppmbll = new PM_PlanMonthBll();
        PM_PlanReportMonthBll pm_planreportmonthbll = new PM_PlanReportMonthBll();
        Base_UserBll base_userbll = new Base_UserBll();
        public virtual ActionResult PlanForm()
        {
            return View();
        }
        public virtual ActionResult PlanEditForm()
        {
            return View();
        }
        public virtual ActionResult ReportIndex()
        {
            return View();
        }
        public virtual ActionResult ReportDetail()
        {
            return View();
        }
        public virtual ActionResult MonthPlanReportDetail()
        {
            return View();
        }
        public virtual ActionResult ReportForm()
        {
            //string LoginProvider = ConfigHelper.AppSettings("LoginProvider");
            //string CurrentUser;
            //string CurrentDepartment;
            //try
            //{
            //    if (LoginProvider == "Cookie")
            //    {
            //        CurrentUser = CookieHelper.GetCookie("LoginUserKey");
            //        CurrentDepartment = CookieHelper.GetCookie("DepartmentSelectId");
            //    }
            //    else
            //    {
            //        CurrentUser = SessionHelper.Get("LoginUserKey").ToString();
            //        CurrentDepartment = CookieHelper.GetCookie("DepartmentSelectId");
            //    }
            //    if (CurrentUser == null)
            //    {
            //        throw new Exception("登录信息超时，请重新登录。");
            //    }

            //    ViewBag.formData = "formData: { LoginUserKey: \"" + CurrentUser + "\",DepartmentSelectId: \"" + CurrentDepartment + "\"},";

            //}
            //catch
            //{
            //    throw new Exception("登录信息超时，请重新登录。");
            //}
            return View();
        }
        public virtual ActionResult ReportFormListJson(string ppid)
        {
            IDatabase database = DataFactory.Database();
            try
            {
                DataTable dt = database.FindTableBySql("select * from taskPlan where ppid='" + ppid + "'");
                return Content(dt.ToJson());
            }
            catch (Exception )
            {
                return null;
            }
        }
        public virtual ActionResult ReportEditForm()
        {
            //string LoginProvider = ConfigHelper.AppSettings("LoginProvider");
            //string CurrentUser;
            //string CurrentDepartment;
            //try
            //{
            //    if (LoginProvider == "Cookie")
            //    {
            //        CurrentUser = CookieHelper.GetCookie("LoginUserKey");
            //        CurrentDepartment = CookieHelper.GetCookie("DepartmentSelectId");
            //    }
            //    else
            //    {
            //        CurrentUser = SessionHelper.Get("LoginUserKey").ToString();
            //        CurrentDepartment = CookieHelper.GetCookie("DepartmentSelectId");
            //    }
            //    if (CurrentUser == null)
            //    {
            //        throw new Exception("登录信息超时，请重新登录。");
            //    }

            //    ViewBag.formData = "formData: { LoginUserKey: \"" + CurrentUser + "\",DepartmentSelectId: \"" + CurrentDepartment + "\"},";

            //}
            //catch
            //{
            //    throw new Exception("登录信息超时，请重新登录。");
            //}
            return View();
        }
        public virtual ActionResult ZrrForm()
        {
            return View();
        }
        //public ActionResult ProjectListJson()
        //{
        //    DataTable ListData = ppmbll.GetProjectList();
        //    return Content(ListData.ToJson());
        //}

        public ActionResult ReportListJson(string taskid, string ppid, string planid, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = pm_planreportmonthbll.GetList(taskid, ppid, planid);
                var JsonData = new
                {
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

        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = ppmbll.GetPageList(keywords, ref jqgridparam);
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

        public virtual ActionResult SubmitPlanForm(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
            try
            {
                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                string Message = "编制成功";
                strSql.Append(@"delete from taskPlan where pid='" + KeyValue + "'");
                for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                {
                    string planname = Request.Form["planname" + i + ""];
                    if (planname != "" && planname != null)
                    {
                        string start_date = Request.Form["start_date" + i + ""];
                        string end_date = Request.Form["end_date" + i + ""];
                        string zrr = Request.Form["zrrid" + i + ""];
                        zrr = System.Text.RegularExpressions.Regex.Replace(zrr, "/", "");//有的zrr后面多出数个/  ,删掉
                        string realname = Request.Form["zrrname" + i + ""];
                        string zjhtaskid = Request.Form["taskid" + i + ""];
                        string zjhppid = Request.Form["ppid" + i + ""];
                        string percent_done = Request.Form["percent_done" + i + ""];
                        strSql.Append(@"insert into taskPlan (ppid,name,start_date,end_date,pid,zrr,realname,duration,zjhtaskid,zjhppid,percent_done)values('" + CommonHelper.GetGuid + "','" + planname + "','" + start_date + "','" + end_date + "','" + KeyValue + "','" + zrr + "','" + realname + "',datediff(day,'" + start_date + "','" + end_date + "')+1,'" + zjhtaskid + "','" + zjhppid + "','" + percent_done + "')");//datediff(day,'" + start_date + "','" + end_date + "')+1  是否要+1?  task表中工期有0天(start_date=end_date)
                    }
                }

                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;

                for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                {
                    string planname = Request.Form["planname" + i + ""];
                    if (planname != "" && planname != null)
                    {
                        string zrr = Request.Form["zrrid" + i + ""];
                        zrr = System.Text.RegularExpressions.Regex.Replace(zrr,"/","");//有的zrr后面多出数个/  ,删掉

                        //DataTable dt = database.FindTableBySql("select * from taskPlan where pid='" + KeyValue + "' and name='" + planname + "'");
                        DataTable dt = database.FindTableBySql(@"select * from ( select u.ppid,u.id,c.planname as planname from taskPlan u left join PM_PlanMonth c on c.planid = u.pid where u.pid='" + KeyValue + "' and u.name='" + planname + "') T where 1=1");
                        if (dt.Rows.Count > 0)
                        {
                            Base_User userentity = base_userbll.Repository().FindEntity(zrr);
                            int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookPlanMonth('http://" + Request.UrlReferrer.Authority + "/PM/PM_PlanMonth/ReportDetail?KeyValue=" + dt.Rows[0]["ppid"].ToString() + "&id=" + dt.Rows[0]["id"].ToString() + "');\" >【月计划： " + dt.Rows[0]["planname"].ToString() + " 】 新增任务【 " + planname + " 】</a>", "Self");
                        }
                    }
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SubmitReportForm(taskPlan entity, PM_PlanReportMonth reportentity, string ppid, int taskid, string zjhppid, string zjhtaskid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            try
            {
                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                string Message = "汇报成功";
                string id = CommonHelper.GetGuid;
                strSql.Append(@"update taskPlan set percent_done='" + entity.percent_done + "'");
                if (entity.baseline_start_date != null)
                {
                    strSql.Append(@",baseline_start_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_start_date) + "'");
                }
                else
                {
                    strSql.Append(@",baseline_start_date=null");
                }
                if (entity.baseline_end_date != null)
                {
                    strSql.Append(@",baseline_end_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_end_date) + "'");
                }
                else
                {
                    strSql.Append(@",baseline_end_date=null");
                }
                strSql.Append(@" where ppid='" + entity.ppid + "'");//更新taskPlan表完成率、实际开始、结束时间

                if (zjhtaskid != "" && zjhtaskid != null)
                {
                    strSql.Append(@"update task set percent_done='" + entity.percent_done + "'");
                    if (entity.baseline_start_date != null)
                    {
                        strSql.Append(@",baseline_start_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_start_date) + "'");
                    }
                    else
                    {
                        strSql.Append(@",baseline_start_date=null");
                    }
                    if (entity.baseline_end_date != null)
                    {
                        strSql.Append(@",baseline_end_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_end_date) + "'");
                    }
                    else
                    {
                        strSql.Append(@",baseline_end_date=null");
                    }
                    strSql.Append(@" where ppid='" + zjhppid + "'");//更新task表完成率、实际开始、结束时间
                }

                if (entity.baseline_start_date == null && entity.baseline_end_date == null)
                {
                    strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,CreateUserId,CreateUserName)
                                  values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    if (zjhtaskid != "" && zjhtaskid != null)
                    {
                        strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,CreateUserId,CreateUserName)
                                    values('" + id + "','" + zjhtaskid + "','" + zjhppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
                }
                if (entity.baseline_start_date != null && entity.baseline_end_date == null)
                {
                    strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,CreateUserId,CreateUserName)
                     values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','"
                               + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    if (zjhtaskid != "" && zjhtaskid != null)
                    {
                        strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,CreateUserId,CreateUserName)
                     values('" + id + "','" + zjhtaskid + "','" + zjhppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','"
                               + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
                }
                if (entity.baseline_start_date == null && entity.baseline_end_date != null)
                {
                    strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,baseline_end_date,CreateUserId,CreateUserName)
                      values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','"
                                + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    if (zjhtaskid != "" && zjhtaskid != null)
                    {
                        strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,baseline_end_date,CreateUserId,CreateUserName)
                                     values('" + id + "','" + zjhtaskid + "','" + zjhppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" 
                                               + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
                }
                if (entity.baseline_start_date != null && entity.baseline_end_date != null)
                {
                    strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,baseline_end_date,CreateUserId,CreateUserName)
                                    values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','"
                                              + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    if (zjhtaskid != "" && zjhtaskid != null)
                    {
                        strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,baseline_end_date,CreateUserId,CreateUserName)
                                     values('" + id + "','" + zjhtaskid + "','" + zjhppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','"
                                               + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
                }
                if (fujianId != "")
                {
                    strSql.Append(@"update Base_NetworkFile set TargetId='" + id + "' where NetworkFileId in (" + fujianId + ")");
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                //this.WriteLog(IsOk, entity, null, ppid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                //this.WriteLog(-1, entity, null, ppid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SubmitReportEditForm(taskPlan entity, PM_PlanReportMonth reportentity, string ppid, string reportid, string zjhppid, string zjhtaskid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            try
            {
                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                string Message = "汇报成功";
                string id = CommonHelper.GetGuid;
                strSql.Append(@"update taskPlan set percent_done='" + entity.percent_done + "'");
                if (entity.baseline_start_date != null)
                {
                    strSql.Append(@",baseline_start_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_start_date) + "'");
                }
                else
                {
                    strSql.Append(@",baseline_start_date=null");
                }
                if (entity.baseline_end_date != null)
                {
                    strSql.Append(@",baseline_end_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_end_date) + "'");
                }
                else
                {
                    strSql.Append(@",baseline_end_date=null");
                }
                strSql.Append(@" where ppid='" + entity.ppid + "'");//更新taskPlan表完成率、实际开始、结束时间
                if (zjhtaskid != "" && zjhtaskid != null)
                {
                    strSql.Append(@"update task set percent_done='" + entity.percent_done + "'");
                    if (entity.baseline_start_date != null)
                    {
                        strSql.Append(@",baseline_start_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_start_date) + "'");
                    }
                    else
                    {
                        strSql.Append(@",baseline_start_date=null");
                    }
                    if (entity.baseline_end_date != null)
                    {
                        strSql.Append(@",baseline_end_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", entity.baseline_end_date) + "'");
                    }
                    else
                    {
                        strSql.Append(@",baseline_end_date=null");
                    }
                    strSql.Append(@" where ppid='" + zjhppid + "'");//更新task表完成率、实际开始、结束时间

                    strSql.Append(@"update PM_PlanReport set reportcontent='" + reportentity.reportcontent + "',percent_done='" + reportentity.percent_done + "'");
                    if (entity.baseline_start_date != null)
                    {
                        strSql.Append(@",baseline_start_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "'");
                    }
                    else
                    {
                        strSql.Append(@",baseline_start_date=null");
                    }
                    if (entity.baseline_end_date != null)
                    {
                        strSql.Append(@",baseline_end_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "'");
                    }
                    else
                    {
                        strSql.Append(@",baseline_end_date=null");
                    }
                    strSql.Append(@" where id='" + reportid + "'");//更新总计划汇报表
                }

                strSql.Append(@"update PM_PlanReportMonth set reportcontent='" + reportentity.reportcontent + "',percent_done='" + reportentity.percent_done + "'");
                if (entity.baseline_start_date != null)
                {
                    strSql.Append(@",baseline_start_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "'");
                }
                else
                {
                    strSql.Append(@",baseline_start_date=null");
                }
                if (entity.baseline_end_date != null)
                {
                    strSql.Append(@",baseline_end_date='" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "'");
                }
                else
                {
                    strSql.Append(@",baseline_end_date=null");
                }
                strSql.Append(@" where id='" + reportid + "'");//更新月计划汇报表
                if (fujianId != "")
                {
                    strSql.Append(@"update Base_NetworkFile set TargetId='" + reportid + "' where NetworkFileId in (" + fujianId + ")");
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SetReportForm(string KeyValue)
        {
            PM_PlanReportMonth entity = new PM_PlanReportMonth();
            RepositoryFactory<PM_PlanReportMonth> repositoryfactory = new RepositoryFactory<PM_PlanReportMonth>();
            entity = repositoryfactory.Repository().FindEntity(KeyValue);
            return Content(entity.ToJson());
        }

        public virtual ActionResult Examine(PM_PlanMonth entity, string KeyValue, string status)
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
                    strSql.Append(@"update PM_PlanMonth set status='0' where planid='" + KeyValue + "';");
                }
                else
                {
                    strSql.Append(@"update PM_PlanMonth set status='1' where planid='" + KeyValue + "';");
                }
                database.ExecuteBySql(strSql, isOpenTrans);//复制任务表数据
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
    }
}