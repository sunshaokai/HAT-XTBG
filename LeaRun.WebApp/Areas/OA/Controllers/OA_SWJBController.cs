
using BP.En;
using Common.Wechat.Model;
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.WX.Models;
using LeaRun.Entiy;
using LeaRun.Redis;
using LeaRun.RedisCache;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using Newtonsoft.Json;
using ServiceStack.Redis.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using static Aspose.Pdf.Operator;


namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_SWJB[任务交办]控制器
    /// </summary>
    public class OA_SWJBController : PublicController<OA_SWJB>
    {
        OA_SWJBBll oa_swjbbll = new OA_SWJBBll();
        Base_UserBll base_userbll = new Base_UserBll();
        Base_DepartmentBll base_departmentbll = new Base_DepartmentBll();
        Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
        OA_ScheduleBll oa_ScheduleBll = new OA_ScheduleBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string startTime, string endTime, string title, string state, JqGridParam jqgridparam)
        {
            try
            {
                //OfficeConverter.WordConverterToPdf("D:\\1.doc","D:\\1.pdf");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_swjbbll.GetPageList(startTime, endTime, title, state, ref jqgridparam);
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

        public ActionResult GetSQDKFData()
        {
            string sqlSqdh = string.Format(@"select * from OA_SQDKF");
            DataTable da = DataFactory.Database().FindTableBySql(sqlSqdh);
            return Content(da.ToJson());
        }


        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJsonReport(string personId, string Code, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_swjbbll.GetPageListReport(personId, Code, ref jqgridparam);
                var JsonData = new
                {
                    total = 1,
                    page = 1,
                    records = ListData.Rows.Count,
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

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJsonFK(string startTime, string endTime, string title, string state, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_swjbbll.GetPageListFK(startTime, endTime, title, state, ref jqgridparam);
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
        
        public ActionResult IndexT()
        {
            return View();
        }

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SetSWFKNR(string swjbid)
        {
            try
            {
                DataTable ListData = oa_swjbbll.SetSWFKNR(swjbid);
                var JsonData = new
                {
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
        public ActionResult FormNew()
        {
            ViewBag.userid = ManageProvider.Provider.Current().UserId;
            ViewBag.username = ManageProvider.Provider.Current().UserName;
            return View("Form");
        }

        public ActionResult FormFK()
        {
            ViewBag.userid = ManageProvider.Provider.Current().UserId;
            ViewBag.username = ManageProvider.Provider.Current().UserName;
            return View("FormFK");
        }
        [LoginAuthorize]
        public ActionResult SetXxslsubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_SWFK> lsg = DataFactory.Database().FindList<OA_SWFK>(" and swid='" + KeyValue + "' order by swfksj ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }

        public ActionResult Email(string KeyValue, string xqruserid)
        {
            string strJson = "";
            try
            {
                OA_SWJB Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);

                string[] strReciveUser = Oldentity.xqruserid.Split(',');
                for (var i = 0; i < strReciveUser.Length; i++)
                {
                    if (strReciveUser[i] != "")
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                        sb.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"2\"{0}><b>Hi Team,当你（妳）看到以下数据时，交办任务已完成请核实！</b></td></tr>", " style='border:1 solid;color:red'");
                        sb.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>交办内容</td></tr>", " style='border:1 solid;'");
                        string styleTd = " style='border:1px dashed green;'";
                        Base_User base_User = DataFactory.Database().FindEntity<Base_User>(strReciveUser[i]);
                        sb.Append("<tr>");
                        sb.AppendFormat("<td {1}>{0}</td>", Oldentity.title, styleTd);
                        sb.AppendFormat("<td {1}>{0}</td>", Oldentity.jbnr, styleTd);
                        sb.Append("</tr>");
                        sb.Append("</table>");
                        WeiXinHelper.SendEmailQW(new List<string>() { base_User.Code }, null, null, null, "【任务反馈】" + ManageProvider.Provider.Current().UserName + "完成了一个任务内容，请注意查收！",sb.ToString());
                        //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { base_User.Email }, null, null, null, "【任务反馈】" + ManageProvider.Provider.Current().UserName + "完成了一个任务内容，请注意查收！",         sb.ToString());
                    }
                }
            }
            catch (Exception )
            {

            }
            finally
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("update oa_swjb set isemail = 1 where id = '{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    strJson = success.ToJson();
                }
            }
            return Content(strJson);
        }
        public ActionResult SubmitFormJA(OA_SWJB entity, string KeyValue, string isemails)
        {
            //OA_SWJB Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
            entity.Modify(KeyValue);
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("update [YZDB_LJQXTBGZS].[dbo].[OA_SWJB] set JaReason='{0}',XiYan='{1}' where id='{2}'", entity.JaReason, entity.XiYan, KeyValue));
            int IsOk = repositoryfactory.Repository().ExecuteBySql(sb);
            if (IsOk == 1)
            {
                OA_SWJB oa_swjb = DataFactory.Database().FindEntity<OA_SWJB>(KeyValue);
                Base_User base_user = DataFactory.Database().FindEntity<Base_User>(oa_swjb.CreateUserId);
                StringBuilder sBuilder = new StringBuilder();
                sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"4\"{0}><b>Hi Team,当你（妳）看到以下数据时，请认真对待！</b></td></tr>", " style='border:1 solid;color:red'");
                sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>结案原因</td><td rowspan=\"1\"{0}>结案详细原因</td><td rowspan=\"1\"{0}>操作地址</td></tr>", " style='border:1 solid;'");
                string styleTd = " style='border:1px dashed green;'";
                sBuilder.Append("<tr>");
                sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.title, styleTd);
                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.JaReason, styleTd);
                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.XiYan, styleTd);
                sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost/OA/OA_SWJB/SetSwjbJa?KeyValue=" + KeyValue + "&isJa=1'>同意结案</a>&nbsp;<a href='http://localhost/OA/OA_SWJB/SetSwjbJa?KeyValue=" + KeyValue + "&isJa=2'>不同意结案</a>", styleTd);
                sBuilder.Append("</tr>");
                sBuilder.Append("</table>");
                WeiXinHelper.SendEmailQW(new List<string>() { base_user.Code }, null, null, null, "【任务结案】" + ManageProvider.Provider.Current().UserName + "结案了一个任务内容，请注意查收！", sBuilder.ToString());
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { base_user.Email }, null, null, null, "【任务结案】" + ManageProvider.Provider.Current().UserName + "结案了一个任务内容，请注意查收！",sBuilder.ToString());//userentity.Email
                string sql = string.Format(@" update OA_SQDKF set CLWCSJ='{1}',state='已完成' where id='{0}'", oa_swjb.mainid, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                DataFactory.Database().FindTableBySql(sql);
                OA_SQDKF OAs = DataFactory.Database().FindEntityByWhere<OA_SQDKF>(" and id='" + oa_swjb.mainid + "'");
                if (OAs.id!=""&&OAs.id!=null)
                {
                    Base_User users = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + OAs.Apt + "'");
                    WeiXinHelper.SendEmailQW(new List<string>() { users.Code }, null, null, null, "【开发申请单通知】", "您申请的：【" + OAs.AWtlx + "】处理人：" + oa_swjb.username.TrimEnd(',') + "<br/>已处理完成。<br/>若有疑问在联系ISS！");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { users.Email }, null, null, null, "【开发申请单通知】", "您申请的：【" + OAs.AWtlx + "】处理人：" + oa_swjb.username.TrimEnd(',') + "<br/>已处理完成。<br/>若有疑问在联系ISS！");
                }
                
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = "结案信息提交成功" }.ToString());
            }
            else
            {
                return Content(new JsonMessage { Success = false, Code = entity.id.ToString(), Message = "结案信息提交失败" }.ToString());
            }
        }

        public ActionResult SetSwjbJa(string KeyValue, string isJa)
        {
            //update 语句
            if (isJa == "1")
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("update oa_swjb set state = '事务结束' where id = '{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    OA_SWJB oa_swjb = DataFactory.Database().FindEntity<OA_SWJB>(KeyValue);
                    string[] strReciveUser = oa_swjb.userid.Split(',');
                    for (var i = 0; i < strReciveUser.Length; i++)
                    {
                        if (strReciveUser[i] != "")
                        {
                            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(strReciveUser[i]);
                            StringBuilder sBuilder = new StringBuilder();
                            sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                            sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"4\"{0}><b>Hi Team,当你（妳）看到以下数据时，请认真对待！</b></td></tr>", " style='border:1 solid;color:red'");
                            sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>结案原因</td><td rowspan=\"1\"{0}>结案详细原因</td><td rowspan=\"1\"{0}>结案结果</td></tr>", " style='border:1 solid;'");
                            string styleTd = " style='border:1px dashed green;'";
                            sBuilder.Append("<tr>");
                            sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.title, styleTd);
                            sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.JaReason, styleTd);
                            sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.XiYan, styleTd);
                            sBuilder.AppendFormat("<td {1}>{0}</td>", "同意结案", styleTd);
                            sBuilder.Append("</tr>"); 
                            sBuilder.Append("</table>");
                            WeiXinHelper.SendEmailQW(new List<string>() { base_user.Code }, null, null, null, "【任务结案】" + oa_swjb.jbrname + "结案了一个任务内容，请注意查收！", sBuilder.ToString());
                            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { base_user.Email }, null, null, null, "【任务结案】" + oa_swjb.jbrname + "结案了一个任务内容，请注意查收！",sBuilder.ToString());//userentity.Email
                            ViewBag.Message = "结案成功！";
                        }
                    }
                }
            }
            else
            {
                OA_SWJB oa_swjb = DataFactory.Database().FindEntity<OA_SWJB>(KeyValue);
                string[] strReciveUser = oa_swjb.userid.Split(',');
                for (var i = 0; i < strReciveUser.Length; i++)
                {
                    if (strReciveUser[i] != "")
                    {
                        Base_User base_user = DataFactory.Database().FindEntity<Base_User>(strReciveUser[i]);
                        StringBuilder sBuilder = new StringBuilder();
                        sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                        sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"4\"{0}><b>Hi Team,当你（妳）看到以下数据时，请认真对待！</b></td></tr>", " style='border:1 solid;color:red'");
                        sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>结案原因</td><td rowspan=\"1\"{0}>结案详细原因</td><td rowspan=\"1\"{0}>结案结果</td></tr>", " style='border:1 solid;'");
                        string styleTd = " style='border:1px dashed green;'";
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.title, styleTd);
                        sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.JaReason, styleTd);
                        sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.XiYan, styleTd);
                        sBuilder.AppendFormat("<td {1}>{0}</td>", "不同意结案", styleTd);
                        sBuilder.Append("</tr>");
                        sBuilder.Append("</table>");
                        WeiXinHelper.SendEmailQW(new List<string>() { base_user.Code }, null, null, null, "【任务结案】" + oa_swjb.jbrname + "结案了一个任务内容，请注意查收！", sBuilder.ToString());
                        //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { base_user.Email }, null, null, null, "【任务结案】" + oa_swjb.jbrname + "结案了一个任务内容，请注意查收！",    sBuilder.ToString());
                        ViewBag.Message = "结案成功！";
                    }
                }
                ViewBag.Message = "未能结案！";
            }
            return View("IndexJaDisplay");
        }

        public ActionResult CLUpdate(string KeyValue)
        {
            string sql = string.Format(@" select ADHSJ,Apt,ACLR,AWtlx from OA_SQDKF where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows[0]["ADHSJ"].ToString()==""|| dt.Rows[0]["ADHSJ"].ToString() == null)
            {
                string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string ssql = string.Format(" update  OA_SQDKF set  ADHSJ='{0}' where id='{1}'",time,KeyValue);
                DataFactory.Database().FindTableBySql(ssql);
                Base_User users = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + dt.Rows[0]["Apt"].ToString() + "'");
                WeiXinHelper.SendEmailQW(new List<string>() { users.Code }, null, null, null, "【任务交办】", "Hi Team<br/> 您申请的【" + dt.Rows[0]["AWtlx"].ToString() + "】,处理人：" + dt.Rows[0]["ACLR"] + " 已接收的您的问题！");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { users.Email }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "【任务交办】", "Hi Team<br/> 您申请的【"+dt.Rows[0]["AWtlx"].ToString() +"】,处理人："+dt.Rows[0]["ACLR"]+" 已接收的您的问题！");
                return Content("操作成功。已收到！");
            }
            else
            {
                return Content("已接收,请勿重复提交！");
            }
        }

        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitFormNew(OA_SWJB entity, string KeyValue, string isemails, string State)
        {
            try
            {
                int IsOk = 0;
                string a = isemails;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_SQDKF sqd = new OA_SQDKF();
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    entity.state = State;
                    entity.xqruserid = ManageProvider.Provider.Current().UserId;
                    entity.xqrname = ManageProvider.Provider.Current().UserName;
                    if (entity.CreateUserId==""|| entity.CreateUserId==null)
                    {
                        entity.CreateUserId = "D992EA8C-3C37-4768-AAD0-6256B345697B";
                    }
                    if (entity.CreateUserName == "" || entity.CreateUserName == null)
                    {
                        entity.CreateUserName = "孙少凯";
                    }
                    if (entity.CreateDate == null )
                    {
                        entity.CreateDate = DateTime.Now;
                    }

                    OA_SWJB Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    string sst = string.Format(@" select * from OA_SWJB where mainid ='{0}'",Oldentity.mainid);
                    DataTable ret = DataFactory.Database().FindTableBySql(sst);
                    if (ret.Rows.Count>0)
                    {
                        for (int i = 0; i < ret.Rows.Count; i++)
                        {
                            if (ret.Rows[i]["username"].ToString() == entity.username)
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：该人员已经被指派过了！" }.ToString());
                            }
                        }
                    }
                    entity.Modify(KeyValue);
                    string sql = string.Format(@"SELECT count(*) as count FROM [YZDB_LJQXTBGZS].[dbo].[OA_SWFK] where swid='{0}'", KeyValue);
                    string s = entity.state;
                    DataTable intSwfk = DataFactory.Database().FindTableBySql(sql);
                    if (intSwfk.Rows[0]["count"].ToString() == "0" && entity.state == "事务结束")
                    {
                        return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = "没有反馈信息,无法结束事务！" }.ToString());
                    }
                    IsOk = repositoryfactory.Repository().Update(entity);
                    string sqlt = string.Format(@" update OA_SQDKF set Ajhksj='{0}',ajhjss='{1}',ACLR='{3}',ACLSJ='{4}',state='{5}' where id='{2}'",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),entity.jssj, Oldentity.mainid,entity.username.TrimEnd(','), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),"已安排");
                    DataFactory.Database().FindTableBySql(sqlt);
                    OA_SQDKF OAs = DataFactory.Database().FindEntityByWhere<OA_SQDKF>(" and id='" + Oldentity.mainid + "'");
                    if (OAs.id!=""&&OAs.id!=null)
                    {
                        Base_User users = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + OAs.Apt + "'");
                        IList<attachment> attachments = new List<attachment>();
                        attachments.Add(new attachment { file_name= "test.xlsx", content="D:\\test.xlsx" });
                        attachments.Add(new attachment { file_name= "test2.xlsx", content="D:\\test2.xlsx" });
                        WeiXinHelper.SendEmailQW(new List<string>() { users.Code }, null, null, null, "【开发申请单通知】", "您申请：【" + OAs.AWtlx + "】ISS经理已安排人员处理。处理人：" + entity.username.TrimEnd(',') + "");
                        //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { users.Email }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "【开发申请单通知】", "您申请：【" + OAs.AWtlx + "】ISS经理已安排人员处理。处理人：" + entity.username.TrimEnd(',') + "");

                        StringBuilder sBuilder = new StringBuilder();
                        sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                        sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"6\"{0}><b>Hi Team,当你（妳）看到以下数据时，请认真对待！</b></td></tr>", " style='border:1 solid;color:red'");
                        //sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>预期（Minutes）</td><td rowspan=\"1\"{0}>交期</td><td rowspan=\"1\"{0}>任务状态</td><td rowspan=\"1\"{0}>交办内容</td><td rowspan=\"1\"{0}>状态</td></tr>", " style='border:1 solid;'");
                        string styleTd = " style='border:1px dashed green;'";
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat(" <td rowspan=\"1\" style='border:1 solid; background-color:#94E61A;'>任务标题</td> <td {1}>{0}</td></tr>", entity.title, styleTd);
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat(" <td rowspan=\"1\" style='border:1 solid;background-color:#94E61A;'>预期（Minutes）</td> <td {1}>{0}</td></tr>", entity.yqsj, styleTd);
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat("<td rowspan=\"1\" style='border:1 solid;background-color:#94E61A;'>交期</td> <td {1}>{0}</td></tr>", entity.jssj, styleTd);
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat("<td rowspan=\"1\" style='border:1 solid;background-color:#94E61A;'>任务状态</td> <td {1}>{0}</td></tr>", entity.state, styleTd);
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat("<td rowspan=\"1\" style='border:1 solid;background-color:#94E61A;'>交办内容</td> <td {1}>{0}</td></tr>", entity.jbnr, styleTd);
                        sBuilder.Append("<tr>");
                        sBuilder.AppendFormat("<td rowspan=\"1\" style='border:1 solid;background-color:#94E61A;'>状态</td> <td {1}><a href='http://localhost/OA/OA_SWJB/CLUpdate?KeyValue=" + OAs.id + "'>已收到</a></td>", entity.jbnr, styleTd);
                        sBuilder.Append("</tr></table>");
                        Base_User userst = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + entity.username.TrimEnd(',') + "'");
                        WeiXinHelper.SendEmailQW(new List<string>() { userst.Code }, null, null, null, "【任务交办】" + ManageProvider.Provider.Current().UserName + "派给您一个任务内容，请注意查收！", sBuilder.ToString());
                        //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { userst.Email }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "【任务交办】" + ManageProvider.Provider.Current().UserName + "派给您一个任务内容，请注意查收！",sBuilder.ToString());
                    }
                   
                    if (IsOk == 1)
                    {
                        string[] strReciveUser = entity.userid.Split(',');
                        for (int i = 0; i < strReciveUser.Length - 1; i++)
                        {
                            if (strReciveUser[i] != "")
                            {
                                //插入右下角消息提醒
                                Base_User userentity = base_userbll.Repository().FindEntity(strReciveUser[i]);
                                Base_Department department = base_departmentbll.Repository().FindEntity(userentity.DepartmentId);
                                int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "任务交办", "【任务交办】" + ManageProvider.Provider.Current().UserName + "给您发了一个任务，请注意查收！", "Self");
                                //修改个人日程安排
                                //oa_ScheduleBll.UpdateSchedule(entity.jbsj.ToString(), entity.jssj.ToString(), userentity.RealName + "给您安排了一个工作任务：" + entity.jbnr, entity.title);
                                StringBuilder sBuilder = new StringBuilder();
                                sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                                sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"5\"{0}><b>Hi Team,当你（妳）看到以下数据时，请认真对待！</b></td></tr>", " style='border:1 solid;color:red'");
                                sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>预期（Minutes）</td><td rowspan=\"1\"{0}>交期</td><td rowspan=\"1\"{0}>任务状态</td><td rowspan=\"1\"{0}>交办内容</td></tr>", " style='border:1 solid;'");
                                string styleTd = " style='border:1px dashed green;'";
                                sBuilder.Append("<tr>");
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.title, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.yqsj, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.jssj, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.state, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.jbnr, styleTd);
                                sBuilder.Append("</tr>");
                                if (isemails == "1")
                                {
                                    WeiXinHelper.SendEmailQW(new List<string>() { userentity.Code }, null, null, null, "【任务修改】" + ManageProvider.Provider.Current().UserName + "修改了一个任务内容，请注意查收！",
                                                              sBuilder.ToString());
                                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { userentity.Email }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "【任务修改】" + ManageProvider.Provider.Current().UserName + "修改了一个任务内容，请注意查收！",
                                    //                          sBuilder.ToString());
                                }
                            }
                        }
                    }
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.isemail = 0;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    if (IsOk == 1)
                    {
                        string[] strReciveUser = entity.userid.Split(',');
                        string[] strRecivexqr = entity.xqruserid.Split(',');
                        for (int i = 0; i < strReciveUser.Length - 1; i++)
                        {
                            if (strReciveUser[i] != "")
                            {
                                //插入右下角消息提醒
                                Base_User userentity = base_userbll.Repository().FindEntity(strReciveUser[i]);
                                Base_User xqrrentity = base_userbll.Repository().FindEntity(strRecivexqr[i]);
                                Base_Department department = base_departmentbll.Repository().FindEntity(userentity.DepartmentId);
                                int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "任务交办", "【任务交办】" + ManageProvider.Provider.Current().UserName + "给您发了一个任务，请注意查收！", "Self");
                                //插入个人日程安排
                                //OA_Schedule oa_Schedule = new OA_Schedule();
                                //oa_Schedule.Repeatedweeks = 0;
                                //oa_Schedule.Title = entity.title;
                                //oa_Schedule.IsDepart = "0";

                                //oa_Schedule.Evtstart = entity.jbsj;
                                //oa_Schedule.Evtend = entity.jssj;
                                //oa_Schedule.Description = userentity.RealName + "给您安排了一个工作任务：" + entity.jbnr;
                                //oa_Schedule.CreateUserId = strReciveUser[i];
                                //oa_Schedule.CreateDate = entity.jbsj;
                                //oa_Schedule.DepartmentId = userentity.DepartmentId;
                                //oa_Schedule.DepartmentName = department.FullName;
                                //oa_Schedule.Create();

                                //Repository.RepositoryFactory<OA_Schedule> oa = new Repository.RepositoryFactory<OA_Schedule>();
                                //oa.Repository().Insert(oa_Schedule);
                                StringBuilder sBuilder = new StringBuilder();
                                sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                                sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"5\"{0}><b>Hi Team,当你（妳）看到以下数据时，请认真对待！</b></td></tr>", " style='border:1 solid;color:red'");
                                sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>预期（Minutes）</td><td rowspan=\"1\"{0}>交期</td><td rowspan=\"1\"{0}>任务状态</td><td rowspan=\"1\"{0}>交办内容</td></tr>", " style='border:1 solid;'");
                                string styleTd = " style='border:1px dashed green;'";
                                sBuilder.Append("<tr>");
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.title, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.yqsj, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.jssj, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.state, styleTd);
                                sBuilder.AppendFormat("<td {1}>{0}</td>", entity.jbnr, styleTd);
                                sBuilder.Append("</tr>");
                                WeiXinHelper.SendEmailQW(new List<string>() { userentity.Code }, null, null, null, "【任务交办】" + ManageProvider.Provider.Current().UserName + "给您发了一个任务交办工作，请注意查收！", sBuilder.ToString());
                                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { userentity.Email }, null, null, null, "【任务交办】" + ManageProvider.Provider.Current().UserName + "给您发了一个任务交办工作，请注意查收！", sBuilder.ToString());
                            }
                        }
                    }
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitxmslForm(List<OA_SWFK> sub, string KeyValue, string RWJD, string RWJDX)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                string Message = KeyValue == "" ? "反馈成功。" : "反馈成功。";

                if (sub != null)
                {
                    database.Delete("OA_SWFK", "swid", KeyValue, isOpenTrans);
                    StringBuilder sBuilder = new StringBuilder();
                    sBuilder.Append("<table style=\"border:purple 4;border-style:dashed double;\">");
                    sBuilder.AppendFormat("<tr style='background-color:Yellow;'><td colspan=\"4\"{0}><b>Hi Team,当你（妳）看到以下数据时，交办任务已完成请核实！</b></td></tr>", " style='border:1 solid;color:red'");
                    sBuilder.AppendFormat("<tr style='background-color:#94E61A'><td rowspan=\"1\"{0}>任务标题</td><td rowspan=\"1\"{0}>反馈人</td><td rowspan=\"1\"{0}>反馈时间</td><td rowspan=\"1\"{0}>反馈内容</td></tr>", " style='border:1 solid;'");
                    string styleTd = " style='border:1px dashed green;'";
                    OA_SWJB oa_swjb = DataFactory.Database().FindEntity<OA_SWJB>(KeyValue);
                    oa_swjb.RWJD = RWJD;
                    oa_swjb.RWJDX = RWJDX;
                   
                    sBuilder.Append("<tr>");
                    bool ft = true;
                    foreach (OA_SWFK sg in sub)
                    {
                        if (ft == true)
                        {
                            sBuilder.AppendFormat("<td {1}>{0}</td>", oa_swjb.title, styleTd);
                        }
                        else
                        {
                            sBuilder.AppendFormat("<td {1}>{0}</td>", " ", styleTd);
                        }
                        sBuilder.AppendFormat("<td {1}>{0}</td>", sg.fkusername, styleTd);
                        sBuilder.AppendFormat("<td {1}>{0}</td>", sg.swfksj, styleTd);
                        sBuilder.AppendFormat("<td {1}>{0}</td>", sg.swfknr, styleTd);
                        sBuilder.Append("</tr>");
                        sg.Create();
                        sg.swid = KeyValue;
                        ft = false;
                    }
                    repositoryfactory.Repository().Update(oa_swjb);
                    Base_User base_user = DataFactory.Database().FindEntity<Base_User>(oa_swjb.CreateUserId);
                    WeiXinHelper.SendEmailQW(new List<string>() { base_user.Code }, null, null, null, "【任务反馈】" + ManageProvider.Provider.Current().UserName + "给您发了一个任务反馈，请注意查收！", sBuilder.ToString());
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { base_user.Email }, null, null, null, "【任务反馈】" + ManageProvider.Provider.Current().UserName + "给您发了一个任务反馈，请注意查收！", sBuilder.ToString());
                    database.Insert<OA_SWFK>(sub, isOpenTrans);
                }
                database.Commit();

                return Content(new JsonMessage { Success = true, Code = KeyValue, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();

                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult GetEChartData(string personId, string Code, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_swjbbll.GetPageListReport(personId, Code, ref jqgridparam);
                List<EChartModel> li = new List<EChartModel>();

                for (int i = 1; i < 13; i++)
                {
                    EChartModel ecm = new EChartModel();
                    string month = i.ToString();
                    if (i < 9)
                    {
                        month = "0" + i.ToString();
                    }
                    DateTime dt = Convert.ToDateTime(DateTime.Now.Year + "-" + month + "-01" + " 0:00:00");
                    DateTime startTime = DateTimeHelper.GetFirstDate(dt);
                    DateTime endTime = DateTimeHelper.GetLastDate(dt);
                    DataRow[] avgKPIDr = ListData.Select("jssj >= '" + startTime + "' and jssj<='" + endTime + "' and state='事务结束'");
                    decimal everyKpi = 0;
                    for (int k = 0; k < avgKPIDr.Length; k++)
                    {
                        everyKpi += Convert.ToDecimal(avgKPIDr[k]["dgrwxl"].ToString() == "" ? "0" : avgKPIDr[k]["dgrwxl"].ToString());
                    }

                    ecm.group = "月工作效率（%）";

                    markPoint mp = new markPoint();
                    List<data> lid = new List<data>();
                    data d1 = new data();
                    d1.type = "max";
                    d1.name = "最大值";
                    lid.Add(d1);
                    data d2 = new data();
                    d2.type = "min";
                    d2.name = "最小值";
                    lid.Add(d2);
                    mp.data = lid;
                    ecm.markPoint = mp;

                    markLine ml = new markLine();
                    List<data> lil = new List<data>();
                    data l1 = new data();
                    l1.type = "average";
                    l1.name = "平均值";
                    lil.Add(l1);
                    ml.data = lil;
                    ecm.markLine = ml;

                    ecm.type = "bar";
                    ecm.name = i.ToString() + "月";
                    ecm.value = avgKPIDr.Length == 0 ? 0 : Convert.ToDecimal((everyKpi / avgKPIDr.Length).ToString("0.00"));
                    li.Add(ecm);

                    EChartModel ecmJjx = new EChartModel();
                    ecmJjx.group = "警戒线（%）";
                    ecmJjx.type = "line";
                    ecmJjx.name = i.ToString() + "月";
                    ecmJjx.value = 95;
                    li.Add(ecmJjx);
                }

                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        /// <summary>
        /// 按时完成率统计
        /// </summary>
        /// <param name="personId"></param>
        /// <param name="Code"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GetEChartDataAs(string personId, string Code, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_swjbbll.GetPageListReport(personId, Code, ref jqgridparam);
                List<EChartModel> li = new List<EChartModel>();

                for (int i = 1; i < 13; i++)
                {
                    EChartModel ecm = new EChartModel();
                    string month = i.ToString();
                    if (i < 9)
                    {
                        month = "0" + i.ToString();
                    }
                    DateTime dt = Convert.ToDateTime(DateTime.Now.Year + "-" + month + "-01" + " 0:00:00");
                    DateTime startTime = DateTimeHelper.GetFirstDate(dt);
                    DateTime endTime = DateTimeHelper.GetLastDate(dt);
                    DataRow[] asData = ListData.Select("jssj >= '" + startTime + "' and jssj<='" + endTime + "' and state='事务结束' and isas='按时'");
                    DataRow[] allData = ListData.Select("jssj >= '" + startTime + "' and jssj<='" + endTime + "' and state='事务结束' ");


                    ecm.group = "月按时完成率（%）";

                    markPoint mp = new markPoint();
                    List<data> lid = new List<data>();
                    data d1 = new data();
                    d1.type = "max";
                    d1.name = "最大值";
                    lid.Add(d1);
                    data d2 = new data();
                    d2.type = "min";
                    d2.name = "最小值";
                    lid.Add(d2);
                    mp.data = lid;
                    ecm.markPoint = mp;

                    ecm.type = "bar";
                    ecm.name = i.ToString() + "月";
                    ecm.value = allData.Length == 0 ? 0 : Convert.ToDecimal((Convert.ToDecimal(asData.Length) / Convert.ToDecimal(allData.Length)).ToString("0.00")) * 100;
                    li.Add(ecm);

                    EChartModel ecmJjx = new EChartModel();
                    ecmJjx.group = "警戒线（%）";
                    ecmJjx.type = "line";
                    ecmJjx.name = i.ToString() + "月";
                    ecmJjx.value = 100;
                    li.Add(ecmJjx);
                }

                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        #region 选择用户
        /// <summary>
        /// 选择用户
        /// </summary>
        /// <returns></returns>
        public ActionResult OptionSqd()
        {
            return View();
        }
        /// <summary>
        ///用户列表JSON
        /// </summary>
        /// <param name="keyword">模糊查询</param>
        /// <returns></returns>
        public ActionResult OptionSqdJson(string keyword)
        {
            string sql = "select * from oa_sqdkf";
            if (!string.IsNullOrEmpty(keyword))
            {
                sql += " where apn like '%" + keyword + "%'";
            }
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            if (DataHelper.IsExistRows(ListData))
            {
                foreach (DataRow item in ListData.Rows)
                {
                    sb.Append("{");
                    sb.Append("\"id\":\"" + item["id"] + "\",");
                    sb.Append("\"text\":\"" + item["apn"] + "\",");
                    string Genderimg = "user_female.png";
                    sb.Append("\"img\":\"/Content/Images/Icon16/" + Genderimg + "\",");
                    sb.Append("\"isexpand\":true,");
                    sb.Append("\"hasChildren\":false");
                    sb.Append("},");

                }
                sb = sb.Remove(sb.Length - 1, 1);
            }
            sb.Append("]");
            return Content(sb.ToString());
        }
        #endregion

        #region  RedisTest
        public ActionResult GetCityDataByRedis()
        {
            //Dictionary<string, string> di = RedisCacheManage.GetInstance().GetValueByKey("年度");

            RedisString.Set("mykey1", "abcdef");
            RedisBase.Core.FlushAll();
            return Content("");
        }
        /// <summary>
        /// 根据指定的键获取对应的值。
        /// </summary>
        /// <param name="key">指定的键。</param>
        /// <returns>指定的键对应的值。</returns>
        public Dictionary<string, string> GetValueByKey(Dictionary<string, Dictionary<string, string>> dic, string parentKey)
        {
            if (dic.ContainsKey(parentKey))
            {
                return dic[parentKey];
            }
            else
            {
                return null;
            }
        }
        #endregion



        public ActionResult JDTSel()
        {

            string sql =@"select title,ACLR,AWtlx,isnull( RWJDX,2)/2 RWJDX,AJHKSJ,AJHJSS from OA_SWJB a
                         left join OA_SQDKF b on a.mainid = b.id  where b.state != '已完成'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["AJHKSJ"] = DateTimeHelper.GetTimeStamp(Convert.ToDateTime(dt.Rows[i]["AJHKSJ"].ToString()));
                    dt.Rows[i]["AJHJSS"] = DateTimeHelper.GetTimeStamp(Convert.ToDateTime(dt.Rows[i]["AJHJSS"].ToString()));
                }
            }
            return Content(dt.ToJson());
        }
    }
}