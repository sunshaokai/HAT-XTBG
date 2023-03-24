using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.SelectPageInfo.Controllers
{
    public class SelectUtilityController : Controller
    {
        //
        // GET: /SelectControl/SelectUtility/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UserSelect()
        {
            return View();
        }
        public ActionResult UserSelectTo()
        {
            return View();
        }
        /// <summary>
        /// 包含已离职人员
        /// </summary>
        /// <returns></returns>
        public ActionResult UserSelectAll()
        {
            return View();
        }
        public ActionResult IndexUserSelect()
        {
            return View();
        }
        public ActionResult IndexUserSelectTo()
        {
            return View();
        }
        public ActionResult UserMoreSelect()
        {
            return View();
        }
        public ActionResult DepartmentSelect()
        {
            return View();
        }
        public ActionResult PostSelect()
        {
            return View();
        }
        public ActionResult BaseDataDictionaryTreeSelect()
        {
            return View();
        }
        public ActionResult UserSelectCas()
        {
            return View();
        }
        public ActionResult CommonSelect(string code, string aid, string aname)
        {
            ViewBag.Code = code;
            ViewBag.aid = aid;
            ViewBag.aname = aname;
            return View();
        }

        public ActionResult QASelectUsers()
        {
            return View();
        }
    }
}
