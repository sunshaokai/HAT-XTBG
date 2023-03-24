using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_Mpointmgt[OA_Mpointmgt]¿ØÖÆÆ÷
    /// </summary>
    public class OA_MpointmgtController : PublicController<OA_Mpointmgt>
    {
        OA_MpointmgtBll oa_mpointmgtbll = new OA_MpointmgtBll();
        public ActionResult GridPageListJson(string keywords, string monitorType, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_mpointmgtbll.JKDGL(keywords, monitorType, ref jqgridparam);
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
            List<OA_Mpointmgt> li = repositoryfactory.Repository().FindList();
            return Content(li.ToJson());
        }
    }
}