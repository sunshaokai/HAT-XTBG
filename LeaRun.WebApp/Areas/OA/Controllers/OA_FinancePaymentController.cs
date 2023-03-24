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

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// </summary>
    /// OA_FinancePayment
    public class OA_FinancePaymentController : PublicController<OA_FinancePayment>
    {
        OA_FinancePaymentBll ob = new OA_FinancePaymentBll();
        public ActionResult GetFinancePaymentData(string keywords,JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = ob.GetFinancePaymentData(keywords,ref jqgridparam);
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

        public ActionResult SetFinancingPayMentData()
        {
            try {
                ob.SetFinancingPayMentData();
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "生成失败" }.ToString());
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "生成成功" }.ToString());
        }

    }
}