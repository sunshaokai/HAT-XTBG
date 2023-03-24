using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// EM_InspectionResult[消防巡检-巡检结果]控制器
    /// </summary>
    public class EM_InspectionResultController : PublicController<EM_InspectionResult>
    {
        EM_InspectionResultBll tEM_InspectionResultBll = new EM_InspectionResultBll();
        EM_InspectionResultItemBll tEM_InspectionResultItemBll = new EM_InspectionResultItemBll();
        
        [ManagerPermission(PermissionMode.Enforce)]
        public   ActionResult ResultDetail()
        {
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormInspectionResultItem(string KeyValue)
        {
            EM_InspectionResult entity = DataFactory.Database().FindEntity<EM_InspectionResult>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }
            string strJson = entity.ToJson();
            string checkresultname = entity.isrectification == "0" ? "正常" : "整改";
            strJson = strJson.Insert(1, "\"checkresultname\":\"" + checkresultname + "\",");
            return Content(strJson);
        }
        /// <summary>
        /// 获取巡检单设备信息列表
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageListJsonForEquipment(string KeyValue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionResultBll.GridPageListJsonForEquipment(KeyValue);
                var JsonData = new
                {
                    total = ListData.Rows.Count,
                    page = 1,
                    records = ListData.Rows.Count,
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
        public ActionResult GridPageListJsonForInspectionResult(string KeyValue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionResultItemBll.GridPageListJsonForInspectionResult(KeyValue);
                var JsonData = new
                {
                    total = ListData.Rows.Count,
                    page = 1,
                    records = ListData.Rows.Count,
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
        public ActionResult GridPageListJson(string keywords, string StartTime, string EndTime, string schoolid, string buildingid, string floorid, string userid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionResultBll.GetPageList(keywords, StartTime, EndTime, schoolid, buildingid, floorid, userid, ref jqgridparam);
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

        public ActionResult GetPageListInspectionPoint(string keywords, string StartTime, string EndTime, string schoolid, string buildingid, string floorid, string userid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionResultBll.GetPageListInspectionPoint(keywords, StartTime, EndTime, schoolid, buildingid, floorid, userid, ref jqgridparam);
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

        public ActionResult IndexPoint()
        {
            return View();
        }

        public ActionResult GetGisWebIndexAlarm(string keywords, string parentid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionResultBll.GetGisWebIndexAlarm(keywords, parentid, ref jqgridparam);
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
        /// 巡检轨迹回放
        /// </summary>
        /// <returns></returns>
        public ActionResult InspectionTrackPlayback()
        {
            return View();
        }

        /// <summary>
        /// 左边分类列表（返回树JSON）
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson(string startdate)
        {
            string year = Convert.ToDateTime(startdate).Year.ToString();
            string month = Convert.ToDateTime(startdate).Month.ToString();
            List<EM_InspectionPlanDistribution> list = DataFactory.Database().FindList<EM_InspectionPlanDistribution>(" and year(plancompletedate) = '" + year + "' and month(planimplementdate)='" + month + "'");
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (EM_InspectionPlanDistribution item in list)
            {
                string id = item.id;
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = id;
                tree.text = item.distributionplanname;
                tree.value = id;
                tree.Attribute = "IsTree";
                tree.AttributeValue = "1";
                tree.isexpand = true;
                tree.complete = true;

                tree.parentId = "0";

                string sql = @"select a.id as fpjhid, a.distributionplanname,d.id as xjdid, d.inspectionpointname,d.pointx,d.pointy,e.id as lcid, e.buildname from [dbo].[EM_InspectionPlanDistribution] a
left join [dbo].[EM_InspectionPlan] b on a.inspectionplanid=b.id
left join [dbo].[EM_InspectionPlanPoint] c on b.id=c.inspectionplanid
left join [dbo].[EM_InspectionPoint] d on c.inspectionpointid = d.id
left join [dbo].[Gis_build] e on d.floorid = e.id
where year(plancompletedate) = '" + year + "' and month(planimplementdate)='" + month + "' and a.id='" + id + "' AND d.id is not null";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string path = "/Content/Scripts/leaflet/LeafletLabel/dist/images/xjdtb.gif";
                if (dt != null && dt.Rows.Count > 0)
                {
                    tree.hasChildren = true;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        TreeJsonEntity treesb = new TreeJsonEntity();
                        treesb.id = dt.Rows[i]["xjdid"].ToString();
                        treesb.text = dt.Rows[i]["inspectionpointname"].ToString();
                        treesb.value = dt.Rows[i]["xjdid"].ToString();
                        treesb.Attribute = "IsTree";
                        treesb.AttributeValue = "1";
                        treesb.AttributeA = "Icon";
                        treesb.AttributeValueA = path;
                        treesb.AttributeB = "lcid";
                        treesb.AttributeValueB = dt.Rows[i]["lcid"].ToString();
                        treesb.AttributeC = "pointx";
                        treesb.AttributeValueC = dt.Rows[i]["pointx"].ToString();
                        treesb.AttributeD = "pointy";
                        treesb.AttributeValueD = dt.Rows[i]["pointy"].ToString();
                        treesb.isexpand = true;
                        treesb.complete = true;
                        treesb.hasChildren = false;
                        treesb.parentId = id;
                        treesb.img = "/Content/Images/Icon32/blogger.png";
                        TreeList.Add(treesb);
                    }
                }
                else
                {
                    tree.hasChildren = false;
                }
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }

        public ActionResult GetFpjhEquiment(string startdate, string xjdid)
        {
            string year = Convert.ToDateTime(startdate).Year.ToString();
            string month = Convert.ToDateTime(startdate).Month.ToString();
            DataTable dt = tEM_InspectionResultBll.GetFpjhEquiment(year, month, xjdid);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();

            string id = xjdid;

            string path = "/Content/Scripts/leaflet/LeafletLabel/dist/images/death.png";
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Base_SXZD bs = DataFactory.Database().FindEntityByWhere<Base_SXZD>(" and id='" + dt.Rows[i]["equipmentcategory"].ToString() + "'");
                    Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and CommonId='" + bs.id + "'");

                    if (bc != null && bc.FilePath != null)
                    {
                        path = bc.FilePath.Substring(1, bc.FilePath.ToString().Length - 1);
                    }
                    TreeJsonEntity treesb = new TreeJsonEntity();
                    treesb.id = dt.Rows[i]["sbid"].ToString();
                    treesb.text = dt.Rows[i]["equipmentname"].ToString();
                    treesb.value = dt.Rows[i]["sbid"].ToString();
                    treesb.Attribute = "IsTree";
                    treesb.AttributeValue = "1";
                    treesb.AttributeA = "Icon";
                    treesb.AttributeValueA = path;
                    treesb.AttributeC = "pointx";
                    treesb.AttributeValueC = dt.Rows[i]["sbpointx"].ToString();
                    treesb.AttributeD = "pointy";
                    treesb.AttributeValueD = dt.Rows[i]["sbpointy"].ToString();
                    treesb.isexpand = true;
                    treesb.complete = true;
                    treesb.hasChildren = false;
                    treesb.parentId = id;
                    treesb.img = "/Content/Images/Icon32/blogger.png";
                    TreeList.Add(treesb);
                }
            }
            return Content(TreeList.TreeToJson(id));
        }

        public ActionResult GetInspectionResultByPlan(string inspectionplanid, string inspectionpointid)
        {
            try
            {
                DataTable ListData = tEM_InspectionResultBll.GetInspectionResultByPlan(inspectionplanid, inspectionpointid);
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
    }
}