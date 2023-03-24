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

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_JKSJ[OA_JKSJ]¿ØÖÆÆ÷
    /// </summary>
    public class OA_JKSJController : PublicController<OA_JKSJ>
    {
        OA_JKSJBll OA_JKSJBll = new OA_JKSJBll();
        public ActionResult GridFwjkgeListJson(string keywords, string fwqjkType, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_JKSJBll.JKSJF(keywords, fwqjkType, ref jqgridparam);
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

        public ActionResult GetServerIp()
        {
            List<OA_JKSJ> li = repositoryfactory.Repository().FindList();
            return Content(li.ToJson());
        }
    }
}
