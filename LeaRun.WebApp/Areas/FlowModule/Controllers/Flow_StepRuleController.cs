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
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    /// <summary>
    /// Flow_StepRule[Flow_StepRule]控制器
    /// </summary>
    public class Flow_StepRuleController : PublicController<Flow_StepRule>
    {
        Flow_StepRuleBll stepRuleBll = new Flow_StepRuleBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string StepId, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = stepRuleBll.GridPageListJson(StepId, ref jqgridparam);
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

        public ActionResult FormNew(string KeyValue)
        {
            Flow_Form model = DataFactory.Database().FindEntity<Flow_Form>(KeyValue);
            //得到已经选择的字段
            StringBuilder sb = new StringBuilder();
            //获得对象的类型，model
            Type formType = model.GetType();
            //查找名称为"A-Z"的属性
            string[] arrStr = { "AttrA", "AttrB", "AttrC", "AttrD", "AttrE", "AttrF", "AttrG", "AttrH", "AttrI", "AttrJ", "AttrK"
                                  , "AttrL", "AttrM", "AttrN", "AttrO", "AttrP", "AttrQ", "AttrR", "AttrS", "AttrT", "AttrU"
                                  , "AttrV", "AttrW", "AttrX", "AttrY", "AttrZ"};
            List<Flow_FormAttr> li = new List<Flow_FormAttr>();
            foreach (string str in arrStr)
            {
                object o = formType.GetProperty(str).GetValue(model, null);
                if (o != null)
                {
                    Flow_FormAttr attr = DataFactory.Database().FindEntity<Flow_FormAttr>(o.ToString());
                    li.Add(attr);
                }
            }
            ViewBag.AttrList = li;

            List<Flow_Step> stepList = DataFactory.Database().FindList<Flow_Step>(" and FormId = '20230115132330570201697f0cbd5d2'");
            ViewBag.StepList = stepList;
            return View(model);
        }
    }
}