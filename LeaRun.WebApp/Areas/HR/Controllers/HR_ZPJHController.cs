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

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_ZPJH[招聘计划]控制器
    /// </summary>
    public class HR_ZPJHController : PublicController<HR_ZPJH>
    {
        HR_ZPJHBll hr_zpjhbll = new HR_ZPJHBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string departid, string zwmc, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_zpjhbll.GetPageList(departid, zwmc, ref jqgridparam);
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

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormNew(string KeyValue)
        {
            HR_ZPJH entity = DataFactory.Database().FindEntity<HR_ZPJH>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }

            Base_Department depart = DataFactory.Database().FindEntityByWhere<Base_Department>("  and DepartmentId='" + entity.departid + "'");

            string strJson = entity.ToJson();

            strJson = strJson.Insert(1, "\"departmentname\":\"" + depart.FullName + "\",");


            return Content(strJson);
        }

    }
}
