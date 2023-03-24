
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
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
    /// HR_AFPIPGZB[HR_AFPIPGZB]¿ØÖÆÆ÷
    /// </summary>
    public class OA_HSDDController : PublicController<OA_HSDD>
    {
        OA_HSDDBLL oa_hsddbll = new OA_HSDDBLL();

        public ActionResult PRCSCT(string keywords, JqGridParamDataAccess jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_hsddbll.GetRyzbData(keywords, ref jqgridparam);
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