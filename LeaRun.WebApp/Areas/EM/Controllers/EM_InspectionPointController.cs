using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;
using System.Text;
using LeaRun.DataAccess;
using System.Data.Common;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// EM_InspectionPoint[消防巡检-巡检点]控制器
    /// </summary>
    public class EM_InspectionPointController : PublicController<EM_InspectionPoint>
    {
        EM_InspectionPointBll tEM_InspectionPointBll = new EM_InspectionPointBll();
        public ActionResult FormPiont()
        {
            return View();
        }

        public ActionResult GridPageListJson(string keywords, string StartTime, string EndTime, string schoolid, string buildingid, string floorid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionPointBll.GetPageList(keywords, StartTime, EndTime, schoolid, buildingid, floorid, ref jqgridparam);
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
        public ActionResult GridPageListJsonPlan(string keywords, string StartTime, string EndTime, string schoolid, string buildingid, string floorid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionPointBll.GetPageListPlan(keywords, StartTime, EndTime, schoolid, buildingid, floorid, ref jqgridparam);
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
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormNew(string KeyValue)
        {
            EM_InspectionPoint entity = DataFactory.Database().FindEntity<EM_InspectionPoint>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }

            Gis_build school = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.schoolid + "'");
            Gis_build building = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.buildingid + "'");
            Gis_build floor = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.floorid + "'");
            Base_SXZD inspectionpointdl = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.inspectionpointdl + "'");
            Base_SXZD inspectionpointxl = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.inspectionpointxl + "'");
            string strJson = entity.ToJson();

            strJson = strJson.Insert(1, "\"schoolname\":\"" + school.buildname + "\",");
            strJson = strJson.Insert(1, "\"buildingname\":\"" + building.buildname + "\",");
            strJson = strJson.Insert(1, "\"floorname\":\"" + floor.buildname + "\",");
            strJson = strJson.Insert(1, "\"inspectionpointdlname\":\"" + inspectionpointdl.name + "\",");
            strJson = strJson.Insert(1, "\"inspectionpointxlname\":\"" + inspectionpointxl.name + "\",");


            return Content(strJson);
        }

        public ActionResult GetInspectionPointSelect(string schoolid, string buildingid, string floorid)
        {
            StringBuilder strSql = new StringBuilder();
            if (!string.IsNullOrEmpty(schoolid))
            {
                strSql.Append(@" AND schoolid= '" + schoolid + "'");
            }
            if (!string.IsNullOrEmpty(buildingid))
            {
                strSql.Append(@" AND buildingid= '" + buildingid + "'");
            }
            if (!string.IsNullOrEmpty(floorid))
            {
                strSql.Append(@" AND floorid= '" + floorid + "'");
            }
            List<EM_InspectionPoint> list = DataFactory.Database().FindList<EM_InspectionPoint>(strSql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult EM_InspectionPointControls()
        {
            return View();
        }

        /// <summary>
        /// 左边分类列表（返回树JSON）
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            List<Gis_build> list = DataFactory.Database().FindList<Gis_build>();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Gis_build item in list)
            {
                string id = item.id;
                bool hasChildren = false;
                List<Gis_build> childnode = list.FindAll(t => t.parentid == id);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = id;
                tree.text = item.buildname;
                tree.value = item.id;
                tree.Attribute = "IsTree";
                tree.AttributeValue = "1";
                tree.isexpand = true;
                tree.complete = true;

                tree.parentId = item.parentid;

                List<EM_InspectionPoint> EM_inspectionpoint = DataFactory.Database().FindList<EM_InspectionPoint>(" and (floorid = '" + item.id + "')");
                if (EM_inspectionpoint.Count > 0)
                {
                    hasChildren = true;
                }
                tree.hasChildren = hasChildren;
                TreeList.Add(tree);
                foreach (EM_InspectionPoint sb in EM_inspectionpoint)
                {
                    string sbid = item.id;

                    List<EM_InspectionPoint> childnodesb = EM_inspectionpoint.FindAll(t => t.schoolid == sbid || t.buildingid == sbid || t.floorid == sbid);
                    //Base_SXZD bs = DataFactory.Database().FindEntityByWhere<Base_SXZD>(" and id='" + sb.equipmentcategory + "'");
                    //Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and CommonId='" + bs.id + "'");
                    string path = "/Content/Scripts/leaflet/LeafletLabel/dist/images/death.png";
                    //if (bc != null && bc.FilePath != null)
                    //{
                    //    path = bc.FilePath.Substring(1, bc.FilePath.ToString().Length - 1);
                    //}
                    TreeJsonEntity treesb = new TreeJsonEntity();
                    treesb.id = sb.id;
                    treesb.text = sb.inspectionpointname + "[" + sb.pointx + "," + sb.pointy + "]";
                    treesb.value = sb.id;
                    treesb.Attribute = "IsTree";
                    treesb.AttributeValue = "1";
                    treesb.AttributeA = "Icon";
                    treesb.AttributeValueA = path;
                    treesb.isexpand = true;
                    treesb.complete = true;
                    treesb.hasChildren = false;
                    treesb.parentId = sbid;
                    treesb.img = "/Content/Images/Icon32/blogger.png";
                    TreeList.Add(treesb);
                }
            }
            return Content(TreeList.TreeToJson());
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
        public ActionResult SubmitFormNew(string pointx, string pointy, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    EM_InspectionPoint Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    Oldentity.pointx = pointx;
                    Oldentity.pointy = pointy;
                    Oldentity.Modify(KeyValue);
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
        public ActionResult SubmitFormTemp(EM_InspectionPoint entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    EM_InspectionPoint Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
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

        public ActionResult CreateQrCode()
        {
            return View();
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <param name="shigong"></param>
        ///// <param name="KeyValue"></param>
        ///// <returns></returns>
        //[LoginAuthorize]
        //[ValidateInput(false)]
        //public ActionResult SubmitFormSB(EM_InspectionPoint entity, List<EM_Equipment> sub, string KeyValue)
        //{
        //    IDatabase database = DataFactory.Database();
        //    DbTransaction isOpenTrans = database.BeginTrans();
        //    StringBuilder strSql = new StringBuilder();
        //    try
        //    {
        //        int IsOk = 0;
        //        string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
        //        EM_InspectionPlan Oldentity = null;
        //        if (!string.IsNullOrEmpty(KeyValue))
        //        {
        //            Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
        //            entity.Modify(KeyValue);
        //            IsOk = database.Update(entity, isOpenTrans);
        //            //database.Delete("EM_InspectionPlanPoint", "inspectionplanid", KeyValue, isOpenTrans);
        //        }
        //        else
        //        {
        //            entity.Create();
        //            KeyValue = entity.id;
        //            IsOk = database.Insert(entity, isOpenTrans);
        //        }
        //        if (strSql.Length != 0)
        //        {
        //            database.ExecuteBySql(strSql, isOpenTrans);
        //        }
        //        if (sub != null)
        //        {
        //            foreach (EM_InspectionPlanPoint sg in sub)
        //            {
        //                sg.Create();
        //                sg.inspectionplanid = KeyValue;
        //            }
        //            database.Insert<EM_InspectionPlanPoint>(sub, isOpenTrans);
        //        }
        //        database.Commit();
        //        this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

        //        return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        database.Rollback();
        //        this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}
    }
}