using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Data;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;


namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// PM_htzfsq控制器
    /// </summary>
    public class PM_htzfsqController : PublicController<PM_htzfsq>
    {
        PM_htzfsqBll pm_htzfsqbll = new PM_htzfsqBll();
        public virtual ActionResult SelectContract()
        {
            return View();
        }

        public ActionResult GridPageListJson(string keywords, string ptid, string riqi1, string riqi2, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pm_htzfsqbll.GetPageList(keywords, ptid, riqi1, riqi2, ref jqgridparam);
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
        /// 保存表单
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public virtual ActionResult SubmitContractForm(PM_htzfsq entity, string KeyValue)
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
                    PM_htzfsq Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.autoid + "' where NetworkFileId in (" + fujianId + ")");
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
                            strSql.Append(@"insert into PM_ContracItem (cpid,ciid,piid,piname,pibudget,actualamount)values('" + CommonHelper.GetGuid + "','" + entity.autoid + "','" + piid + "','" + piname + "','" + pibudget + "','" + actualamount + "')");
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
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.autoid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    for (int i = 1; i < Convert.ToInt32(Request.Form["num"]) + 1; i++)
                    {
                        string piid = Request.Form["piid" + i + ""];
                        if (piid != "" && piid != null)
                        {
                            string piname = Request.Form["piname" + i + ""];
                            string pibudget = Request.Form["pibudget" + i + ""];
                            string actualamount = Request.Form["actualamount" + i + ""];
                            strSql.Append(@"insert into PM_ContracItem (cpid,ciid,piid,piname,pibudget,actualamount)values('" + CommonHelper.GetGuid + "','" + entity.autoid + "','" + piid + "','" + piname + "','" + pibudget + "','" + actualamount + "')");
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
            PM_htzfsq pm_htzfsq = DataFactory.Database().FindEntity<PM_htzfsq>(KeyValue);
            string strJson = pm_htzfsq.ToJson();
            PM_ContractInformation pm_ci = DataFactory.Database().FindEntity<PM_ContractInformation>(pm_htzfsq.ciid);
            strJson = strJson.Insert(1, "\"ciname\":\"" + pm_ci.ciname + "\",");//合同名称
            strJson = strJson.Insert(1, "\"cicode\":\"" + pm_ci.cicode + "\",");//合同编码
            strJson = strJson.Insert(1, "\"amount\":\"" + pm_ci.amount + "\",");//合同金额
            strJson = strJson.Insert(1, "\"ptid\":\"" + pm_ci.ptid + "\",");//项目名称

            PM_CustomerInfo base_company = DataFactory.Database().FindEntity<PM_CustomerInfo>(pm_ci.cjfid);
            strJson = strJson.Insert(1, "\"cjfname\":\"" + base_company.cname + "\",");//乙方

            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_htzfsq.operateid);
            strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//经办人用户RealName

            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_ci.ptid);
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称
            strJson = strJson.Insert(1, "\"pcode\":\"" + pm_proinfo.pcode + "\",");//项目名称
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_htzfsq.autoid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");//附件
            PM_ContractInformationBll pm_cibll = new PM_ContractInformationBll();
            DataTable ListDataKm = pm_cibll.GetKmList(pm_htzfsq.autoid);
            var JsonDataKm = new
            {
                rows = ListDataKm,
            };
            strJson = strJson.Insert(1, "\"km\": " + JsonDataKm.ToJson() + ",");//对应科目

            string ljsqzfje;
            object aa = DbHelper.ExecuteScalar(CommandType.Text, "SELECT sum(zfje) as ljsqzfje FROM PM_htzfsq WHERE ciid = '" + pm_htzfsq.ciid + "' group by ciid");
            if (Convert.ToString(aa) == "")
            {
                ljsqzfje = "0";
            }
            else
            {
                ljsqzfje = aa.ToJson();
            }
            strJson = strJson.Insert(1, "\"ljsqzfje\":\"" + ljsqzfje + "\",");//累计申请金额

            string ljzfje;
            object bb = DbHelper.ExecuteScalar(CommandType.Text, "SELECT sum(zfje) as ljzfje FROM PM_htzf WHERE ciid = '" + pm_htzfsq.ciid + "' group by ciid");
            if (Convert.ToString(bb) == "")
            {
                ljzfje = "0";
            }
            else
            {
                ljzfje = bb.ToJson();
            }
            strJson = strJson.Insert(1, "\"ljzfje\":\"" + ljzfje + "\",");//累计支付金额
            strJson = strJson.Insert(1, "\"wqje\":\"" + (pm_ci.amount - decimal.Parse(ljzfje)) + "\",");//尾欠金额
            return Content(strJson); 

        }
        public ActionResult leaddata(string KeyValue)
        {

            DataTable ListData = new DataTable();
            var JsonData = new
            {
                rows = ListData,
            };
            string strjson = JsonData.ToJson();

            string ljsqzfje;
            object aa = DbHelper.ExecuteScalar(CommandType.Text, "SELECT sum(zfje) as ljsqzfje FROM PM_htzfsq WHERE ciid = '" + KeyValue + "' group by ciid");
            if (Convert.ToString(aa) == "")
            {
                ljsqzfje = "0";
            }
            else
            {
                ljsqzfje = aa.ToJson();
            }
            strjson = strjson.Insert(1, "\"ljsqzfje\":\"" + ljsqzfje + "\",");//累计申请金额

            string ljzfje;
            object bb = DbHelper.ExecuteScalar(CommandType.Text, "SELECT sum(zfje) as ljzfje FROM PM_htzf WHERE ciid = '" + KeyValue + "' group by ciid");
            if (Convert.ToString(bb) == "")
            {
                ljzfje = "0";
            }
            else
            {
                ljzfje = bb.ToJson();
            }
            strjson = strjson.Insert(1, "\"ljzfje\":\"" + ljzfje + "\",");//累计支付金额

            PM_ContractInformation pm_ci = DataFactory.Database().FindEntity<PM_ContractInformation>(KeyValue);

            strjson = strjson.Insert(1, "\"wqje\":\"" + (pm_ci.amount - decimal.Parse(ljzfje)) + "\",");//尾欠金额
            


            return Content(strjson);
        }
    }
}