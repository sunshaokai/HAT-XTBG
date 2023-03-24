using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{

    /// <summary>
    /// OA_AddrBookCatalog[OA_AddrBookCatalog]控制器
    /// </summary>
    public class OA_AddrBookCatalogController : PublicController<OA_AddrBookCatalog>
    {
        OA_AddrBookCatalogBll oa_AddrBookCatalogBll = new OA_AddrBookCatalogBll();
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult OaAddrBookCatalogIndex(string id)
        {
            ViewBag.AbcCatalog = id;
            return View("Index");
        }

        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormAddr(string AbcCatalog)
        {
            ViewBag.AbcCatalog = AbcCatalog;
            return View("Form");
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonAddr(string abcCatalog, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_AddrBookCatalogBll.GetPageList(abcCatalog, ref jqgridparam);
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


        public ActionResult GetAddrBookInfoByCatalog(string KeyValue)
        {
            try
            {
                int count = DataFactory.Database().FindCountBySql("select count(*) from [dbo].[OA_AddrBookInfo] where AbcId='" + KeyValue + "'");

                var JsonData = new
                {
                    rows = count.ToString()
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

    }


}
