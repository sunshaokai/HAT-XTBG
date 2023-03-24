using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.Data.SqlClient;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// PM_xxjd控制器
    /// </summary>
    public class PM_xxjdController : PublicController<PM_xxjd>
    {
        PM_xxjdBll xxjdbll = new PM_xxjdBll();
        public ActionResult GridPageListJson(string keywords, string ptid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = xxjdbll.GetPageList(keywords,ptid,  ref jqgridparam);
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
        public virtual ActionResult SubmitxxjdForm(PM_xxjd reportentity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            //string[] _fujianId = Request.Form["_fujianid"].Substring(0, Request.Form["_fujianid"].Length - 1).Split(',');
            //string[] fujianDetail = Request.Form["fujianDetail"].Substring(0, Request.Form["fujianDetail"].Length - 1).Split(',');
            string[] _fujianId = Request.Form["_fujianid"].Substring(0).Split('*');
            string[] fujianDetail = Request.Form["fujianDetail"].Substring(0).Split('*');
            string id = CommonHelper.GetGuid;
            try
            {

                StringBuilder strSql = new StringBuilder();
                int IsOk = 0;
                //string Message = "汇报成功";
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (KeyValue == "")
                {
                    strSql.Append(@"insert into PM_xxjd (id,ptid,ptheme,pcontent,CreateDate,CreateUserId,CreateUserName)
                                 values('" + id + "','"
                                           + reportentity.ptid + "','" 
                                           + reportentity.ptheme + "','" 
                                           + reportentity.pcontent + "','" 
                                           + DateTime.Now.ToString() + "','" 
                                           + ManageProvider.Provider.Current().UserId + "','" 
                                           + ManageProvider.Provider.Current().UserName + "')");
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set FolderId='" + id + "' where NetworkFileId in (" + fujianId + ")");
                        for (int i = 0; i < _fujianId.Length; i++)
                        {
                            strSql.Append(@"update Base_NetworkFile set FileDetail='" + fujianDetail[i] + "' where NetworkFileId='" + _fujianId[i] + "'");
                        }
                    }
                }
                else
                {
                    strSql.Append(@"update PM_xxjd set ptheme='" + reportentity.ptheme + 
                                                      "',pcontent='" + reportentity.pcontent +
                                                      "',ptid='" + reportentity.ptid + 
                                 "' where id='" + KeyValue + "'");
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set FolderId='" + KeyValue + "' where NetworkFileId in (" + fujianId + ")");
                        for (int i = 0; i < _fujianId.Length; i++)
                        {
                            strSql.Append(@"update Base_NetworkFile set FileDetail='" + fujianDetail[i] + "' where NetworkFileId='" + _fujianId[i] + "'");
                        }
                    }
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                this.WriteLog(IsOk, reportentity, null, id, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, reportentity, null, id, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        [LoginAuthorize]
        public ActionResult SetxxjdForm(string KeyValue)
        {
            PM_xxjd pm_xxjd = repositoryfactory.Repository().FindEntity(KeyValue);
            string strJson = pm_xxjd.ToJson();
            
            //获取 附件信息
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileListByFolderId(pm_xxjd.id);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            return Content(strJson);
        }
        
    }
}