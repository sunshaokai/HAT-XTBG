
using BP.En;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Entiy;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_SWFK[事务反馈]控制器
    /// </summary>
    public class OA_SWFKController : PublicController<OA_SWFK>
    {
        OA_SWFKBll oa_swfkbll = new OA_SWFKBll();
        public ActionResult GetSWJBInfo(JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
              
                DataTable ListData = oa_swfkbll.GetPageList( ref jqgridparam);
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

        public ActionResult InsertSWFK(string KeyValue)
        {
            OA_SWFK oa_swfk = new OA_SWFK();
            OA_SWJB oa_swjb = DataFactory.Database().FindEntity<OA_SWJB>(KeyValue);
            string sql = string.Format(@"update OA_SQDKF set ACLZSJ='{0}',state='处理中' where id='{1}'",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),oa_swjb.mainid);
            OA_SQDKF OAs = DataFactory.Database().FindEntityByWhere<OA_SQDKF>(" and id='" + oa_swjb.mainid + "'");
            if (OAs.id!=""&&OAs.id!=null)
            {
                Base_User users = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + OAs.Apt + "'");
                WeiXinHelper.SendEmailQW(new List<string>() { users.Code }, null, null, null, "【开发申请单通知】", "您申请：【" + OAs.AWtlx + "】处理人：" + oa_swjb.username.TrimEnd(',') + "<br/>已开始处理，您的问题！");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { users.Email }, null, null, null, "【开发申请单通知】", "您申请：【" + OAs.AWtlx + "】处理人：" + oa_swjb.username.TrimEnd(',') + "<br/>已开始处理，您的问题！");
                DataTable da = DataFactory.Database().FindTableBySql(sql);
            }
            
            try
            {
                oa_swfk.swid = KeyValue;
                oa_swfk.swkssj = DateTime.Now;
                oa_swfk.isjxz = 1;
                oa_swfk.fkuserid = ManageProvider.Provider.Current().UserId;
                oa_swfk.fkusername = ManageProvider.Provider.Current().UserName;
                oa_swfk.Create();
                int IsOk = repositoryfactory.Repository().Insert(oa_swfk);
                this.WriteLog(IsOk, oa_swfk, null, KeyValue, "事务工作开始进行");
              
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "事务工作开始进行" }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, oa_swfk, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult UpdateSWFK(string KeyValue)
        {
            OA_SWFK oa_swfk = repositoryfactory.Repository().FindEntityBySql("select top 1 * from oa_swfk where swid='"+KeyValue+ "' and isjxz=1");
            oa_swfk.swfksj = DateTime.Now;
            oa_swfk.isjxz = 0;
            oa_swfk.ModifyDate = DateTime.Now;
            oa_swfk.ModifyUserId = ManageProvider.Provider.Current().UserId;
            oa_swfk.ModifyUserName = ManageProvider.Provider.Current().UserName;
            TimeSpan ts = Convert.ToDateTime(oa_swfk.swfksj) - Convert.ToDateTime(oa_swfk.swkssj);
            int IsOk = repositoryfactory.Repository().Update(oa_swfk);
            return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = ts.Minutes.ToString() }.ToString());
        }
        public ActionResult CheckSWFK(string KeyValue)
        {
            OA_SWFK oa_swfk = repositoryfactory.Repository().FindEntityBySql("select top 1 * from oa_swfk where swid='" + KeyValue + "' and isjxz=1");
            bool Success = true;
            if (oa_swfk.isjxz == 1)
            {
                Success = false;
            }
            var json = new {
                Success = Success
            };
            return Content(json.ToJson());
        }
        public ActionResult FormNew()
        {
            ViewBag.userid = ManageProvider.Provider.Current().UserId;
            ViewBag.username = ManageProvider.Provider.Current().UserName;
            return View("Form");
        }
        public ActionResult FormJA()
        {
            //ViewBag.userid = ManageProvider.Provider.Current().UserId;
            //ViewBag.username = ManageProvider.Provider.Current().UserName;
            return View("FormJA");
        }
       
    }
}