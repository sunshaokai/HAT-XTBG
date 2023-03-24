using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// EM_Equipment[消防巡检-设备表]控制器
    /// </summary>
    public class EM_EquipmentController : PublicController<EM_Equipment>
    {
        EM_EquipmentBll tEM_EquipmentBll = new EM_EquipmentBll();
        public ActionResult GridPageListJson(string keywords, string StartTime, string EndTime, string xjdid, string floorid, string xjdsb, string xjdname, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_EquipmentBll.GetPageList(keywords, StartTime, EndTime, xjdid, floorid, xjdsb, xjdname, ref jqgridparam);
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

        public ActionResult GridPageListJsonAlarm(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_EquipmentBll.GetPageList(keywords, ref jqgridparam);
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
            EM_Equipment entity = DataFactory.Database().FindEntity<EM_Equipment>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }

            Gis_build school = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.schoolid + "'");
            Gis_build building = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.buildingid + "'");
            Gis_build floor = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.floorid + "'");
            Base_SXZD sblx = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.equipmenttypeid + "'");
            Base_SXZD sbdl = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.equipmentcategories + "'");
            Base_SXZD sbxl = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.equipmentcategory + "'");
            EM_InspectionPoint xjdxx = DataFactory.Database().FindEntityByWhere<EM_InspectionPoint>("  and id='" + entity.inspectionpointid + "'");
            string strJson = entity.ToJson();

            strJson = strJson.Insert(1, "\"schoolname\":\"" + school.buildname + "\",");
            strJson = strJson.Insert(1, "\"buildingname\":\"" + building.buildname + "\",");
            strJson = strJson.Insert(1, "\"floorname\":\"" + floor.buildname + "\",");
            strJson = strJson.Insert(1, "\"sblxname\":\"" + sblx.name + "\",");
            strJson = strJson.Insert(1, "\"sbdlname\":\"" + sbdl.name + "\",");
            strJson = strJson.Insert(1, "\"sbxlname\":\"" + sbxl.name + "\",");
            strJson = strJson.Insert(1, "\"inspectionpoinname\":\"" + xjdxx.inspectionpointname + "\",");


            return Content(strJson);
        }

        public ActionResult IndexAlarm()
        {
            return View();
        }
        public ActionResult CreateQrCode()
        {
            return View();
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
        public virtual ActionResult SubmitFormNew(string equipmentx, string equipmenty, string inspectionpointid, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    EM_Equipment Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    if (!string.IsNullOrEmpty(equipmentx))
                    {
                        Oldentity.equipmentx = equipmentx;
                    }
                    if (!string.IsNullOrEmpty(equipmenty))
                    {
                        Oldentity.equipmenty = equipmenty;
                    }
                    if (!string.IsNullOrEmpty(inspectionpointid))
                    {
                        Oldentity.inspectionpointid = inspectionpointid;
                    }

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
        public virtual ActionResult SubmitFormBL(List<EM_EquipmentSon> sub, string KeyValue)
        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    database.Delete("EM_EquipmentSon", "mainid", KeyValue, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (EM_EquipmentSon sg in sub)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.mainid = KeyValue;
                    }
                    database.Insert<EM_EquipmentSon>(sub, isOpenTrans);
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult FormNew()
        {
            return View();
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            List<EM_EquipmentSon> entity = DataFactory.Database().FindListBySql<EM_EquipmentSon>(string.Format("select * from EM_EquipmentSon where mainid='{0}'", KeyValue));
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 复制设备表和设备变量表
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult CopyData(string KeyValue)
        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = "复制成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    EM_Equipment oldEntity = repositoryfactory.Repository().FindEntity(KeyValue);
                    List<EM_EquipmentSon> oldSonEntity = database.FindListBySql<EM_EquipmentSon>("select * from EM_EquipmentSon where mainid='"+KeyValue+"'");
                    oldEntity.id = CommonHelper.GetGuid;
                    oldEntity.equipmentbrand = oldEntity.equipmentbrand + "-复制";
                    oldEntity.equipmentname = oldEntity.equipmentname + "-复制";
                    foreach (EM_EquipmentSon sg in oldSonEntity)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.mainid = oldEntity.id;
                    }

                    IsOk = database.Insert<EM_Equipment>(oldEntity, isOpenTrans);
                    IsOk = database.Insert<EM_EquipmentSon>(oldSonEntity, isOpenTrans);
                }
               
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult NYJCView()
        {
            return View();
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
        public virtual ActionResult SubmitFormForXJD(string sbid, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(sbid))
                {
                    string[] sb = sbid.Split(',');
                    for (int i = 0; i < sb.Length; i++)
                    {
                        EM_Equipment Oldentity = repositoryfactory.Repository().FindEntity(sb[i].ToString());//获取没更新之前实体对象

                        Oldentity.inspectionpointid = KeyValue;

                        Oldentity.Modify(sb[i].ToString());
                        IsOk = repositoryfactory.Repository().Update(Oldentity);
                    }
                }


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}