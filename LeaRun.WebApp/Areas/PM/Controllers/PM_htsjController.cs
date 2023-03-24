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
    /// 合同罚款表控制器
    /// </summary>
    public class PM_htsjController : PublicController<PM_htsj>
    {
        PM_htsjBll pm_htsjbll = new PM_htsjBll();

        public ActionResult GridPageListJson(string keywords, string ptid, string riqi1, string riqi2, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pm_htsjbll.GetPageList(keywords, ptid, riqi1, riqi2, ref jqgridparam);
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
        public virtual ActionResult SubmitContractForm(PM_htsj entity, string KeyValue)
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
                    PM_htsj Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.sjid + "' where NetworkFileId in (" + fujianId + ")");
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
                            strSql.Append(@"insert into PM_ContracItem (cpid,ciid,piid,piname,pibudget,actualamount)values('" + CommonHelper.GetGuid + "','" + entity.sjid + "','" + piid + "','" + piname + "','" + pibudget + "','" + actualamount + "')");
                        }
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
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.sjid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                    {
                        string piid = Request.Form["piid" + i + ""];
                        if (piid != "" && piid != null)
                        {
                            string piname = Request.Form["piname" + i + ""];
                            string pibudget = Request.Form["pibudget" + i + ""];
                            string actualamount = Request.Form["actualamount" + i + ""];
                            strSql.Append(@"insert into PM_ContracItem (cpid,ciid,piid,piname,pibudget,actualamount)values('" + CommonHelper.GetGuid + "','" + entity.sjid + "','" + piid + "','" + piname + "','" + pibudget + "','" + actualamount + "')");
                        }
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
        public ActionResult SetContractForm(string KeyValue)
        {
            PM_htsj pm_htsj = DataFactory.Database().FindEntity<PM_htsj>(KeyValue);
            string strJson = pm_htsj.ToJson();
            PM_ContractInformation pm_ci = DataFactory.Database().FindEntity<PM_ContractInformation>(pm_htsj.ciid);
            strJson = strJson.Insert(1, "\"ciname\":\"" + pm_ci.ciname + "\",");//合同名称
            strJson = strJson.Insert(1, "\"amount\":\"" + pm_ci.amount + "\",");//合同金额
            strJson = strJson.Insert(1, "\"ptid\":\"" + pm_ci.ptid + "\",");//项目名称

            PM_CustomerInfo base_company = DataFactory.Database().FindEntity<PM_CustomerInfo>(pm_ci.cjfid);
            strJson = strJson.Insert(1, "\"cjfname\":\"" + base_company.cname + "\",");//乙方

            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_htsj.operateid);
            strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//经办人用户RealName

            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_ci.ptid);
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称

            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_htsj.sjid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");//附件
            PM_ContractInformationBll pm_cibll = new PM_ContractInformationBll();
            DataTable ListDataKm = pm_cibll.GetKmList(pm_htsj.sjid);
            var JsonDataKm = new
            {
                rows = ListDataKm,
            };
            strJson = strJson.Insert(1, "\"km\": " + JsonDataKm.ToJson() + ",");//对应科目

            return Content(strJson);

        }
    }
}