using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_Budgetcycle[OA_Budgetcycle]¿ØÖÆÆ÷
    /// </summary>
    public class OA_BudgetcycleController : PublicController<OA_Budgetcycle>
    {
        OA_BudgetcycleBll bll = new OA_BudgetcycleBll();
        public ActionResult GridPageListJson(string Year, string Month, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(Year, Month,keywords, ref jqgridparam);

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