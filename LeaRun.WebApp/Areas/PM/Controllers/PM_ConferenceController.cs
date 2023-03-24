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
    /// 会议纪要表控制器
    /// </summary>
    public class PM_ConferenceController : PublicController<PM_Conference>
    {

        PM_ConferenceBll pm_conbll = new PM_ConferenceBll();
        //public override ActionResult Form()
        //{
        //    string LoginProvider = ConfigHelper.AppSettings("LoginProvider");
        //    string CurrentUser;
        //    string CurrentDepartment;
        //    try
        //    {
        //        if (LoginProvider == "Cookie")
        //        {
        //            CurrentUser = CookieHelper.GetCookie("LoginUserKey");
        //            CurrentDepartment = CookieHelper.GetCookie("DepartmentSelectId");
        //        }
        //        else
        //        {
        //            CurrentUser = SessionHelper.Get("LoginUserKey").ToString();
        //            CurrentDepartment = CookieHelper.GetCookie("DepartmentSelectId");
        //        }
        //        if (CurrentUser == null)
        //        {
        //            throw new Exception("登录信息超时，请重新登录。");
        //        }
        //        ViewBag.formData = "formData: { LoginUserKey: \"" + CurrentUser + "\",DepartmentSelectId: \"" + CurrentDepartment + "\"},";
        //    }
        //    catch
        //    {
        //        throw new Exception("登录信息超时，请重新登录。");
        //    }
        //    return View();
        //}

        [ManagerPermission(PermissionMode.Ignore)]//Detail页面跳过权限验证
        public override ActionResult Detail()
        {
            return View();
        }
        public virtual ActionResult UserSelect()
        {
            return View();
        }
        public ActionResult GridPageListJson(string keywords, string ptid, string ctype, string riqi1, string riqi2, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pm_conbll.GetPageList(keywords, ptid, ctype, riqi1, riqi2, ref jqgridparam);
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
        public virtual ActionResult SubmitConferenceForm(PM_Conference entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            string adressuserid = Request.Form["adressuserid"];
            string[] adressuseridarray=null;
            if (!string.IsNullOrEmpty(adressuserid))
            {
                adressuserid = adressuserid.Substring(0, adressuserid.Length - 1);
                adressuseridarray = adressuserid.Split(',');
            }
            
            
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_Conference Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    if (!string.IsNullOrEmpty(fujianId))
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.cid + "' where NetworkFileId in (" + fujianId + ")");
                    
                        database.ExecuteBySql(strSql, isOpenTrans);
                    }
                    database.Commit();
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);
                    if (!string.IsNullOrEmpty(fujianId))
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.cid + "' where NetworkFileId in (" + fujianId + ");");
                    }
                    if (!string.IsNullOrEmpty(adressuserid))//发送邮件
                    {
                        string emailid = CommonHelper.GetGuid;
                        string emailcontent = "<p onclick=\"clk(''" + entity.cid + "'')\">点击查看</p>";
                        strSql.Append(@"insert into Base_Email (EmailId,Theme,ThemeColour,Content,Addresser,SendDate,State,CreateDate,CreateUserId,CreateUserName)values('" + emailid + "','会议纪要:" + entity.cname + "',' color: #000000','" + emailcontent + "','" + ManageProvider.Provider.Current().UserName + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','1','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "');");
                        for (int i = 0; i < adressuseridarray.Length; i++)
                        {
                            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(adressuseridarray[i]);
                            string AddresseeName = base_user.RealName + "(" + base_user.Account + ");";
                            strSql.Append(@"insert into Base_EmailAddressee (EmailAddresseeId,EmailId,AddresseeId,AddresseeName,AddresseeIdState,IsRead,CreateDate,DeleteMark)values('" + CommonHelper.GetGuid + "','" + emailid + "','" + adressuseridarray[i] + "','" + AddresseeName + "','0','0','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','0');");
                        }
                    }
                    if (strSql.Length>0)
                    {
                        database.ExecuteBySql(strSql, isOpenTrans);
                    }
                    
                    database.Commit();
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SetConferenceForm(string KeyValue, string ciid)
        {
            PM_Conference pm_con = DataFactory.Database().FindEntity<PM_Conference>(KeyValue);
            string strJson = pm_con.ToJson();
            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_con.ptid);
            strJson = strJson.Insert(1, "\"pjname\":\"" + pm_proinfo.pname + "\",");//项目名称
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_con.cid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");//附件

            return Content(strJson);

        }
    }
}