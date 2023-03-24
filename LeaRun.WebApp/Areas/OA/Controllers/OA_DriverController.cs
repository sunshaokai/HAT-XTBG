using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_Driver[OA_Driver]控制器
    /// </summary>
    public class OA_DriverController : PublicController<OA_Driver>
    {
        OA_DriverBll oa_DriverBll = new OA_DriverBll();
        public virtual ActionResult UserSelect(string key, string value)
        {
            ViewBag.key = key;
            ViewBag.value = value;
            return View();
        }

        public ActionResult DriverDisplay()
        {
            return View();
        }

        /// <summary>
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormNew(string KeyValue)
        {
            OA_Driver dd = DataFactory.Database().FindEntityByWhere<OA_Driver>("  and DriverId='" + KeyValue + "'");

            if (dd == null)
            {
                return Content("");
            }
            string strJson = dd.ToJson();
            return Content(strJson);
        }
        public ActionResult GetDriverByUserId(string userid)
        {
            OA_Driver dd = DataFactory.Database().FindEntityByWhere<OA_Driver>("  and Base_UserId='" + userid + "'");

            var JsonData = new
            {
                DriverData = dd
            };
            return Content(JsonData.ToJson());
        }
        [HttpPost]
        [LoginAuthorize]
        public ActionResult GetHighChartData(string startdate, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListCarData = oa_DriverBll.GetPageListCar();
                DataTable ListDriverData = oa_DriverBll.GetPageListDriver();
                var JsonData = new
                {
                    minvalue = 0,
                    maxvalue = 24,
                    subTitle = startdate,
                    costtime = CommonHelper.TimerEnd(watch),
                    CarData = ListCarData,
                    DriverData = ListDriverData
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
        [LoginAuthorize]
        public ActionResult GetHighChartData2(string startdate, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListDriverData = oa_DriverBll.GetPageListDriver2(startdate, Convert.ToDateTime(startdate).AddDays(1).ToString());
                var JsonData = new
                {
                    costtime = CommonHelper.TimerEnd(watch),
                    DriverData2 = ListDriverData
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
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(OA_Driver entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_Driver Oldentity = DataFactory.Database().FindEntityByWhere<OA_Driver>("  and DriverId='" + KeyValue + "'");
                    Oldentity.Base_UserId = entity.Base_UserId;
                    Oldentity.DriverName = entity.DriverName;
                    repositoryfactory.Repository().Commit();
                    //repositoryfactory.Repository().Update("Base_UserId", entity.Base_UserId);
                    //IsOk = repositoryfactory.Repository().Update("DriverName", entity.DriverName);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

    }
}