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
    /// 项目参建方控制器
    /// </summary>
    public class PM_ProjectCustomerController : PublicController<PM_ProjectCustomer>
    {
        PM_ProjectCustomerBll pp_bll = new PM_ProjectCustomerBll();
        public ActionResult GridPageListJson(string ptid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pp_bll.GetPageList(ptid, ref jqgridparam);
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
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public override ActionResult SetForm(string KeyValue)
        {
            PM_ProjectCustomer base_user = DataFactory.Database().FindEntity<PM_ProjectCustomer>(KeyValue);
            if (base_user == null)
            {
                return Content("");
            }
            //Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId);
            PM_CustomerInfo CustomerInfo = DataFactory.Database().FindEntity<PM_CustomerInfo>(base_user.cid);
            string strJson = base_user.ToJson();
            //公司
            //strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_company.FullName + "\",");
            strJson = strJson.Insert(1, "\"cjfname\":\"" + CustomerInfo.cname + "\",");
            return Content(strJson);
        }

    }
}