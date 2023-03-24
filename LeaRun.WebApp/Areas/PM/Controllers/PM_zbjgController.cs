using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Data;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 中标结果登记表控制器
    /// </summary>
    public class PM_zbjgController : PublicController<PM_zbjg>
    {
        PM_zbjgBll pzbll = new PM_zbjgBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pzbll.GetPageList(keywords, ref jqgridparam);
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

        public ActionResult SetContractForm(string KeyValue)
        {
            PM_zbjg pm_zbjg = DataFactory.Database().FindEntity<PM_zbjg>(KeyValue);
            if (pm_zbjg == null)
            {
                return Content("");
            }
            string strJson = pm_zbjg.ToJson();
            //Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_zbjg.CreateUserId);
            //strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//用户RealName

            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_zbjg.ptid);
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称

            PM_CostItem pm_costitem = DataFactory.Database().FindEntity<PM_CostItem>(pm_zbjg.piid);
            strJson = strJson.Insert(1, "\"piname\":\"" + pm_costitem.piname + "\",");
            strJson = strJson.Insert(1, "\"pibudget\":\"" + pm_costitem.pibudget + "\",");
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_zbjg.zid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            return Content(strJson);

        }
    }
}