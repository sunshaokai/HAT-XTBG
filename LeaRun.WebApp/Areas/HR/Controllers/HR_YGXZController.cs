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
    /// HR_YGXZ[HR_YGXZ]控制器
    /// </summary>
    public class HR_YGXZController : PublicController<HR_YGXZ>
    {
        HR_YGXZBll hr_ygxzbll = new HR_YGXZBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string departid, string username, string year, string month, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_ygxzbll.GetPageList(departid, username, year, month, ref jqgridparam);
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
      
        [LoginAuthorize]
        public ActionResult CreateYgxzData(string departid, string username, string year, string month, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_ygxzbll.CreateYgxzData(departid, username, year, month, ref jqgridparam);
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
        /// 根据userId获取员工信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ActionResult GetUserInfoByUserID(string userId,string year, string month)
        {
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(userId);

            HR_YGJX hr_ygjx = DataFactory.Database().FindEntityByWhere<HR_YGJX>(" and year="+year+" and month="+month+" and userid='"+userId+"'");

            List<Base_DataDictionaryDetail> base_datadictionarydetail = DataFactory.Database().FindListBySql<Base_DataDictionaryDetail>("select * from Base_DataDictionaryDetail where DataDictionaryId='bfdcb7d7-bd73-4f9c-a0d4-d5983f9ef373'");
            decimal gs = 0;
            if (Convert.ToDecimal(base_user.xrzxz) > 3500)
            {
                decimal nsgz = Convert.ToDecimal(base_user.xrzxz) - 3500;
                
                for (int i = 0; i < base_datadictionarydetail.Count; i++)
                {
                    string[] strVal = base_datadictionarydetail[i].FullName.Split('-');
                    if (nsgz >= Convert.ToDecimal(strVal[0]) && nsgz < Convert.ToDecimal(strVal[1]))
                    {
                        gs = nsgz * Convert.ToDecimal(strVal[2]) - Convert.ToDecimal(strVal[3]); ;
                    }
                }
            }
           

            var JsonData = new {
                userinfo = base_user,
                ygjx = hr_ygjx,
                gs = gs
            };
            return Content(JsonData.ToJson());
        }

    }
}