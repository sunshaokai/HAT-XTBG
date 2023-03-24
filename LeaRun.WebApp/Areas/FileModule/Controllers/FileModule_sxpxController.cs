using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using LeaRun.DataAccess;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.Mvc;

using System.IO;
namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    /// <summary>
    /// FileModule_sxpx[FileModule_sxpx]¿ØÖÆÆ÷
    /// </summary>
    public class FileModule_sxpxController : PublicController<FileModule_sxpx>
    {
        FileModule_sxpxBll bll = new FileModule_sxpxBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);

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
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "Òì³£´íÎó£º" + ex.Message);
                return null;
            }
        }
        public ActionResult information()
            {
            string UserId = ManageProvider.Provider.Current().UserId;
            string sql = string.Format(@"select * from Base_User where UserId = '{0}'", UserId);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(ListData.Rows[0]["UserId"]);
            string strJson = base_user.ToJson();
            return Content(strJson);
        }
    }
}
  