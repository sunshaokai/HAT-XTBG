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
    /// 合同信息表控制器
    /// </summary>
    public class PM_ContractInformationController : PublicController<PM_ContractInformation>
    {
        PM_ContractInformationBll pm_cibll = new PM_ContractInformationBll();
        string ModuleId = "9aa0a79b-62b2-43f6-9653-f1f2a83b8cc4";
        Base_CodeRuleBll base_coderulebll = new Base_CodeRuleBll();


        /// <summary>
        /// 合同查询列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public  ActionResult Index_query()
        {
            return View();
        }

        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, string ptid, string citype,string riqi1,string riqi2, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pm_cibll.GetPageList(keywords,  ptid, citype,riqi1,riqi2,ref jqgridparam);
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

        [LoginAuthorize]
        public ActionResult GridPageListJsonMine(string keywords, string ptid, string citype, string riqi1, string riqi2, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pm_cibll.GetMyPageList(keywords, ptid, citype, riqi1, riqi2, ref jqgridparam);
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
        /// <summary>
        /// 获取自动单据编码
        /// </summary>
        /// <returns></returns>
        private string PCode()
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            return base_coderulebll.GetBillCode(UserId, ModuleId);
        }
        /// <summary>
        /// 表单
        /// </summary>
        /// <returns></returns>
        public override ActionResult Form()
        {
            string KeyValue = Request["KeyValue"];
            if (string.IsNullOrEmpty(KeyValue))
            {
                ViewBag.pcode = this.PCode();
            }
            return View();
        }
        public virtual ActionResult SubmitContractForm(PM_ContractInformation entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                PM_ContractInformation Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.ciid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    strSql.Append(@"delete from PM_ContracItem where ciid='" + KeyValue + "'");
                    for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                    {
                        string piid = Request.Form["piid" + i + ""];
                        if (piid != "" && piid != null)
                        {
                            string piname = Request.Form["piname" + i + ""];
                            string pibudget = Request.Form["pibudget" + i + ""];
                            string actualamount = Request.Form["actualamount" + i + ""];
                            strSql.Append(@"insert into PM_ContracItem (cpid,ciid,piid,piname,pibudget,actualamount)values('" + CommonHelper.GetGuid + "','" + entity.ciid + "','" + piid + "','" + piname + "','" + pibudget + "','" + actualamount + "')");
                        }
                    }
                    
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.ciid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                    {
                        string piid = Request.Form["piid" + i + ""];
                        if (piid != "" && piid != null)
                        {
                            string piname = Request.Form["piname" + i + ""];
                            string pibudget = Request.Form["pibudget" + i + ""];
                            string actualamount = Request.Form["actualamount" + i + ""];
                            strSql.Append(@"insert into PM_ContracItem (cpid,ciid,piid,piname,pibudget,actualamount)values('" + CommonHelper.GetGuid + "','" + entity.ciid + "','" + piid + "','" + piname + "','" + pibudget + "','" + actualamount + "')");
                        }
                    }
                   
                }
                database.ExecuteBySql(strSql, isOpenTrans);
                base_coderulebll.OccupyBillCode(ManageProvider.Provider.Current().UserId, ModuleId, isOpenTrans);
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SetContractForm(string KeyValue)
        {
            PM_ContractInformation pm_ci = DataFactory.Database().FindEntity<PM_ContractInformation>(KeyValue);
            if (pm_ci == null)
            {
                return Content("");
            }
            string strJson = pm_ci.ToJson();
            PM_CustomerInfo base_company = DataFactory.Database().FindEntity<PM_CustomerInfo>(pm_ci.cjfid);
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_ci.operateid);
            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_ci.ptid);
            
            strJson = strJson.Insert(1, "\"cjfname\":\"" + base_company.cname + "\",");
            strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//用户RealName
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称
            Base_DataDictionaryDetail dd = DataFactory.Database().FindEntityByWhere<Base_DataDictionaryDetail>(" and DataDictionaryId = '58f1351f-f859-422a-97aa-f2683bd69fd5' and code='" + pm_ci.citype + "'");
            strJson = strJson.Insert(1, "\"citypename\":\"" + dd.FullName + "\",");//合同类型名称
            dd = DataFactory.Database().FindEntityByWhere<Base_DataDictionaryDetail>(" and DataDictionaryId = '39984152-8e74-4cba-a52c-f58f5ab8b33b' and code='" + pm_ci.jsfs + "'");
            strJson = strJson.Insert(1, "\"jsfsname\":\"" + dd.FullName + "\",");//结算方式
            dd = DataFactory.Database().FindEntityByWhere<Base_DataDictionaryDetail>(" and DataDictionaryId = '05eefc35-1e05-4687-a9a8-4f90ff55b50e' and code='" + pm_ci.zffs + "'");
            strJson = strJson.Insert(1, "\"zffsname\":\"" + dd.FullName + "\",");//支付方式
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_ci.ciid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            DataTable ListDataKm = pm_cibll.GetKmList(pm_ci.ciid);
            var JsonDataKm = new
            {
                rows = ListDataKm,
            };
            strJson = strJson.Insert(1, "\"km\": " + JsonDataKm.ToJson() + ",");//项目名称

            return Content(strJson);

        }

        public virtual ActionResult ConstractItemSelect()
        {
            return View();
        }

        //[ManagerPermission(PermissionMode.Ignore)]
        //public override ActionResult Detail()
        //{
        //    return View();
        //}
    }
}