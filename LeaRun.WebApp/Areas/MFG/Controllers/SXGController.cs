using LeaRun.Business.MFG;
using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    public class SXGController : PublicController<OA_DeviceUserInfo>
    {
        //
        // GET: /MFG/SBwrong/

        OA_DeviceUserInfoBll SXGBll= new OA_DeviceUserInfoBll();

        public ActionResult Form1()
        {
            return View();
        }
        public ActionResult SXG()
        {
            return View();
        }
        public ActionResult GridPageJsonNewSXG(string keywords,string jgd, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = SXGBll.GetPageListxxx(keywords,jgd, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }
        public ActionResult MSCCZJT()
        {
            return View();
        }
        public ActionResult SubmitFormNew(OA_DeviceUserInfo entity, string KeyValue)
        {
            try
            {
                if (entity.lasttime== "&nbsp;")
                {
                    entity.lasttime = null;
                }
                if (entity.stoptime == "&nbsp;")
                {
                    entity.stoptime = null;
                }
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_DeviceUserInfo Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                }
           
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


    }





}
