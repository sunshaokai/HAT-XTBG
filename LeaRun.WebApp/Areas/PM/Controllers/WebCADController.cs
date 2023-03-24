using CADImport;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using WebCAD;

using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Threading;
using Newtonsoft.Json;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    public class WebCADController : Controller
    {
        PM_tdgl_fileBll PM_tdgl_fileBll = new PM_tdgl_fileBll();
        //
        // GET: /PM/WebCAD/
        [ValidateInput(false)]
        public ActionResult Index(string KeyValue)
        {
            PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
            //string filename = Server.UrlDecode(entity.FileName);//文件名称
            //string fileextension = Server.UrlDecode(entity.FileExtensions);//文件后缀名
            //string filepath = Server.UrlDecode(entity.FilePath);//文件虚拟路径
            //ViewBag.DrawingFile = Server.MapPath(filepath);
            
            //ViewBag.DrawingFile = Path.Combine(Server.MapPath("~/Resource/Document"), "testcad.dwg");
            ViewBag.DrawingFile = Server.MapPath(entity.FilePath);
            ViewBag.DrawingID = DrawingManager.Add(null, ViewBag.DrawingFile).Id;
            return View();
        }

        /*
        [HttpPost]
        public ActionResult Index(HttpPostedFileBase file)
        {
            //限定格式
            string[] feArr = {".jpg", ".jpeg", ".gif", ".png", ".dwg", ".dxf", ".lsp",".hpgl", ".plt", ".cgm", ".emf", ".step", ".stp", ".iges", ".brep", ".sat"};
            if (file == null || string.IsNullOrEmpty(file.FileName) || file.ContentLength == 0)
            {
                Response.Write("<script type='text/javascript'>alert('无效的文件！');</script >");
                return View();//会刷新页面，返回bug页
            }
            else
            {
                string FileEextension = Path.GetExtension(file.FileName);
                if (Array.IndexOf<string>(feArr, FileEextension) == -1)
                {
                    Response.Write("<script type='text/javascript'>alert('不支持的文件格式！');</script >");
                    return View();//会刷新页面，返回bug页
                }
            }

            //if (file.ContentLength > 0)
            //{
                var fileName = Path.GetFileName(file.FileName);
                var dir = Directory.CreateDirectory(Server.MapPath("~/Resource/DocumentCache")).FullName;
                var path = Path.Combine(dir, fileName);
                file.SaveAs(path);

                ViewBag.DrawingFile = path;
                ViewBag.DrawingID = DrawingManager.Add(null, path).Id;
            //}

            return View();
        }
        */
        /**/
        [HttpPost]
        public ActionResult Index(HttpPostedFileBase Filedata)//uploadify 上传插件 HttpPostedFileBase 用 Filedata
        {
            //没有文件上传，直接返回
            if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
            {
                return HttpNotFound();
            }
            var fileName = Path.GetFileName(Filedata.FileName);
            var dir = Directory.CreateDirectory(Server.MapPath("~/Resource/DocumentCache")).FullName;
            var path = Path.Combine(dir, fileName);
            Filedata.SaveAs(path);

            ViewBag.DrawingFile = path;
            ViewBag.DrawingID = DrawingManager.Add(null, path).Id;

            return PartialView();
        }

        [HttpPost]
        public ActionResult PartialCADControl(HttpPostedFileBase Filedata)//uploadify 上传插件 HttpPostedFileBase 用 Filedata
        {
            //没有文件上传，直接返回
            if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
            {
                return HttpNotFound();
            }
            var fileName = Path.GetFileName(Filedata.FileName);
            var dir = Directory.CreateDirectory(Server.MapPath("~/Resource/DocumentCache")).FullName;
            var path = Path.Combine(dir, fileName);
            Filedata.SaveAs(path);

            ViewBag.DrawingFile = path;
            ViewBag.DrawingID = DrawingManager.Add(null, path).Id;

            return PartialView();
        }
    }
}
