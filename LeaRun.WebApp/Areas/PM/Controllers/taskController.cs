using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using LongbooGantt.handler;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// task控制器
    /// </summary>
    public class taskController : PublicController<task>
    {
        taskBll taskbll = new taskBll();
        PM_PlanBll pm_planbll = new PM_PlanBll();
        PM_PlanReportBll pm_planreportbll = new PM_PlanReportBll();
        public ActionResult ReportListJson(string taskid, string ppid, string planid, string ptid, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = pm_planreportbll.GetList(taskid, ppid, planid, ptid);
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

        //public ActionResult readMppJson(string url)
        //{
        //    string prjFileName = Server.MapPath(Request.QueryString["filepath"]);            
        //    MppHandle mpp = new MppHandle();
        //    DataTable dt = mpp.ReadMPPToDataTable(prjFileName);
        //    var JsonData = new
        //    {
        //        rows = dt,
        //    };
        //    return Content(JsonData.ToJson());
        //}

        public ActionResult GetTaskList(string planid, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = pm_planreportbll.GetTaskList(planid);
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
        public ActionResult RemindListJson()
        {
            try
            {
                DataTable ListData = pm_planreportbll.GetRemindList();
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

        public ActionResult LateRemindListJson()
        {
            try
            {
                DataTable ListData = pm_planreportbll.GetLateRemindList();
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

        public virtual ActionResult Warning()
        {
            return View();
        }

        public virtual ActionResult WarningForm()
        {
            return View();
        }
        public virtual ActionResult ZrrForm()
        {
            return View();
        }
        public virtual ActionResult ModelDetail()
        {
            return View();
        }
        public virtual ActionResult Uploadify()
        {
            
            return View();
        }
        public virtual ActionResult ReportDetail()
        {
            return View();
        }
        public virtual ActionResult ReportEditForm()        {
           
            return View();
        }
        public virtual ActionResult Remind()
        {
            return View();
        }
        public virtual ActionResult LateRemind()
        {
            return View();
        }
        public virtual ActionResult TaskForm()
        {
            return View();
        }
        public virtual ActionResult ModelIndex()
        {
            return View();
        }
        /// <summary>
        /// 总计划进度执行列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult TreeGridListJson(string id)
        {
            List<task> ListData = taskbll.GetList(id);
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": [");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]}");
            return Content(sb.ToString());
        }
        //int lft = 1, rgt = 1000000;
        public string TreeGridJson(List<task> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<task> ChildNodeList = ListData.FindAll(t => t.parent_id == Convert.ToInt32(ParentId));
            if (ChildNodeList.Count > 0) { index++; }
            foreach (task entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                bool isLeaf = ListData.Count<task>(t => t.parent_id == Convert.ToInt32(entity.id)) == 0 ? true : false;
                strJson = strJson.Insert(1, "\"isLeaf_o\":" + isLeaf.ToString().ToLower() + ",");//isLeaf字段已存在
                strJson = strJson.Insert(1, "\"expanded\":true,");
                //strJson = strJson.Insert(1, "\"lft\":" + lft++ + ",");
                //strJson = strJson.Insert(1, "\"rgt\":" + rgt-- + ",");
                ///0--进度进行中且未延误，1--进度按时完成，2--进度延迟完成，3--进度延误未完成，4--进度延迟开始
                string status = "0";

                if (entity.start_date.HasValue && entity.end_date.HasValue && entity.percent_done.HasValue)
                {
                    //4--进度延迟开始
                    if (DateTime.Today > entity.start_date.Value.Date && DateTime.Today <= entity.end_date.Value.Date && entity.percent_done == 0)
                    {
                        status = "4";
                    }
                    //进度进行中且未延误
                    else if (DateTime.Today <= entity.end_date.Value.Date && entity.percent_done < 100)
                    {
                        status = "0";
                    }
                    //进度按时完成
                    else if (entity.baseline_end_date.HasValue && entity.baseline_end_date.Value.Date <= entity.end_date.Value.Date && entity.percent_done == 100)
                    {
                        status = "1";
                    }
                    //进度延迟完成
                    else if ((entity.baseline_end_date.HasValue && entity.baseline_end_date.Value.Date > entity.end_date.Value.Date && entity.percent_done == 100) || (!entity.baseline_end_date.HasValue && entity.percent_done == 100))
                    {
                        status = "2";
                    }
                    //3--进度延误未完成
                    else if (DateTime.Today > entity.end_date.Value.Date && entity.percent_done < 100)
                    {
                        status = "3";
                    }
                }
                
                strJson = strJson.Insert(1, "\"status\":" + status + ",");
                sb.Append(strJson);
                sb.Append(TreeGridJson(ListData, index, entity.id.ToString()));
            }
            return sb.ToString().Replace("}{", "},{");
        }

        public virtual ActionResult SubmitReportForm(task entity, PM_PlanReport reportentity, string ppid, int taskid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            List<DbParameter> parameter = new List<DbParameter>();
            string fujianId = Request.Form["fujianid"];
            try
            {
                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                string Message = "汇报成功";
                string id = CommonHelper.GetGuid;
                //DataTable dt = database.FindTableBySql("select * from taskplan where zjhppid='" + ppid + "'");
                parameter.Add(DbFactory.CreateDbParameter("@zjhppid", ppid));
                DataTable dt = database.FindTableBySql("select * from taskplan where zjhppid=@zjhppid",parameter.ToArray());
                parameter = new List<DbParameter>();
                if (dt.Rows.Count > 0)
                {
                    if (entity.baseline_start_date == null && entity.baseline_end_date == null)
                    {
                        strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,CreateUserId,CreateUserName)
                                        values('" + id + "','" + dt.Rows[0]["id"] + "','" + dt.Rows[0]["ppid"] + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                        
                    }
                    if (entity.baseline_start_date != null && entity.baseline_end_date == null)
                    {
                        strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,CreateUserId,CreateUserName)
                                        values('" + id + "','" + dt.Rows[0]["id"] + "','" + dt.Rows[0]["ppid"] + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
                    if (entity.baseline_start_date == null && entity.baseline_end_date != null)
                    {
                        strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,baseline_end_date,CreateUserId,CreateUserName)
                                        values('" + id + "','" + dt.Rows[0]["id"] + "','" + dt.Rows[0]["ppid"] + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
                    if (entity.baseline_start_date != null && entity.baseline_end_date != null)
                    {
                        strSql.Append(@"insert into PM_PlanReportMonth (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,baseline_end_date,CreateUserId,CreateUserName)
                                        values('" + id + "','" + dt.Rows[0]["id"] + "','" + dt.Rows[0]["ppid"] + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                    }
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
                    strSql.Append(@" where ppid='" + dt.Rows[0]["ppid"] + "'");//更新taskPlan表完成率、实际开始、结束时间
                }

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
                strSql.Append(@" where ppid='" + entity.ppid + "'");//更新task表完成率、实际开始、结束时间

                if (entity.baseline_start_date == null && entity.baseline_end_date == null)
                {
                    strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,CreateUserId,CreateUserName)
                                     values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                }
                if (entity.baseline_start_date != null && entity.baseline_end_date == null)
                {
                    strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,CreateUserId,CreateUserName)
                                    values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                }
                if (entity.baseline_start_date == null && entity.baseline_end_date != null)
                {
                    strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,baseline_end_date,CreateUserId,CreateUserName)
                                    values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                }
                if (entity.baseline_start_date != null && entity.baseline_end_date != null)
                {
                    strSql.Append(@"insert into PM_PlanReport (id,taskid,ppid,reportcontent,percent_done,baseline_start_date,baseline_end_date,CreateUserId,CreateUserName)
                                     values('" + id + "','" + reportentity.taskid + "','" + reportentity.ppid + "','" + reportentity.reportcontent + "','" + reportentity.percent_done + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_start_date) + "','" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", reportentity.baseline_end_date) + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");
                }
                if (fujianId != "")
                {
                    strSql.Append(@"update Base_NetworkFile set TargetId='" + id + "' where NetworkFileId in (" + fujianId + ")");
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, entity, null, ppid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, ppid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SubmitReportEditForm(task entity, PM_PlanReport reportentity, string ppid, string reportid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            //List<DbParameter> parameter = new List<DbParameter>();
            string fujianId = Request.Form["fujianid"];
            try
            {
                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                string Message = "汇报成功";
                string id = CommonHelper.GetGuid;

                DataTable dt = database.FindTableBySql("select * from taskplan where zjhppid='" + ppid + "'");
                if (dt.Rows.Count > 0)
                {
                    strSql.Append(@"update taskPlan set percent_done='"+entity.percent_done+"'");                    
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
                    strSql.Append(@" where ppid='" + dt.Rows[0]["ppid"] + "'");//更新taskPlan表完成率、实际开始、结束时间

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
                    strSql.Append(@" where id='" + reportid + "'");//跟新汇报表
                }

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
                strSql.Append(@" where ppid='" + entity.ppid + "'");//更新task表完成率、实际开始、结束时间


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
                strSql.Append(@" where id='" + reportid + "'");//跟新汇报表
                if (fujianId != "")
                {
                    strSql.Append(@"update Base_NetworkFile set TargetId='" + reportid + "' where NetworkFileId in (" + fujianId + ")");
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, entity, null, ppid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, ppid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SubmitWarningForm(PM_Warning entity, string ppid, string warninguserid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                int IsOk = 0;
                string Message = "设置成功";
                string[] taskArray = entity.ppid.Split(',');
                StringBuilder strSql = new StringBuilder();
                string[] userArray = entity.warninguserid.Substring(0, entity.warninguserid.Length - 1).Split(',');
                for (int j = 0; j < taskArray.Length; j++)
                {
                    string taskppid = taskArray[j];
                    task taskentity = repositoryfactory.Repository().FindEntity(taskppid);
                    int parentid = Convert.ToInt32(taskentity.id);
                    strSql.Append(@"update task set warning_days='" + entity.warningdays + "' where ppid='" + taskArray[j] + "'");//预警天数

                    DataTable dt = database.FindTableBySql("select * from task where parent_id=" + parentid);
                    if (dt.Rows.Count > 0)
                    {
                    }
                    else
                    {
                        for (int i = 0; i < userArray.Length; i++)
                        {
                            strSql.Append(@"insert into PM_Warning(taskid,ppid,warningtype,warningdays,warninguserid)values('" + entity.taskid + "','" + taskArray[j] + "','" + entity.warningtype + "','" + entity.warningdays + "','" + userArray[i] + "')");
                        }
                    }

                }
                database.ExecuteBySql(strSql, isOpenTrans);
                IsOk = 1;
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SubmitZrrForm(PM_Warning entity, string ppid, string warninguserid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                int IsOk = 0;
                string Message = "设置成功";
                string[] taskArray = entity.ppid.Split(',');
                StringBuilder strSql = new StringBuilder();
                string[] userArray = entity.warninguserid.Substring(0, entity.warninguserid.Length - 1).Split(',');
                for (int j = 0; j < taskArray.Length; j++)
                {
                    string taskppid = taskArray[j];
                    task taskentity = repositoryfactory.Repository().FindEntity(taskppid);
                    int parentid = Convert.ToInt32(taskentity.id);
                    DataTable dt = database.FindTableBySql("select * from task where parent_id=" + parentid);
                    if (dt.Rows.Count > 0)
                    {
                    }
                    else
                    {
                        /*
                        DataTable dt1 = database.FindTableBySql("select * from Base_User where UserId='" + warninguserid.Substring(0, warninguserid.Length - 1) + "'");
                        string realname = dt1.Rows[0]["Realname"].ToString();
                        strSql.Append(@"update task set zrr='" + warninguserid.Substring(0, warninguserid.Length - 1) + "',realname='" + realname + "' where ppid='" + taskppid + "'");
                        */
                        /**/
                        string realname = "";
                        for (int i = 0; i < userArray.Length; i++)
                        {
                            DataTable dt1 = database.FindTableBySql("select * from Base_User where UserId='" + userArray[i] + "'");
                            realname += dt1.Rows[0]["Realname"].ToString() + ",";
                        }
                        if (!string.IsNullOrEmpty(realname))
                        {
                            realname = realname.Substring(0, realname.Length - 1);
                        }
                        strSql.Append(@"update task set zrr='" + entity.warninguserid.Substring(0, entity.warninguserid.Length - 1) + "',realname='" + realname + "' where ppid='" + taskppid + "'");
                        
                        /*
                        string realname = "";
                        for (int i = 0; i < userArray.Length; i++)
                        {
                            DataTable dt1 = database.FindTableBySql("select * from Base_User where UserId='" + userArray[i] + "'");
                            realname = dt1.Rows[0]["Realname"].ToString();
                            strSql.Append(@"update task set zrr='" + userArray[i] + "',realname='" + realname + "' where ppid='" + taskppid + "'");
                        }
                        */
                    }
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                IsOk = 1;
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult ProjectListJson(string statusremark)
        {
            DataTable ListData = pm_planbll.GetProjectList(statusremark);
            return Content(ListData.ToJson());
        }
        public ActionResult ProjectMonthListJson()
        {
            DataTable ListData = pm_planbll.GetMonthProjectList();
            return Content(ListData.ToJson());
        }

        public ActionResult PlanMonthListJson(string ptid)
        {
            IDatabase database = DataFactory.Database();
            try
            {
                DataTable dt = database.FindTableBySql("select * from PM_PlanMonth where ptid='" + ptid + "'");
                return Content(dt.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.StackTrace);
            }
        }

        public virtual ActionResult SetReportForm(string KeyValue)
        {
            PM_PlanReport entity = new PM_PlanReport();
            RepositoryFactory<PM_PlanReport> repositoryfactory = new RepositoryFactory<PM_PlanReport>();
            entity = repositoryfactory.Repository().FindEntity(KeyValue);
            return Content(entity.ToJson());
        }

        public ActionResult GetProjectId(string ppid)
        {
            IDatabase database = DataFactory.Database();
            try
            {
                StringBuilder strSql = new StringBuilder();
                DataTable dt = database.FindTableBySql("select * from task where ppid='" + ppid + "'");
                string pid = dt.Rows[0]["pid"].ToString();

                return Content(pid);
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }  
    }
}