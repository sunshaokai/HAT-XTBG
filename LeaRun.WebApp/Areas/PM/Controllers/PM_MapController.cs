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
    /// 材料检查表控制器
    /// </summary>
    public class PM_MapController : PublicController<PM_Map>
    {
        [ManagerPermission(PermissionMode.Ignore)]
        public override ActionResult Index()
        {
            return View();
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult DLIndex()
        {
            return View();
        }
    }
}