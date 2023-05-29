using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Collections;
using System.IO;
using LeaRun.Entiy;
using ServiceStack;

namespace LeaRun.WebApp.Areas.OA.Controllers
{

    /// <summary>
    /// OA_SQDKF[OA_SQDKF]控制器
    /// </summary>
    public class OA_SQDKFController : PublicController<OA_SQDKF>
    {
        OA_SQDKFBll bll = new OA_SQDKFBll();
        public ActionResult SelectUp()
        {
            return View();
        }
        public override ActionResult Form()
        {
            Flow_Form formModel = DataFactory.Database().FindEntityBySql<Flow_Form>(string.Format("select * from Flow_Form where OrdName='{0}'", "OA_SQDKF"));
            ViewBag.FormId = formModel.Id;
            if (Request.Params["KeyValue"] == null)
            {
                return View(new OA_SQDKF());
            }
            else
            {
                return View(DataFactory.Database().FindEntity<OA_SQDKF>(Request.Params["KeyValue"]));
            }
        }

        public ActionResult GridPageListJson(string keywords,string AWtlx,string ISST, string useyear, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, AWtlx, ISST, useyear, playear, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult ProblemDetail(string id)
        {
            string sql = string.Format(@"select * from OA_SQDKF where id='{0}'", id);
            DataTable da = DataFactory.Database().FindTableBySql(sql);
            return Content(da.ToJson());
        }
        public ActionResult StateUp(string id)
        {
            string sql = string.Format(@"select * from OA_SQDKF where id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string html = "";
            if (dt.Rows[0]["state"].ToString() == "已登记")
            {
                html = "<li><span style='color:red'>1、(已登记)</span><p><span>问题登记(" + dt.Rows[0]["Apdate"].ToString() + ")<br/>问题已登记<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
            }
            if (dt.Rows[0]["state"].ToString() == "已分配")
            {
                html += "<li><span style='color:red'>2、(已分配)</span><p><span>问题分配处理人(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已分配处理人，处理人:" + dt.Rows[0]["ACLR"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>1、(已登记)</span><p><span>问题登记(" + dt.Rows[0]["Apdate"].ToString() + ")<br/>问题已登记<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
            }
            if (dt.Rows[0]["state"].ToString() == "已安排")
            {
                html += "<li><span style='color:red'>3、(已安排)</span><p><span>问题安排(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已安排计划，" + dt.Rows[0]["AJHKSJ"].ToString() + "~" + dt.Rows[0]["AJHJSS"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>2、(已分配)</span><p><span>问题分配处理人(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已分配处理人，处理人:" + dt.Rows[0]["ACLR"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>1、(已登记)</span><p><span>问题登记(" + dt.Rows[0]["Apdate"].ToString() + ")<br/>问题已登记<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
            }
            if (dt.Rows[0]["state"].ToString() == "处理中")
            {
                html += "<li><span style='color:red'>4、(处理中)</span><p><span>问题处理中(" + dt.Rows[0]["ACLZSJ"].ToString() + ")<br/>问题处理中<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>3、(已安排)</span><p><span>问题安排(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已安排计划，" + dt.Rows[0]["AJHKSJ"].ToString() + "~" + dt.Rows[0]["AJHJSS"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>2、(已分配)</span><p><span>问题分配处理人(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已分配处理人，处理人:" + dt.Rows[0]["ACLR"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>1、(已登记)</span><p><span>问题登记(" + dt.Rows[0]["Apdate"].ToString() + ")<br/>问题已登记<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
            }
            if (dt.Rows[0]["state"].ToString() == "已完成")
            {
                html += "<li><span style='color:blue'>5、(已完成)</span><p><span>问题处理完成(" + dt.Rows[0]["CLWCSJ"].ToString() + ")<br/>问题已处理完成<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>4、(处理中)</span><p><span>问题处理中(" + dt.Rows[0]["ACLZSJ"].ToString() + ")<br/>问题处理中<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>3、(已安排)</span><p><span>问题安排(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已安排计划，" + dt.Rows[0]["AJHKSJ"].ToString() + "~" + dt.Rows[0]["AJHJSS"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>2、(已分配)</span><p><span>问题分配处理人(" + dt.Rows[0]["ACLSJ"].ToString() + ")<br/>问题已分配处理人，处理人:" + dt.Rows[0]["ACLR"].ToString() + "<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
                html += "<li><span style='color:red'>1、(已登记)</span><p><span>问题登记(" + dt.Rows[0]["Apdate"].ToString() + ")<br/>问题已登记<strong style='color:blue'>[已发邮件]</strong></span></p></li>";
            }
            return Content(new JsonMessage { Message = html }.ToString());

        }
        public ActionResult GetGridListValue(string keyValue)
        {
            string sqlSelesOrder = string.Format(@"    select case when  max(Apn) is null then '{3}' else max(Apn)+1 end as Apn
  from OA_SQDKF where year(createdate) = '{0}' and month(createdate) = '{1}' and day(createdate) = '{2}' ", DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString(), DateTime.Now.Day.ToString(), DateTime.Now.ToString("yyyyMMdd") + "01");
            DataTable da = DataFactory.Database().FindTableBySql(sqlSelesOrder);
            var json = new
            {
                row = da.Rows[0]["Apn"].ToString()
            };
            return Content(json.ToJson());
        }
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        /// <summary>
        /// 增改
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        /// 
        public ActionResult SubmitFormTo(OA_SQDKF entity, string KeyValue)
        {
            try
            {
                OA_SWJB swjb = new OA_SWJB();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_SQDKF Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.state = "已登记";
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    WeiXinHelper.SendEmailQW(new List<string>() { "20018416" }, null, null, null, "【服务申请通知】" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "", "以下是开发申请提醒<br/>" + ManageProvider.Provider.Current().UserName + "给您发了一个[" + entity.AWtlx + "]，请及时指派人员处理！");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() {"kyle.sun@herm-archer.com"}, null, new List<string>() { "Kyle.Sun@herm-archer.com" }, null, "【服务申请通知】"+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"" ,"以下是开发申请提醒<br/>"+ManageProvider.Provider.Current().UserName + "给您发了一个["+entity.AWtlx+"]，请及时指派人员处理！");
                    #region 作废新增
                    //swjb.id = Guid.NewGuid().ToString();
                    //swjb.mainid = entity.id;
                    ////标题
                    //swjb.title = entity.Apdpt;
                    ////内容
                    //swjb.jbnr = entity.Dprd;
                    //swjb.state = "事务交办中";
                    //swjb.jbrid = ManageProvider.Provider.Current().UserId;
                    //swjb.jbrname = ManageProvider.Provider.Current().UserName;
                    //swjb.jssj = DateTime.Now;
                    //swjb.xqrname= ManageProvider.Provider.Current().UserName;
                    //swjb.userid = ManageProvider.Provider.Current().UserId;
                    //swjb.jjcd = entity.Shad;
                    //DataFactory.Database().Insert(swjb); 
                    #endregion
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message,CreateId = entity.GetId().ToString() }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult ZPBInd(string KeyValue)
        {
            try
            {
                OA_SWJB swjb = new OA_SWJB();
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_SQDKF Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    swjb.id = Guid.NewGuid().ToString();
                    swjb.mainid = Oldentity.id;
                    //标题
                    swjb.title = Oldentity.Apdpt;
                    //内容
                    swjb.jbnr = Oldentity.Dprd;
                    swjb.state = "事务交办中";
                    swjb.jbrid = ManageProvider.Provider.Current().UserId;
                    swjb.jbrname = ManageProvider.Provider.Current().UserName;
                    swjb.jssj = DateTime.Now;
                    swjb.xqrname = ManageProvider.Provider.Current().UserName;
                    swjb.userid = ManageProvider.Provider.Current().UserId;
                    swjb.jjcd = Oldentity.Shad;
                    DataFactory.Database().Insert(swjb);

                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = swjb.id }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}
