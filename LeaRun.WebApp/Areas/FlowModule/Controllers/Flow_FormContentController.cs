using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using LitJson;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OAAPI.Controllers
{
    public class Flow_FormContentController : ApiController
    {
        public JsonResult Get()
        {
            List<DL_CD> modelList = DataFactory.Database().FindList<DL_CD>(@"SELECT * from DL_CD");
            JsonResult result = new JsonResult();
            result.Data = modelList.ToArray();
            return result;
        }
        Flow_FormContentBll formContentBLL = new Flow_FormContentBll();
        // GET api/<controller>/5
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>

        // POST api/<controller>
        [System.Web.Http.HttpPost]
        public JsonResult getPageData(string userId)
        {
            List<Flow_FormContent> list = formContentBLL.GeExaminetListByUserId("", userId);
            var query = (from r in list
                         select new FormContentModel()
                         {
                             Id = r.Id,
                             OrdNo = r.OrdNo,
                             Title = r.Title,
                             UserId = r.UserId,
                             UserName = DataFactory.Database().FindEntity<Base_User>("UserId", r.UserId).RealName,
                             FormId = r.FormId,
                             FormLevel = r.FormLevel,
                             CreateTime = r.CreateTime,
                             TimeOut = r.TimeOut,
                             CurrentStep = formContentBLL.GetCurrentFormStep(r),
                             CurrentStepStateId = formContentBLL.GetCurrentFormStepStateId(r),
                             CurrentStepUserId = formContentBLL.GetCurrentFormStepUserId(r),
                             CurrentAngetUserId = formContentBLL.GetCurrentFormAngetUserId(r, userId),
                             CurrentState = formContentBLL.GetCurrentFormState(r),
                             IsExternal = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).IsExternal,
                             ExternalURL = DataFactory.Database().FindEntity<Flow_Form>("Id", r.FormId).ExternalURL
                         });

            var json = new
            {
                total = query.Where(u => (u.CurrentStepUserId.Contains(userId)) || u.CurrentAngetUserId.Contains(userId)).Count(),
                rows = query.Where(u => (u.CurrentStepUserId.Contains(userId)) || u.CurrentAngetUserId.Contains(userId)).ToArray()
            };
         
            JsonResult result = new JsonResult();
            result.Data = json;
            return result;
        }
       
    }
}