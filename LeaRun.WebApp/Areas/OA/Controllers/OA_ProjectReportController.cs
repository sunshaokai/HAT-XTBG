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

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ProjectReport[OA_ProjectReport]¿ØÖÆÆ÷
    /// </summary>
    public class OA_ProjectReportController : PublicController<OA_ProjectReport>
    {
        OA_ProjectReportBll OA_ProjectReport = new OA_ProjectReportBll();
        public ActionResult GridPageJsonNew(string keywords, string Reportprogress, string RWJDX, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_ProjectReport.GetMsPjData(keywords, ref jqgridparam);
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
        public ActionResult Name(string KeyValue)
        { 
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            strJson = JsonConvert.ToString(UserName);
            return Content(strJson);
        }
    }
}