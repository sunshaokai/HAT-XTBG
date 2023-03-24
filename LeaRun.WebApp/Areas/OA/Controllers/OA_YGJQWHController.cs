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
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_YGJQWH[员工假期维护]控制器
    /// </summary>
    public class OA_YGJQWHController : PublicController<OA_YGJQWH>
    {
        OA_YGJQWHBll oa_ygjqwhbll = new OA_YGJQWHBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string year, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_ygjqwhbll.GetPageList(year, keywords, ref jqgridparam);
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

        public ActionResult GetYGQJWHData(string selectVal,string qjruserid)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                OA_YGJQWH oa_ygjqwh = DataFactory.Database().FindEntityByWhere<OA_YGJQWH>(" and userid='"+qjruserid+"' and year="+DateTime.Now.Year);
                string sj = "";
                switch (selectVal)
                {
                    case "年休假":
                        sj = oa_ygjqwh.nxj;
                        break;
                    case "其他":
                        sj = oa_ygjqwh.qt;
                        break;
                    case "事假":
                        sj = oa_ygjqwh.sj;
                        break;
                    case "丧假":
                        sj = oa_ygjqwh.sjq;
                        break;
                    case "调休":
                        sj = oa_ygjqwh.tx;
                        break;
                    case "孕产假":
                        sj = oa_ygjqwh.ycj;
                        break;
                    case "工伤假":
                        sj = oa_ygjqwh.gs;
                        break;
                    case "公休":
                        sj = oa_ygjqwh.gx;
                        break;
                    case "婚假":
                        sj = oa_ygjqwh.hj;
                        break;
                    default:
                        break;
                }
                var JsonData = new
                {
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = sj,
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