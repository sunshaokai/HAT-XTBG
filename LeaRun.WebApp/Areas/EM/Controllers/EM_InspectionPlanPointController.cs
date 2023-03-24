using System;
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// EM_InspectionPlanPoint[Ïû·ÀÑ²¼ì-Ñ²¼ì¼Æ»®Ñ²¼ìµã]¿ØÖÆÆ÷
    /// </summary>
    public class EM_InspectionPlanPointController : PublicController<EM_InspectionPlanPoint>
    {
        EM_InspectionPlanPointBll tEM_InspectionPlanPointBll = new EM_InspectionPlanPointBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_InspectionPlanPointBll.GetPageList(keywords, ref jqgridparam);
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
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "Òì³£´íÎó£º" + ex.Message);
                return null;
            }
        }
    }
}