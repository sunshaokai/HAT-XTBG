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
    /// OA_ZWDJ[职位等级]控制器
    /// </summary>
    public class OA_ZWDJController : PublicController<OA_ZWDJ>
    {
        OA_ZWDJBll OA_ZWDJbll = new OA_ZWDJBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, string type, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_ZWDJbll.GetPageList(keywords,type, ref jqgridparam);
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
        public ActionResult ZWDJSelect()
        {
            return View();
        }
        public ActionResult ZWDxzzw()
        {
            return View();
        }
        public ActionResult ZWDZJxz()
        {
            return View();
        }
        /// <summary>
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult SetFormNew(string KeyValue)
        {
            OA_ZWDJ oA_ZWDJ = DataFactory.Database().FindEntity<OA_ZWDJ>(KeyValue);
            if (oA_ZWDJ == null)
            {
                return Content("");
            }
            DataTable dt = repositoryfactory.Repository().FindTableBySql(@"select a.*,b.FullName as typename from OA_ZWDJ a 
left join Base_DataDictionaryDetail b on a.type = b.Code
left join Base_DataDictionary c on b.DataDictionaryId = c.DataDictionaryId where 1 = 1 and c.Code = 'PostCategory' and id='"+ KeyValue + "'");
            string strJson = oA_ZWDJ.ToJson();
            if (dt != null && dt.Rows.Count > 0)
            {
                strJson = strJson.Insert(1, "\"typename\":\"" + dt.Rows[0]["typename"].ToString() + "\",");
            }
            return Content(strJson);
        }
    }
}