using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;


namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_information[OA_information]¿ØÖÆÆ÷
    /// </summary>
    public class OA_informationController : PublicController<Base_information>
    {
        Base_informationBll OA_informationBll = new Base_informationBll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_informationBll.GetxxbLiet(keywords, ref jqgridparam);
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
        public ActionResult setdata(string keywords, JqGridParam jqgridparam) 
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_informationBll.GetxxbLietlabe(keywords, ref jqgridparam);
                var JsonData = new
                {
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