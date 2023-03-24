using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 工程检查表控制器
    /// </summary>
    public class PM_gcjcController : PublicController<PM_gcjc>
    {
        PM_gcjcBll pgbll = new PM_gcjcBll();
        string ModuleId = "4732aea3-bdcc-4ed3-b250-5e5c8fe22305";
        Base_CodeRuleBll base_coderulebll = new Base_CodeRuleBll();
        Base_UserBll base_userbll = new Base_UserBll();
        /// <summary>
        /// 获取自动单据编码
        /// </summary>
        /// <returns></returns>
        private string PCode()
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            return base_coderulebll.GetBillCode(UserId, ModuleId);
        }
        public override ActionResult Form()
        {
            string KeyValue = Request["KeyValue"];
            if (string.IsNullOrEmpty(KeyValue))
            {

                ViewBag.pcode = this.PCode();
            }
            return View();
        }
        public virtual ActionResult SelectCustomer()
        {
            return View();
        }
        public virtual ActionResult UserSelect()
        {
            return View();
        }
        public virtual ActionResult ZgtzIndex()
        {
            return View();
        }
        public virtual ActionResult ZgtzForm()
        {
            string KeyValue = Request["KeyValue"];
            if (string.IsNullOrEmpty(KeyValue))
            {
                ViewBag.pcode = this.PCode();
            }
            return View();
        }
        public virtual ActionResult ZgtzDetail()
        {
            return View();
        }
        public virtual ActionResult ChecklistSelect()
        {
            return View();
        }
        public virtual ActionResult ZghzIndex()
        {
            return View();
        }
        public virtual ActionResult ZghzForm()
        {
            string KeyValue = Request["KeyValue"];
            if (string.IsNullOrEmpty(KeyValue))
            {

                ViewBag.pcode = this.PCode();
            }
            return View();
        }
        public virtual ActionResult ZghzDetail()
        {
            return View();
        }
        public virtual ActionResult ZglistSelect()
        {
            return View();
        }
        public virtual ActionResult ZgfcIndex()
        {
            return View();
        }
        public virtual ActionResult ZgfcForm()
        {
            string KeyValue = Request["KeyValue"];
            if (string.IsNullOrEmpty(KeyValue))
            {

                ViewBag.pcode = this.PCode();
            }
            return View();
        }
        public virtual ActionResult ZgfcDetail()
        {
            return View();
        }
        public virtual ActionResult ZgfclistSelect()
        {
            return View();
        }
        public virtual ActionResult FcrSelect()
        {
            return View();
        }
        public ActionResult GridPageListJson(string keywords, string zgtz, string ptid, string pctype, string result, string riqi1, string riqi2, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pgbll.GetPageList(keywords, zgtz, ptid, pctype, result, riqi1, riqi2, ref jqgridparam);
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

        //public ActionResult ProjectListJson()
        //{
        //    DataTable ListData = pgbll.GetProjectList();
        //    return Content(ListData.ToJson());
        //}

        public ActionResult SetgcjcForm(string KeyValue, string mark, string type)
        {
            //获得详细信息
            PM_gcjc pm_gcjc = DataFactory.Database().FindEntity<PM_gcjc>(KeyValue);
            if (pm_gcjc == null)
            {
                return Content("");
            }
            string strJson = pm_gcjc.ToJson();
            PM_CustomerInfo base_company = DataFactory.Database().FindEntity<PM_CustomerInfo>(pm_gcjc.cjfid);
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_gcjc.operateid);
            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_gcjc.ptid);
            //获得参建方信息
            if (!string.IsNullOrEmpty(mark))
            {
                Base_User base_user1 = DataFactory.Database().FindEntity<Base_User>(pm_gcjc.fcrid);
                strJson = strJson.Insert(1, "\"fcrname\":\"" + base_user1.RealName + "\",");//项目名称
            }
            strJson = strJson.Insert(1, "\"cjfname\":\"" + base_company.cname + "\",");//参建方名称
            strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//用户RealName
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称
            /*
            //获取 附件信息
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = new DataTable();
            if (type == "1")
            {
                ListData = base_networkfilebll.GetNetworkFileList(pm_gcjc.pcid);
            }
            else if (type == "2")
            {
                ListData = base_networkfilebll.GetNetworkFileList(pm_gcjc.zgguid);
            }
            else if (type == "3")
            {
                ListData = base_networkfilebll.GetNetworkFileList(pm_gcjc.hzguid);
            }
            else if (type == "4")
            {
                ListData = base_networkfilebll.GetNetworkFileList(pm_gcjc.fcguid);
            }
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");//项目名称
            */
            //整改接受人
            string tzjcrName = "";
            if (!string.IsNullOrEmpty(pm_gcjc.zgjsrid))
            {
                foreach (string varid in pm_gcjc.zgjsrid.Split(','))
                {
                    if (!string.IsNullOrEmpty(varid))
                    {
                        Base_User  Nameuser = DataFactory.Database().FindEntity<Base_User>(varid);
                        tzjcrName += Nameuser.RealName + ",";
                    }

                }
                if (!string.IsNullOrEmpty(tzjcrName))
                {
                    tzjcrName = tzjcrName.Substring(0, tzjcrName.Length - 1);
                }
            }
            strJson = strJson.Insert(1, "\"zgjsrName\":\"" + tzjcrName + "\",");

            // 回执接受人
            string hzjsrName = "";
            if (!string.IsNullOrEmpty(pm_gcjc.hzjsrid))
            {
                foreach (string varid in pm_gcjc.hzjsrid.Split(','))
                {
                    if (!string.IsNullOrEmpty(varid))
                    {
                        Base_User Nameuser = DataFactory.Database().FindEntity<Base_User>(varid);
                        hzjsrName += Nameuser.RealName + ",";
                    }

                }
                if (!string.IsNullOrEmpty(hzjsrName))
                {
                    hzjsrName = hzjsrName.Substring(0, hzjsrName.Length - 1);
                }
            }
            strJson = strJson.Insert(1, "\"hzjsrName\":\"" + hzjsrName + "\",");

            //获取 附件信息
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_gcjc.pcid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            return Content(strJson);
        }

        public virtual ActionResult DeleteForm(PM_gcjc entity, string KeyValue, string zgguid, string hzguid, string fcguid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            PM_Plan pp = new PM_Plan();
            try
            {
                int IsOk = 0;
                string Message = "删除成功";
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"delete from PM_gcjc where pcid='" + KeyValue + "';");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + KeyValue + "';");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + zgguid + "'");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + hzguid + "'");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + fcguid + "'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, entity, null, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult DeleteZgtz(PM_gcjc entity, string KeyValue, string zgguid, string hzguid, string fcguid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            PM_Plan pp = new PM_Plan();
            try
            {
                int IsOk = 0;
                string Message = "删除成功";
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"update PM_gcjc set zglistid=null,zgjsrid=null,zgdate=null,xzgwt=null,hzlistid=null,hzjsrid=null,hzdate=null,zgqk=null,fclistid=null,fcrid=null,fcdate=null,fcqk=null where pcid='" + KeyValue + "';");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + zgguid + "'");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + hzguid + "'");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + fcguid + "'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, entity, null, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult DeleteZghz(PM_gcjc entity, string KeyValue, string hzguid, string fcguid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            PM_Plan pp = new PM_Plan();
            try
            {
                int IsOk = 0;
                string Message = "删除成功";
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"update PM_gcjc set hzlistid=null,hzjsrid=null,hzdate=null,zgqk=null,fclistid=null,fcrid=null,fcdate=null,fcqk=null where pcid='" + KeyValue + "';");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + hzguid + "'");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + fcguid + "'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, entity, null, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult DeleteZgfc(PM_gcjc entity, string KeyValue, string fcguid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            PM_Plan pp = new PM_Plan();
            try
            {
                int IsOk = 0;
                string Message = "删除成功";
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"update PM_gcjc set fclistid=null,fcrid=null,fcdate=null,fcqk=null where pcid='" + KeyValue + "';");
                strSql.Append(@"delete from Base_NetworkFile where TargetId='" + fcguid + "'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, entity, null, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult SubmitReportForm(PM_gcjc entity, string KeyValue, string type)
        {   
            IDatabase database = DataFactory.Database();
            Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            string[] _fujianId = Request.Form["_fujianid"].Substring(0).Split('*');
            string[] fujianDetail = Request.Form["fujianDetail"].Substring(0).Split('*');
            StringBuilder strSql = new StringBuilder();
            try
            {
                RepositoryFactory<PM_gcjc> repositoryfactory = new RepositoryFactory<PM_gcjc>();
                PM_gcjc Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))//判断是新增？编辑？
                {
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity, isOpenTrans);
                    /*
                    if (fujianId != "")
                    {
                        if (type == "2")
                        {
                            strSql.Append(@"update Base_NetworkFile set TargetId='" + Oldentity.zgguid + "' where NetworkFileId in (" + fujianId + ")");
                        }
                        else if (type == "3")
                        {
                            strSql.Append(@"update Base_NetworkFile set TargetId='" + Oldentity.hzguid + "' where NetworkFileId in (" + fujianId + ")");
                        }
                        else if (type == "4")
                        {
                            strSql.Append(@"update Base_NetworkFile set TargetId='" + Oldentity.fcguid + "' where NetworkFileId in (" + fujianId + ")");
                        }
                        else
                        {
                            strSql.Append(@"update Base_NetworkFile set TargetId='" + Oldentity.pcid + "' where NetworkFileId in (" + fujianId + ")");
                        }
                        database.ExecuteBySql(strSql, isOpenTrans);
                    }
                    */
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.pcid + "' where NetworkFileId in (" + fujianId + ")");
                        for (int i = 0; i < _fujianId.Length; i++)
                        {
                            strSql.Append(@"update Base_NetworkFile set FileDetail='" + fujianDetail[i] + "' where NetworkFileId='" + _fujianId[i] + "'");
                        }
                    }
                }
                else
                {
                    entity.Create();
                    entity.zgguid = CommonHelper.GetGuid;
                    entity.hzguid = CommonHelper.GetGuid;
                    entity.fcguid = CommonHelper.GetGuid;
                    IsOk = database.Insert(entity, isOpenTrans);
                    /*
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.pcid + "' where NetworkFileId in (" + fujianId + ")");
                        database.ExecuteBySql(strSql, isOpenTrans);
                    }
                    */
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.pcid + "' where NetworkFileId in (" + fujianId + ")");
                        for (int i = 0; i < _fujianId.Length; i++)
                        {
                            strSql.Append(@"update Base_NetworkFile set FileDetail='" + fujianDetail[i] + "' where NetworkFileId='" + _fujianId[i] + "'");
                        }
                    }
                }
                base_coderulebll.OccupyBillCode(ManageProvider.Provider.Current().UserId, ModuleId, isOpenTrans);
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                database.Commit();
                IsOk = 1;
                //this.WriteLog(IsOk, entity, null, , Message);

                //保存成功后，首页消息中心，对应的消息接收人能收到相应信息
                if (type == "2")//整改通知
                {
                    string[] zgjsrArray = Request.Form["zgjsrid"].Substring(0, Request.Form["zgjsrid"].Length - 1).Split(',');
                    for (int j = 0; j < zgjsrArray.Length; j++)
                    {
                        string zgjsrid = zgjsrArray[j];
                        Base_User userentity = base_userbll.Repository().FindEntity(zgjsrid);
                        int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookZgtz('http://" + Request.UrlReferrer.Authority + "/PM/PM_gcjc/ZgtzDetail?KeyValue=" + Request.Form["pcid"].ToString() + "&zgjsrid=" + zgjsrid + "');\" >【整改通知： " + Request.Form["projectname"].ToString() + " 】【整改单号： " + Request.Form["zglistid"] + " 】</a>", "Self");//加上zgjsrid区分不同的消息接收人收到的emailDoc,防止出现一个已读其他都设置为已读
                    }
                }
                else if (type == "3")//整改回执
                {
                    string[] hzjsrArray = Request.Form["hzjsrid"].Substring(0, Request.Form["hzjsrid"].Length - 1).Split(',');
                    for (int j = 0; j < hzjsrArray.Length; j++)
                    {
                        string hzjsrid = hzjsrArray[j];
                        Base_User userentity = base_userbll.Repository().FindEntity(hzjsrid);
                        int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookZghz('http://" + Request.UrlReferrer.Authority + "/PM/PM_gcjc/ZghzDetail?KeyValue=" + Request.Form["pcid"].ToString() + "&hzjsrid=" + hzjsrid + "');\" >【整改回执： " + Request.Form["projectname"].ToString() + " 】【回执单号： " + Request.Form["hzlistid"] + " 】</a>", "Self");//加上hzjsrid区分不同的消息接收人收到的emailDoc,防止出现一个已读其他都设置为已读
                    }
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                //this.WriteLog(-1, entity, null, ppid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}