using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// DL_CD[DL_CD]控制器
    /// </summary>
    public class DL_CDController : PublicController<DL_CD>
    {
        public ActionResult IndexXS() {
            return View();
        }

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public JsonResult GridPageJsonNew(string STFL, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                List<DL_CD> ListData = new List<DL_CD>();
                if (STFL == "1")
                {
                    ListData = repositoryfactory.Repository().FindListPageBySql(@"SELECT * FROM DL_CD WHERE st='响水食堂'", ref jqgridparam);
                }
                else
                {
                    ListData = repositoryfactory.Repository().FindListPageBySql(@"SELECT * FROM DL_CD WHERE st<>'响水食堂'", ref jqgridparam);
                }
               
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Json(JsonData, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message );
                return null;
            }
        }
    }
}