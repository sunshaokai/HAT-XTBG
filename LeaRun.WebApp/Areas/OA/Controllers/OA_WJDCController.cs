using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_WJDC[问卷调查]控制器
    /// </summary>
    public class OA_WJDCController : PublicController<OA_WJDC>
    {
        OA_WJDCBll oa_wjdcbll = new OA_WJDCBll();
        Base_UserBll base_userbll = new Base_UserBll();
        Base_DepartmentBll base_departmentbll = new Base_DepartmentBll();
        Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string startTime, string endTime, string title, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_wjdcbll.GetPageList(startTime,endTime, title, ref jqgridparam);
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
        public ActionResult GetWjData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_wjdcbll.GetPageList();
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
        public ActionResult ChartInfo()
        {
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult GetChartDataInfo(string title, string wjid, string yname, string xname, string xvalue, string sername, string containerid, string charttype)
        {
            HistogramModel tHistogramModel = new HistogramModel();
            tHistogramModel.title = title;
            DataTable dt = oa_wjdcbll.GetChartInfo(wjid);
            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            tHistogramModel.SetHistogramDataInfo(yname, xname, xvalue, sername, containerid, GetChartType(charttype),ds);
            string strJson = Newtonsoft.Json.JsonConvert.SerializeObject(tHistogramModel, Newtonsoft.Json.Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

            return Content(strJson);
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
        public ActionResult SubmitFormNew(OA_WJDC entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_WJDC Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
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
                if (IsOk == 1)
                {
                    string[] strReciveUser = entity.userid.Split(',');
                    for (int i = 0; i < strReciveUser.Length - 1; i++)
                    {
                        //插入右下角消息提醒
                        Base_User userentity = base_userbll.Repository().FindEntity(strReciveUser[i]);
                        Base_Department department = base_departmentbll.Repository().FindEntity(userentity.DepartmentId);
                        int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "问卷调查", "【问卷调查】" + ManageProvider.Provider.Current().UserName + "给您发了一个问卷调查，请注意查收！", "Self");
                    }
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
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
    }
}