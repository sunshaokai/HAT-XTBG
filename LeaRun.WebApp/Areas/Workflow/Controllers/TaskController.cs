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
        /// 发起流程列表
        /// </summary>
        /// <returns></returns>
        public ActionResult StartTaskListJson()
        {
            System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);

            dt_task.Columns.Add("NoNew", typeof(string));
            for (int i = 0; i < dt_task.Rows.Count; i++)
			{
                if (i >= 10)
                {
                    dt_task.Rows[i]["NoNew"] = "0" + i;
                }
                else
                {
                    dt_task.Rows[i]["NoNew"] = "00" + i;
                }
			}
               
            return Content(dt_task.ToJson());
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

       
         ///// <summary>
         ///// 代办列表(指定流程专用)
         ///// </summary>
         ///// <param name="fk_flow">流程编号</param>
         ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNo(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = BP.WF.Dev2Interface.DB_GenerEmpWorksOfDataTable(userNo, flowNo);

            return Content(dt.ToJson());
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
        /// 在途工作
        /// </summary>
        /// <returns></returns>
        public ActionResult GenerRuningListJson()
        {
            //获取在途工作。
            System.Data.DataTable dt = null;
            if (BP.Sys.SystemConfig.AppSettings["IsAddCC"] == "1")
                dt = BP.WF.Dev2Interface.DB_GenerRuning();
            else
                dt = BP.WF.Dev2Interface.DB_GenerRuningAndCC();

            string path = this.Request.ApplicationPath;
            // 输出结果

            return Content(dt.ToJson());
        }

          ///// <summary>
         ///// 在图列表(指定流程专用)
         ///// </summary>
         ///// <param name="fk_flow">流程编号</param>
         ///// <returns></returns>
        public ActionResult GenerRuningListJsonWithFlowNo(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //获取在途工作。
            System.Data.DataTable dt = null;
            if (BP.Sys.SystemConfig.AppSettings["IsAddCC"] == "1")
                dt = BP.WF.Dev2Interface.DB_GenerRuning(userNo, flowNo);
            else
                dt = BP.WF.Dev2Interface.DB_GenerRuningAndCC(flowNo);

            string path = this.Request.ApplicationPath;
            // 输出结果

            return Content(dt.ToJson());

        }
        /// <summary>
        /// 流程列表
        /// </summary>
        /// <returns></returns>
        public ActionResult FlowListJson()
        {

            FlowSorts fss = new FlowSorts();
            fss.RetrieveAll();
            Flows fls = new Flows();
            fls.RetrieveAll();            

            List<OneFlow> listFlow = new List<OneFlow>();
            foreach (FlowSort fs in fss)
            {
                OneFlow aflow = new OneFlow();
                aflow.No = fs.No+"F";
                aflow.Name = fs.Name;
                aflow.icon = "ui-icon-folder-open";
                if (fs.ParentNo == "0")
                {
                    aflow.parentid = "0";
                }
                else
                {
                    aflow.parentid = fs.ParentNo + "F";
                }
                
                aflow.isflow = false;
                aflow.expanded = true;
                listFlow.Add(aflow);
                
            }
            foreach (Flow fl in fls)
            {
                OneFlow aflow = new OneFlow();
                aflow.No = fl.No;
                aflow.Name = fl.Name;
                aflow.parentid = fl.FK_FlowSort + "F";
                aflow.isflow = true;
                aflow.expanded = true;
                aflow.icon = "ui-icon-document";
                listFlow.Add(aflow);
            }
            foreach (OneFlow a in listFlow)
            {
                a.isleaf = !listFlow.Exists(t => (t.parentid == a.No ));
                a.level = getLevel(a,listFlow); 
            }

            //构建jqgrid树            
            List<OneFlow> FlowTree = new List<OneFlow>();
            List<OneFlow> root = findRoot(listFlow);
            foreach (OneFlow a in root)
            {
                FlowTree.Add(a);
                int idx = root.IndexOf(a);
                List<OneFlow> childs =  findChildAtNode(a, listFlow);
                if (childs.Count>0)
                {
                    FlowTree.AddRange(childs);
                }

            }

            return Content(FlowTree.ToJson());
        }
        //string keywords, string zgtz, JqGridParam jqgridparam)


        /// <summary>
        /// 流程查询
        /// </summary>
        /// <returns></returns>
        public ActionResult SearchIndex()
        {
            return View();
        }

        private class OneFlow
        {
            public string No;
            public string Name;
            public string parentid;
            public int level;
            public bool isleaf;
            public bool isflow;
            public bool expanded;
            public string icon;
        }

        private int getLevel(OneFlow a, List<OneFlow> listFlow)
        {
            int level = 0;
            OneFlow r = listFlow.Find(t => t.No == a.parentid);
            if (r != null)
            {
                level++;
                level += getLevel(r, listFlow);
            }
            return level;
        }

        private List<OneFlow>  findRoot(List<OneFlow> listFlow)
        {
            return listFlow.FindAll(t => t.parentid=="0");

        }
        private List<OneFlow> findChildAtNode(OneFlow a, List<OneFlow> listFlow)
        {
            List<OneFlow> allchilds = new List<OneFlow>();
            List<OneFlow> childs = listFlow.FindAll(t => t.parentid == a.No);
            foreach (OneFlow achild in childs)
            {

                allchilds.Add(achild);
                List<OneFlow> node = findChildAtNode(achild, listFlow);
                if (node.Count>0)
                {
                    allchilds.AddRange(node);
                }

            }

            return allchilds;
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
        public ActionResult getFlowListJson()
        {
            
            Flows fls = new Flows();
            fls.RetrieveAll();
            List<OneFlow> listFlow = new List<OneFlow>();
            foreach (Flow fl in fls)            {
               
                OneFlow aflow = new OneFlow();
                aflow.No = fl.No;
                aflow.Name = fl.Name;                
                listFlow.Add(aflow);
            }
            return Content(listFlow.ToJson());
        }

    }
}
