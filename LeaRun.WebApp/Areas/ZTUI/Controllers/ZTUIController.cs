using BP.En;
using BP.Sys;
using BP.WF.Template;
using LeaRun.Business;
using LeaRun.Business.QA;
using LeaRun.Entity;
using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.ZTUI.Controllers
{
    public class ZTUIController : PublicController<ZTUI_AttrMain>
    {
        public ActionResult IndexProView()
        {
            return View();
        }
        /// <summary>
        /// 存储组态文件
        /// </summary>
        [HttpPost]
        public ActionResult SaveAttrInfo(string data,string KeyValue, string ztdpname)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    ZTUI_AttrMain Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    Oldentity.Modify(KeyValue);
                    Oldentity.ztdpname = ztdpname;
                    Oldentity.ztdpcontent = data;
                    IsOk = repositoryfactory.Repository().Update(Oldentity);
                    this.WriteLog(IsOk, Oldentity, Oldentity, KeyValue, Message);
                }
                else
                {
                    ZTUI_AttrMain entity = new ZTUI_AttrMain();
                    entity.Create();
                    entity.ztdpname = ztdpname;
                    entity.ztdpcontent = data;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "操作成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 存储组态文件
        /// </summary>
        [HttpPost]
        public ActionResult GetAttrInfo(string KeyValue)
        {
            try
            {
                ZTUI_AttrMain entity = DataFactory.Database().FindEntity<ZTUI_AttrMain>(KeyValue);
                return Content(entity.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        [HttpPost]
        public JsonResult GetListDeviceid(GridPager pager)
        {
            List<UIZT_deviceid_data> list = DataFactory.Database().FindList<UIZT_deviceid_data>();
            var json = new
            {
                total = pager.totalRows,
                rows = list.ToArray()

            };
            return Json(json);
        }
        [HttpPost]
        public JsonResult RandomData(string list)
        {
            string postData = UtilsHelper.HttpPost("http://localhost:5000/IotShart",list);
            List<devicedata> listEntity = list.JonsToList<devicedata>();
            foreach (devicedata item in listEntity)
            {
                if (item.devIndex == "8"|| item.devIndex == "16"|| item.devIndex == "11")
                {
                    Random random = new Random();
                    item.nowValue = random.Next(0, 2).ToString();
                }
                if (item.devIndex == "14" || item.devIndex == "15" || item.devIndex == "5")
                {
                    Random random = new Random();
                    item.nowValue = random.Next(0, 100).ToString();
                }
            }
            var json = new
            {
                rows = listEntity.ToArray()
            };
            return Json(json);
        }
       
    }
    

    public class devicedata { 
    public string dev { get; set; }
    public string devIndex { get; set; }
    public string devname { get; set; }
    public string nowValue { get; set; }
    }
}
