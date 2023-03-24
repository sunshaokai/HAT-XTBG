using System;
using System.Collections.Generic;
using System.Web.Mvc;
using LeaRun.Utilities;
using BP.WF;
using System.Diagnostics;
using LeaRun.Business;
using System.Data;
using LeaRun.Business.OA;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OA_WFTaskController : Controller
    {
        Workflow_TaskBll tbll = new Workflow_TaskBll();
        OA_WFTaskBll oa_wftaskbll = new OA_WFTaskBll();
        /// <summary>
        /// 用于ThreeMoreIndex视图中流程审批饼图数据来源
        /// </summary>
        /// <param name="flowNo">流程编号</param>
        /// <param name="jqgridparam">jqgrid参数</param>    
        /// <returns></returns>
        public ActionResult FlowCompleteListJsonCount(string flowNo, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable dt = new DataTable();
                dt.Columns.Add("name", typeof(string));
                dt.Columns.Add("count", typeof(string));
                string[] strFlowNo = flowNo.Split(',');
                for (int i = 0; i < strFlowNo.Length; i++)
                {
                    DataTable ListData = tbll.GetFlowCompletePageList(strFlowNo[i].Split('|')[1], ref jqgridparam, "");
                    DataRow dr = dt.NewRow();
                    dr["name"] = strFlowNo[i].Split('|')[0];
                    dr["count"] = ListData.Rows.Count;
                    dt.Rows.Add(dr);
                }

                var JsonData = new
                {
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


        /// <summary>
        /// 已完成流程(首页展示)
        /// </summary>
        /// <returns></returns>
        public ActionResult FlowCompleteDisplay()
        {
            return View();
        }
        /// <summary>
        /// 代办列表
        /// </summary>
        /// <returns></returns>
        public ActionResult TodoListJsonOther(string id)
        {
            System.Data.DataTable dt = BP.WF.Dev2Interface.DB_GenerEmpWorksOfDataTable();
            DataView dv = dt.DefaultView;
            dv.RowFilter = "FK_Flow=" + id;
            return Content(dv.ToTable().ToJson());
        }
        /// <summary>
        /// 在途(用于首页展示)
        /// </summary>
        /// <returns></returns>
        public ActionResult GenerRuningDisplay()
        {
            return View();
        }

        ///// <summary>
        ///// 代办列表(指定流程专用)
        ///// </summary>
        ///// <param name="fk_flow">流程编号</param>
        ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNoCar(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = oa_wftaskbll.DB_GenerEmpWorksOfDataTableCar(userNo, flowNo);

            return Content(dt.ToJson());
        }

        ///// <summary>
        ///// 代办列表(指定流程专用)
        ///// </summary>
        ///// <param name="fk_flow">流程编号</param>
        ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNoMeet(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = oa_wftaskbll.DB_GenerEmpWorksOfDataTableMeet(userNo, flowNo);

            return Content(dt.ToJson());
        }

        ///// <summary>
        ///// 代办列表(指定流程专用)
        ///// </summary>
        ///// <param name="fk_flow">流程编号</param>
        ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNoCost(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = oa_wftaskbll.DB_GenerEmpWorksOfDataTableCost(userNo, flowNo);

            return Content(dt.ToJson());
        }

        ///// <summary>
        ///// 代办列表(指定流程专用)
        ///// </summary>
        ///// <param name="fk_flow">流程编号</param>
        ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNoFix(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = oa_wftaskbll.DB_GenerEmpWorksOfDataTableFix(userNo, flowNo);

            return Content(dt.ToJson());
        }
        ///// <summary>
        ///// 代办列表(指定流程专用)
        ///// </summary>
        ///// <param name="fk_flow">流程编号</param>
        ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNoSup(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = oa_wftaskbll.DB_GenerEmpWorksOfDataTableSup(userNo, flowNo);

            return Content(dt.ToJson());
        }

        ///// <summary>
        ///// 代办列表(指定流程专用)
        ///// </summary>
        ///// <param name="fk_flow">流程编号</param>
        ///// <returns></returns>
        public ActionResult TodoListJsonWithNoFlowNoCR(string flowNo)
        {
            string userNo = BP.Web.WebUser.No;
            //string fk_flow = id;
            System.Data.DataTable dt = oa_wftaskbll.DB_GenerEmpWorksOfDataTableCR(userNo, flowNo);

            return Content(dt.ToJson());
        }

        /// <summary>
        /// 抄送已完成流程(首页展示)
        /// </summary>
        /// <returns></returns>
        public ActionResult CCFlowCompleteDisplay()
        {
            return View();
        }

        public ActionResult CCFlowCCListData()
        {
            DataTable ListData = oa_wftaskbll.CCFlowCCListData();
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }
    }
}
