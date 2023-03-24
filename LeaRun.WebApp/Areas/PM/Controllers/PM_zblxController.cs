using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// PM_zblx控制器
    /// </summary>
    public class PM_zblxController : PublicController<PM_zblx>
    {
        PM_zblxBll pp_bll = new PM_zblxBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pp_bll.GetPageList(keywords, ref jqgridparam);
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

        public ActionResult SetzblxForm(string KeyValue)
        {
            PM_zblx base_user = DataFactory.Database().FindEntity<PM_zblx>(KeyValue);
            if (base_user == null)
            {
                return Content("");
            }

            PM_ProjecInfo CustomerInfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(base_user.ptid);
            string strJson = base_user.ToJson();
            //公司
            //strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_company.FullName + "\",");
            strJson = strJson.Insert(1, "\"pname\":\"" + CustomerInfo.pname + "\",");
            return Content(strJson);
        }
    }
}