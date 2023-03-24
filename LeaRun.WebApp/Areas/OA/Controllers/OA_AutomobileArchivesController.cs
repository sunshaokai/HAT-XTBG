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
    /// 车辆管理控制器
    /// </summary>
    public class OA_AutomobileArchivesController : PublicController<OA_AutomobileArchives>
    {
        OA_AutomobileArchivesBll mOA_AutomobileArchivesBll = new OA_AutomobileArchivesBll();
        // GET: /OA/OA_AutomobileArchives/

        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mOA_AutomobileArchivesBll.GetPageList(keywords, ref jqgridparam);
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
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetAutomobileArchivesForm(string KeyValue)
        {
            OA_AutomobileArchives oA_AutomobileArchives = DataFactory.Database().FindEntity<OA_AutomobileArchives>(KeyValue);
            if (oA_AutomobileArchives == null)
            {
                return Content("");
            }
            Base_User base_User = DataFactory.Database().FindEntity<Base_User>(oA_AutomobileArchives.CreateUserId);
            Base_Company base_Company = DataFactory.Database().FindEntity<Base_Company>(oA_AutomobileArchives.CompanyId);
            Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(oA_AutomobileArchives.DepartmentId);
            string strJson = oA_AutomobileArchives.ToJson();
            //创建人
            strJson = strJson.Insert(1, "\"CreateUserName\":\"" + base_User.RealName + "\",");
            //公司
            strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_Company.FullName + "\",");
            //部门
            strJson = strJson.Insert(1, "\"DepartmentName\":\"" + base_Department.FullName + "\",");
            return Content(strJson);
        }
       
    }
}
