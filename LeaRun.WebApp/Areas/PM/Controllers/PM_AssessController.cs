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
    /// PM_Assess控制器
    /// </summary>
    public class PM_AssessController : PublicController<PM_Assess>
    {
        PM_AssessBll pma = new PM_AssessBll();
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
        public virtual ActionResult SelectContract()
        {
            return View();
        }
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pma.GetPageList(keywords, ref jqgridparam);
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

        public ActionResult GetTemplateListJson()
        {
            DataTable ListData = pma.GetProjectList();
            return Content(ListData.ToJson());
        }

        public ActionResult LeadTemplate(string KeyValue)
        {
            PM_AssessBll pm_atd = new PM_AssessBll();
            DataTable ListDataTemplate = pm_atd.GetTemplateList(KeyValue);
            var JsonDataTemplate = new
            {
                rows = ListDataTemplate,
            };
            return Content(JsonDataTemplate.ToJson());

        }

        public virtual ActionResult SubmitAssessForm(PM_Assess entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_Assess Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.autoid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    strSql.Append(@"delete from PM_ContractAssess where aid='" + KeyValue + "'");
                    for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                    {
                        string atdid = Request.Form["id" + i + ""];
                        string tcnumber = Request.Form["tcnumber" + i + ""];
                        string tcitem = Request.Form["tcitem" + i + ""];
                        string tcscore = Request.Form["tcscore" + i + ""];
                        string realscore = Request.Form["realscore" + i + ""];
                        string tcinstruction = Request.Form["tcinstruction" + i + ""];
                        strSql.Append(@"insert into PM_ContractAssess (caid,aid,atdid,tcnumber,tcitem,tcscore,realscore,tcinstruction)values('" + CommonHelper.GetGuid + "','" + entity.autoid + "','" + atdid + "','" + tcnumber + "','" + tcitem + "','" + tcscore + "','" + realscore + "','" + tcinstruction + "')");
                    }
                    database.ExecuteBySql(strSql, isOpenTrans);
                    database.Commit();
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.autoid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                    {
                        string atdid = Request.Form["id" + i + ""];
                        string tcnumber = Request.Form["tcnumber" + i + ""];
                        string tcitem = Request.Form["tcitem" + i + ""];
                        string tcscore = Request.Form["tcscore" + i + ""];
                        string realscore = Request.Form["realscore" + i + ""];
                        string tcinstruction = Request.Form["tcinstruction" + i + ""];
                        strSql.Append(@"insert into PM_ContractAssess (caid,aid,atdid,tcnumber,tcitem,tcscore,realscore,tcinstruction)values('" + CommonHelper.GetGuid + "','" + entity.autoid + "','" + atdid + "','" + tcnumber + "','" + tcitem + "','" + tcscore + "','" + realscore + "','" + tcinstruction + "')");
                    }
                    database.ExecuteBySql(strSql, isOpenTrans);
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
        public ActionResult SetAssessForm(string KeyValue, string ciid)
        {
            PM_Assess pm_assess = DataFactory.Database().FindEntity<PM_Assess>(KeyValue);
            string strJson = pm_assess.ToJson();
            PM_ContractInformation pm_ci = DataFactory.Database().FindEntity<PM_ContractInformation>(ciid);
            strJson = strJson.Insert(1, "\"ciname\":\"" + pm_ci.ciname + "\",");//合同名称
            strJson = strJson.Insert(1, "\"amount\":\"" + pm_ci.amount + "\",");//合同金额
            strJson = strJson.Insert(1, "\"ptid\":\"" + pm_ci.ptid + "\",");//项目名称

            PM_CustomerInfo base_company = DataFactory.Database().FindEntity<PM_CustomerInfo>(pm_ci.cjfid);
            strJson = strJson.Insert(1, "\"cjfname\":\"" + base_company.cname + "\",");//乙方

            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_assess.operateid);
            strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//经办人用户RealName

            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_ci.ptid);
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称

            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_assess.autoid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");//附件

            PM_AssessBll pm_assessbll = new PM_AssessBll();
            DataTable ListDataKm = pm_assessbll.GetContractAssessList(pm_assess.autoid);
            var JsonDataKm = new
            {
                rows = ListDataKm,
            };
            strJson = strJson.Insert(1, "\"km\": " + JsonDataKm.ToJson() + ",");//对应科目

            return Content(strJson);

        }
    }
}