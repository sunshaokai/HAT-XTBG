using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_FixedAsset[OA_FixedAsset]控制器
    /// </summary>
    public class OA_FixedAssetController : PublicController<OA_FixedAsset>
    {
        OA_FixedAssetBll oA_FixedAssetBll = new OA_FixedAssetBll();
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult IndexNew(string id)
        {
            ViewBag.FlowId = id;
            return View("Index");
        }

        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult IndexSelect(string id)
        {
            ViewBag.FlowId = id;
            return View();
        }

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonNew( string FlowID, string StartTime, string EndTime, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oA_FixedAssetBll.GetPageList(FlowID, StartTime, EndTime, ParameterJson, ref jqgridparam);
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
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonNewSelect(string ggxh, string zclb, string FlowID, string StartTime, string EndTime, string userid,string wzmc,string departid, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oA_FixedAssetBll.GetPageListSelect(ggxh, zclb, FlowID, StartTime, EndTime,userid, wzmc,departid, ParameterJson, ref jqgridparam);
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

        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitxmslForm(OA_FixedAsset entity, List<OA_FixedAssetConfirm> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_FixedAsset Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_FixedAssetConfirm", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (OA_FixedAssetConfirm sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<OA_FixedAssetConfirm>(sub, isOpenTrans);
                }
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
               
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFixedAssetForm(string KeyValue)
        {
            OA_FixedAsset oa_FixedAsset = DataFactory.Database().FindEntity<OA_FixedAsset>(KeyValue);
            if (oa_FixedAsset == null)
            {
                return Content("");
            }

            Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(oa_FixedAsset.FAConfirmDepartId);
            string strJson = oa_FixedAsset.ToJson();

            //部门
            strJson = strJson.Insert(1, "\"FAConfirmDepartName\":\"" + base_Department.FullName + "\",");

            return Content(strJson);
        }
        [LoginAuthorize]
        public ActionResult SetXxslsubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_FixedAssetConfirm> lsg = DataFactory.Database().FindList<OA_FixedAssetConfirm>(" and mainid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }

        //public ActionResult GetWZName(string KeyValue)
        //{
        //    string strJson = "";
        //    OA_FixedAssetCatalog lsg = DataFactory.Database().FindEntity<OA_FixedAssetCatalog>(KeyValue);
        //    var JsonData = new
        //    {
        //        rows = lsg
        //    };
        //    return Content(JsonData.ToJson());

        //}
        public ActionResult SpIndex(string id)
        {
            ViewBag.flowNo = id;
            ViewBag.IsFlow = false;
            ViewBag.No = id;
            return View();
        }

        public ActionResult WcIndex(string id)
        {
            ViewBag.flowNo = id;
            ViewBag.IsFlow = false;
            ViewBag.No = id;
            return View();
        }
    }
}