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
    /// taskPlan控制器
    /// </summary>
    public class taskPlanController : PublicController<taskPlan>
    {
        taskPlanBll tpbll = new taskPlanBll();
        public ActionResult GridPageListJson(string pid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tpbll.GetTaskList(pid);
                ListData.Columns.Add("status", Type.GetType("System.String"));
               
                foreach (DataRow dr in ListData.Rows)                {
                    
                    
                    int status = 0;

                    //进度进行中且未延误
                    if (DateTime.Today <= Convert.ToDateTime(dr["end_date"]) && Convert.ToInt32( dr["percent_done"]) < 100)
                    {
                        status = 0;
                    }
                    //进度按时完成
                    else if (DateTime.Today <= Convert.ToDateTime(dr["end_date"]) && Convert.ToInt32(dr["percent_done"]) == 100)
                    {
                        status = 1;
                    }
                    //进度延迟完成
                    else if (DateTime.Today > Convert.ToDateTime(dr["end_date"]) && Convert.ToInt32(dr["percent_done"]) == 100)
                    {
                        status = 2;
                    }
                    //3--进度延误未完成
                    else if (DateTime.Today > Convert.ToDateTime(dr["end_date"]) && Convert.ToInt32(dr["percent_done"]) < 100)
                    {
                        status = 3;
                    }
                    dr["status"] = status;                 
                }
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
    }
}