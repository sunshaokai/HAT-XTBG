using LeaRun.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    public class WorkFlowDesignerController : PublicController<Flow_Form>
    {
        //
        // GET: /WorkFlowDesigner/
        public ActionResult Open()
        {
            return View();
        }

        public ActionResult Open_Tree()
        {
            return View();
        }

        public ActionResult Open_List()
        {
            return Open_List(null);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Open_List(FormCollection collection)
        {
            //Business.Platform.WorkFlow bwf = new Business.Platform.WorkFlow();
            //string name = string.Empty;
            //string type = Request.QueryString["typeid"];
            //if (collection != null)
            //{
            //    name = Request.Form["flow_name"];
            //}

            //IEnumerable<Data.Model.WorkFlow> flows = bwf.GetAll().Where(p => p.Status != 4);
            //if (!name.IsNullOrEmpty())
            //{
            //    flows = flows.Where(p => p.Name.IndexOf(name) >= 0);
            //}
            //ViewBag.Name = name;
            return View();
        }

      

        public ActionResult Set_Flow()
        {
            return View();
        }

       

       


        public ActionResult Set_Step()
        {
            return View();
        }

        public ActionResult Set_SubFlow()
        {
            return View();
        }

        public ActionResult Set_Line()
        {
            return View();
        }

        public ActionResult Opation()
        {
            return View();
        }

        public ActionResult Save()
        {
            return View();
        }

        public ActionResult Install()
        {
            return View();
        }

        public ActionResult UnInstall()
        {
            return View();
        }

        public ActionResult SaveAs()
        {
            return View();
        }

     
    }
}
