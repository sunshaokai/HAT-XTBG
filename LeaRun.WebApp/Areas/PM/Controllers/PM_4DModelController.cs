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

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 4D模型表控制器
    /// </summary>
    public class PM_4DModelController : PublicController<PM_4DModel>
    {
        PM_4DModelBll pm4dbll = new PM_4DModelBll();
        /// <summary>
        /// 返回4D模型列表JSON
        /// </summary>
        /// <param name="ptid">项目ID</param>
        /// <param name="jqgridparam">表格参数</param>
        /// <returns></returns>
        public ActionResult GridPageListJson(string ptid, JqGridParam jqgridparam)
        {
            try
            {

                DataTable ListData = pm4dbll.GetPageList(ptid, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,                    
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
    }
}