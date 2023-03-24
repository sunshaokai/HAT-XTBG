using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// Gis_build[Gis地图]控制器
    /// </summary>
    public class Gis_buildController : PublicController<Gis_build>
    {
        Gis_buildBll tempGis_buildBll = new Gis_buildBll();
        public ActionResult TreeGridListJson(string id)
        {
            List<Gis_build> ListData = tempGis_buildBll.GetList(id);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]");
            return Content(sb.ToString());
        }
        public string TreeGridJson(List<Gis_build> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<Gis_build> ChildNodeList = ListData.FindAll(t => t.parentid == ParentId);
            if (ChildNodeList.Count > 0) { index++; }
            foreach (Gis_build entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                strJson = strJson.Insert(1, "\"isLeaf\":" + (ListData.Count<Gis_build>(t => t.parentid == entity.id) == 0 ? true : false).ToString().ToLower() + ",");
                strJson = strJson.Insert(1, "\"expanded\":true,");

                sb.Append(strJson);
                sb.Append(TreeGridJson(ListData, index, entity.id));
            }
            return sb.ToString().Replace("}{", "},{");
        }

        public ActionResult MapDropDownListJson(string parentid)
        {
            var hashtable = new Hashtable();
            List<Gis_build> lgb = tempGis_buildBll.GetList(parentid);
            List<Gis_build> li = new List<Gis_build>();
            for (int i = 0; i < lgb.Count; i++)
            {
                if (!hashtable.ContainsKey(lgb[i].mapid))
                {
                    hashtable.Add(lgb[i].mapid, lgb[i].mapname);
                    li.Add(lgb[i]);
                }
            }

            return Content(li.ToJson());
        }

        public ActionResult MapDropDownListJson2(string parentid, string buildtype)
        {
            var hashtable = new Hashtable();
            List<Gis_build> lgb = tempGis_buildBll.GetListDropList(parentid, buildtype);
            List<Gis_build> li = new List<Gis_build>();
            for (int i = 0; i < lgb.Count; i++)
            {
                if (!hashtable.ContainsKey(lgb[i].id))
                {
                    hashtable.Add(lgb[i].id, lgb[i].buildname);
                    li.Add(lgb[i]);
                }
            }

            return Content(li.ToJson());
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormMap()
        {
            return View();
        }

        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormLY()
        {
            return View();
        }

        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormLC()
        {
            return View();
        }

        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormSB()
        {
            return View();
        }

        public ActionResult TreeGridDemo()
        {
            return View();
        }
        /// <summary>
        /// 所有有报警楼宇信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGisLYDataByAJAlarm()
        {
            var hashtable = new Hashtable();
            DataTable lgb = tempGis_buildBll.GetMapListByAlarm();
            var json = new
            {
                rows = lgb
            };

            return Content(json.ToJson());
        }
        /// <summary>
        /// 根据楼宇id获取报警信息
        /// </summary>
        /// <param name="ajly"></param>
        /// <returns></returns>
        public ActionResult GetAlarmData(string ajly)
        {
            var hashtable = new Hashtable();
            DataTable lgb = tempGis_buildBll.GetAlarmData(ajly);
            var json = new
            {
                rows = lgb
            };

            return Content(json.ToJson());
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult GetChartDataInfoParm(string all, string ajly, string title, string type, string yname, string xname, string xvalue, string sername, string containerid, string charttype, string yearSelect)
        {
            HistogramModel tHistogramModel = new HistogramModel();
            tHistogramModel.title = title;
            DataTable dt = tempGis_buildBll.GetAlarmChartData(all, ajly);
            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            tHistogramModel.SetHistogramDataInfo(yname, xname, xvalue, sername, containerid, GetChartType(charttype), ds);
            string strJson = Newtonsoft.Json.JsonConvert.SerializeObject(tHistogramModel, Newtonsoft.Json.Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });


            return Content(strJson);
        }

        public chartType GetChartType(string charttype)
        {
            switch (charttype)
            {
                case "条形图":
                    return chartType.d2column;
                case "饼图":
                    return chartType.d2pie;
                case "3D条形图":
                    return chartType.d3column;
                case "3D饼图":
                    return chartType.d3pie;
                default:
                    return chartType.d2column;
            }
        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SubmitFormNew(string equipmentx, string pointx, string pointy, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Gis_build Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    Oldentity.buildx = equipmentx;
                    Oldentity.pointx = pointx;
                    Oldentity.pointy = pointy;
                    IsOk = repositoryfactory.Repository().Update(Oldentity);
                    this.WriteLog(IsOk, Oldentity, Oldentity, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormGisNew(Gis_build entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Gis_build Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}