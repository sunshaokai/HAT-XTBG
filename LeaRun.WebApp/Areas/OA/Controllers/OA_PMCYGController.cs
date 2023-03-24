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

using LeaRun.Utilities.Base.Model;
using System.IO;
using Newtonsoft.Json;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_projectplan[OA_projectplan]¿ØÖÆÆ÷
    /// </summary>
    public class OA_PMCYGController : PublicController<OA_PMCSCPG>
    {
        OA_PMCSCPGBll OA_PMCSCPGbll = new OA_PMCSCPGBll();
        public ActionResult GridPageJsonNew(string keywords, string useyear, string isbf, string worknum, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string Code = ManageProvider.Provider.Current().Code;
                worknum = Code;
                DataTable ListData = OA_PMCSCPGbll.GetPMCYGData(keywords, useyear, isbf, worknum, ref jqgridparam);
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
        public ActionResult YGIndex()
        {
            return View();
        }
        public ActionResult YGForm()
        {
            return View();
        }
    }
}