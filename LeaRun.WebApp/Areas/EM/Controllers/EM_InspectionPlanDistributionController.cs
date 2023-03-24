using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.MobileEntity;
using LeaRun.MobileBLL;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// EM_InspectionPlanDistribution[消防巡检-巡检计划分配]控制器
    /// </summary>
    public class EM_InspectionPlanDistributionController : PublicController<EM_InspectionPlanDistribution>
    {
        EM_InspectionPlanDistributionBll tEM_InspectionPlanDistributionBll = new EM_InspectionPlanDistributionBll();
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult InspectionPlanDistributionIndex(string id)
        {
            ViewBag.FlowID = id;
            return View("Index");
        }
        
        public ActionResult GridPageListJson(string keywords, string StartTime, string EndTime,string KindInfo, string FlowID, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionPlanDistributionBll.GetPageList(keywords, StartTime, EndTime, KindInfo,FlowID, ref jqgridparam);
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

        public ActionResult GetXJCSData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionPlanDistributionBll.GetXJCSData(DateTime.Now.Year);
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
        /// <summary>
        /// 审批中更改，单据状态
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult SetisinspectionState(string keyword, string state)
        {
            bool breturn= tEM_InspectionPlanDistributionBll.SetisinspectionState(keyword, state);
            return Content(breturn.ToString());
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormNew(string KeyValue)
        {
            EM_InspectionPlanDistribution entity = DataFactory.Database().FindEntity<EM_InspectionPlanDistribution>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }

            EM_InspectionPlan a = DataFactory.Database().FindEntityByWhere<EM_InspectionPlan>("  and id='" + entity.inspectionplanid + "'");
            string realname = "";
            foreach (var item in entity.userid.Split(','))
            {
                Base_User b = DataFactory.Database().FindEntityByWhere<Base_User>("  and userid='" + item + "'");
                realname += b.RealName + ",";
            }

            string strJson = entity.ToJson();

            strJson = strJson.Insert(1, "\"inspectionplanname\":\"" + a.inspectionplanname + "\",");
            strJson = strJson.Insert(1, "\"username\":\"" + realname.TrimEnd(',') + "\",");

            string xtryuserName = "";
            if (!string.IsNullOrEmpty(entity.xtryuserid))
            {
                foreach (string varid in entity.xtryuserid.Split(','))
                {
                    if (!string.IsNullOrEmpty(varid))
                    {
                        Base_User Nameuser = DataFactory.Database().FindEntity<Base_User>(varid);
                        xtryuserName += Nameuser.RealName + ",";
                    }

                }
                if (!string.IsNullOrEmpty(xtryuserName))
                {
                    xtryuserName = xtryuserName.Substring(0, xtryuserName.Length - 1);
                }
            }
            strJson = strJson.Insert(1, "\"xtryuserName\":\"" + xtryuserName + "\",");

            return Content(strJson);
        }
        EMInspectionPlanDistributionBLL mEMInspectionPlanDistributionBLL = new EMInspectionPlanDistributionBLL();
        public ActionResult GenerateInspectionData(string id)
        {
            EMInspectionPlanDistributionCondition varEMInspectionPlanDistributionCondition = new EMInspectionPlanDistributionCondition();
          //  varEMInspectionPlanDistributionCondition.userid = ManageProvider.Provider.Current().UserId;
           // varEMInspectionPlanDistributionCondition.userid = "1027d4f3-dd4a-4d94-a36e-770874cdf67e";
            varEMInspectionPlanDistributionCondition.id = id.Replace("'","");
            mEMInspectionPlanDistributionBLL.GenerateInspectionData(varEMInspectionPlanDistributionCondition);
            return Content("完成");
        }

        public ActionResult GenerateInspectionData1(string id)
        {
            EMInspectionPlanDistributionCondition varEMInspectionPlanDistributionCondition = new EMInspectionPlanDistributionCondition();
            varEMInspectionPlanDistributionCondition.userid = ManageProvider.Provider.Current().UserId;
            varEMInspectionPlanDistributionCondition.userid = "1027d4f3-dd4a-4d94-a36e-770874cdf67e";
            varEMInspectionPlanDistributionCondition.id = id;
            mEMInspectionPlanDistributionBLL.GenerateInspectionData1(varEMInspectionPlanDistributionCondition);
            return Content("测试");
        }
    }
}