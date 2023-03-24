using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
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
    public class OA_WXZCController : PublicController<OA_WXZC>
    {
        //
        // GET: /OA/OA_WXZC/

        //public ActionResult Index()
        //{
        //    return View();
        //}
        OA_WXZCBll oa_wxzcbll = new OA_WXZCBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_wxzcbll.GetPageList(keywords, ref jqgridparam);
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
        //public ActionResult SetForm(string KeyValue, JqGridParam jqgridparam)
        //{
        //    try
        //    {
        //        Stopwatch watch = CommonHelper.TimerStart();
        //        OA_WXZC oa_wxzc = DataFactory.Database().FindEntity<OA_WXZC>(KeyValue);
        //        if (oa_wxzc == null)
        //        {
        //            return Content("");
        //        }
        //        //Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId);
        //        //PM_CustomerInfo CustomerInfo = DataFactory.Database().FindEntity<PM_CustomerInfo>(oa_wxzc.cid);
        //        string strJson = oa_wxzc.ToJson();
        //        //公司
        //        //strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_company.FullName + "\",");
        //        //strJson = strJson.Insert(1, "\"cjfname\":\"" + CustomerInfo.cname + "\",");
        //        return Content(strJson);
        //        //DataTable ListData = oa_wxzcbll.GetPageList(KeyValue, ref jqgridparam);
        //        //var JsonData = new
        //        //{
        //        //    total = jqgridparam.total,
        //        //    page = jqgridparam.page,
        //        //    records = jqgridparam.records,
        //        //    costtime = CommonHelper.TimerEnd(watch),
        //        //    rows = ListData,
        //        //};
        //        //return Content(JsonData.ToJson());

        //    }
        //    catch (Exception ex)
        //    {
        //        Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
        //        return null;
        //    }
        //}
    }
}
