using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;
using LeaRun.WebApp.Areas.FlowModule.Models;
using LeaRun.DataAccess;
using LeaRun.WebApp.Areas.CommonModule.Controllers;
using System.Collections;
using System.Data.Common;
using System.Reflection;
using System.Text;
using LeaRun.Utilities.Base.Model;
using System.Linq;
using System.Diagnostics.Contracts;
using LeaRun.WebApp._01_Extension;

namespace LeaRun.WebApp.Areas.DP.Controllers
{
    /// <summary>
    /// ChartController
    /// </summary>
    public class DPController : PublicController<Base_User>
    {
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult IndexNew()
        {
            return View("Index");
        }
    }
}