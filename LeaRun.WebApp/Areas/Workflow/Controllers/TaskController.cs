using System;
using System.Collections.Generic;
using System.Web.Mvc;
using LeaRun.Utilities;
using BP.WF;
using System.Diagnostics;
using LeaRun.Business;
using System.Data;
namespace LeaRun.WebApp.Areas.Workflow.Controllers
{
    public class TaskController : Controller
    {
        Workflow_TaskBll tbll = new Workflow_TaskBll();
        //
        // GET: /Workflow/Task/

        public ActionResult Index()
        {


            return View();
        }
      
        /// <summary>
        /// 待办
        /// </summary>
        /// <returns></returns>
        public ActionResult Todo()
        {


            return View();
        }
        /// <summary>
        /// 桌面待办
        /// </summary>
        /// <returns></returns>
        public ActionResult TodoDesklist()
        {


            return View();
        }
        public ActionResult TodoDesklistIndex()
        {
            return View();
        }
        /// <summary>
        /// 代办列表
        /// </summary>
        /// <returns></returns>
        public ActionResult TodoListJson()
        {
            System.Data.DataTable dt = BP.WF.Dev2Interface.DB_GenerEmpWorksOfDataTable();

            return Content(dt.ToJson());
        }

        public ActionResult TodoListJsonOA()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                System.Data.DataTable dt = BP.WF.Dev2Interface.DB_GenerEmpWorksOfDataTable();
                int records = dt.Rows.Count;
                var JsonData = new
                {
                    total = records % 5 == 0 ? records / 5 : records / 5 + 1,
                    page = 1,
                    records = records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = dt
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult TodoDesklistOther(string id)
        {
            ViewBag.FlowId = id;
            return View();
        }

        /// <summary>
        /// 在途
        /// </summary>
        /// <returns></returns>
        public ActionResult GenerRuning()
        {


            return View();
        }
        
      
        /// <summary>
        /// 流程查询
        /// </summary>
        /// <returns></returns>
        public ActionResult SearchIndex()
        {
            return View();
        }

       

        /// <summary>
        /// 已完成流程
        /// </summary>
        /// <returns></returns>
        public ActionResult FlowComplete()
        {
            return View();
        }


        /// <summary>
        /// 已完成流程list
        /// </summary>
        /// <param name="flowNo">流程编号</param>
        /// <param name="jqgridparam">jqgrid参数</param>    
        /// <returns></returns>
        public ActionResult FlowCompleteListJson(string flowNo, JqGridParam jqgridparam, string ptid)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tbll.GetFlowCompletePageList(flowNo, ref jqgridparam, ptid);
                //jqgridparam.records = ListData.Rows.Count;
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

       

        /// <summary>
        /// 已完成流程list
        /// </summary>
        /// <param name="flowNo">流程编号</param>
        /// <param name="jqgridparam">jqgrid参数</param>    
        /// <returns></returns>
        public ActionResult FlowCompleteListJsonWithSearch(string flowNo, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tbll.GetFlowCompletePageList(flowNo, keywords, ref jqgridparam);
                //jqgridparam.records = ListData.Rows.Count;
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
