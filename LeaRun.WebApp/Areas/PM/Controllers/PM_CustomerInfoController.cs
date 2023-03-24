using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Data;
using System.Web.Mvc;
using System.Diagnostics;
namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 参建方信息控制器
    /// </summary>
    public class PM_CustomerInfoController : PublicController<PM_CustomerInfo>
    {
        PM_CustomerInfoBll pc_bll = new PM_CustomerInfoBll();
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pc_bll.GetPageList(keywords, ref jqgridparam);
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
        ///// <summary>
        ///// 列表视图
        ///// </summary>
        ///// <returns></returns>
        //[ManagerPermission(PermissionMode.Ignore)]
        //public override ActionResult Index()
        //{
        //    return View();
        //}
    }
}