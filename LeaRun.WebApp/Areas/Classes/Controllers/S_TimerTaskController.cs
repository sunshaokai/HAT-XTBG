using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

using LeaRun.DataAccess.DbExpand;

namespace LeaRun.WebApp.Areas.Classes.Controllers
{
    /// <summary>
    /// S_TimerTask[定时任务表]控制器
    /// </summary>
    public class S_TimerTaskController : PublicController<S_TimerTask>
    {
        S_TimerTaskBll S_TimerTaskbll = new S_TimerTaskBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords,int taskState,string methodName, JqGridParam jqgridparam)
        {
            try
            {
                //初始化其它缓存对象
                AppCoreCache.GetInstance().InitAllList();
                List<S_TimerTask> tasks = AppCoreCache.GetInstance().GetSTimerTasks();

                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = S_TimerTaskbll.GetPageList(keywords,taskState,methodName, ref jqgridparam);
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
   
        //两个下拉框
        public ActionResult getMethodList(int  taskstate)
        {
            string sql = "select methodname FROM S_TimerTask ";
            if (taskstate!=0)
            {
                if (taskstate == 1)
                {
                    sql += "   where   taskstate='启用'";
                }
                if (taskstate == 2)
                {
                    sql += "   where   taskstate='已停用'";
                }
                
            }

            DataTable dataTableMethodName;
         
            List<string> list = new List<string>();
            dataTableMethodName= repositoryfactory.Repository().FindTableBySql(sql.Trim());
            HashSet<string> HSMethodName = new HashSet<string>();
           int  count = dataTableMethodName.Rows.Count;
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    HSMethodName.Add(dataTableMethodName.Rows[i][0].ToString());
                }
               

            }
            var ret = new
            {
                HSMethodName = HSMethodName
            };
            dataTableMethodName.Clear();
            //string  json = toJson(list);
            return Json(ret);
        }
        public ActionResult TimerTaskRun(string KeyValue)
        {
            S_TimerTask task = DataFactory.Database().FindEntityByWhere<S_TimerTask>(" and id='"+KeyValue+"'");
            if (task != null)
            {
                TimerTaskManager.GetInstance().TimeTaskRun(task);
            }
            return Json(new { IsSuccess = true, Message = "执行成功！" }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Index1()
        {  
            return View();
        }
        public ActionResult GridPageRunListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = S_TimerTaskbll.GetPageRunList(keywords, ref jqgridparam);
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

        public ActionResult Deleterecord()
        {
            string strJson = "";
            var edtime = DateTimeHelper.GetDateByAddMonth(-3);
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("DELETE S_TimerTask_Run  where EndTime <='{0}'", edtime));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                strJson = success.ToJson();
            }
            return Content(strJson);
            

        }
    }
}