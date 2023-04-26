using System;
using System.Collections.Generic;
using System.Web.Mvc;
using LeaRun.Utilities;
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
    }
}
