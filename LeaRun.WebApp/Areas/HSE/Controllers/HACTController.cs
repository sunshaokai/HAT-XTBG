
using LeaRun.Business;
using LeaRun.Business.HSE;
using LeaRun.DataAccess;
using LeaRun.Entity.HSE;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HSE.Controllers
{
    public class HACTController : PublicController<RiskAssessment>
    {
        //
        // GET: /HSE/HACT/
        RiskAssessmentBll offbll = new RiskAssessmentBll();
        public ActionResult T_Index()
        {
            return View();
        }

        public ActionResult GridPageJsonNew(string keywords,string Year,string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = offbll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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

        public ActionResult STGridPageJsonNew(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = offbll.OfficeOrdDataS(keywords, ref jqgridparam);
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
        public ActionResult SetFormTo(string KeyValue)
        {

            HES_安全应急点检记录 entity = DataFactory.Database().FindEntity<HES_安全应急点检记录>(KeyValue);
            return Content(entity.ToJson());
        }

        public ActionResult SubmitFormTo(HES_安全应急点检记录 entity, string KeyValue)
        {
            try
            {
                int IsOk = 1;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
              
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HES_安全应急点检记录 Oldentity = DataFactory.Database().FindEntity<HES_安全应急点检记录>(KeyValue);//获取没更新之前实体对象
                    
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.Id = Guid.NewGuid().ToString();
                    entity.时间 = DateTime.Now.ToString("yyyy-MM-dd");
                    DataFactory.Database().Insert(entity);

                 
                }


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult DSDelete(string KeyValue)
        {
            string sql = string.Format(@"delete from HES_安全应急点检记录 where id='{0}'",KeyValue);
            DataFactory.Database().FindDataSetBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult HS_From()
        {
            return View();
        }

        public ActionResult HS_XQYM()
        {
            return View();
        }
        public ActionResult T_From()
        {
            return View();
        }
        public ActionResult T_Deist()
        {
            return View();
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            List<RiskAssessment_to> lsg = DataFactory.Database().FindList<RiskAssessment_to>(" and manid='" + KeyValue + "'");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitFormNew(RiskAssessment entity, List<RiskAssessment_to> sub, string KeyValue)
        {

            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                RiskAssessment Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    entity.Id = KeyValue;
                    IsOk = database.Update(entity);
                    database.Delete("RiskAssessment_to", "manid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Id = Guid.NewGuid().ToString();
                    IsOk = database.Insert(entity);
                }
                if (sub != null)
                {
                    foreach (RiskAssessment_to sg in sub)
                    {
                        sg.Create();
                        sg.manid = entity.Id;
                        sg.Id = Guid.NewGuid().ToString();
                    }
                    database.Insert<RiskAssessment_to>(sub, isOpenTrans);
                }

                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult OffDelete(string KeyValue)
        {
            string Message = "删除失败!";
            try
            {
                string Codenum = "0";
                StringBuilder sb = new StringBuilder();
                StringBuilder ssb = new StringBuilder();
                sb.AppendFormat(@"delete from RiskAssessment where id = '{0}'", KeyValue);
                ssb.AppendFormat(@"delete from RiskAssessment_to where id = '{0}'", KeyValue);
                int succesdate = DataFactory.Database().ExecuteBySql(sb);
                DataFactory.Database().ExecuteBySql(ssb);
                if (succesdate > 0)
                {
                    Codenum = "1";
                    Message = "删除成功!";
                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult BMQM(string KeyValue)
        {
            string Message = "操作失败！";
            string name = ManageProvider.Provider.Current().UserName;
            StringBuilder ssb = new StringBuilder();
            ssb.AppendFormat(@"Update RiskAssessment set T_PZR='{1}' where id = '{0}'", KeyValue, name);
            int succesdate = DataFactory.Database().ExecuteBySql(ssb);
            if (succesdate>0)
            {
                Message = "操作成功！";
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
        }

        public ActionResult AQ_Index()
        {
            return View();
        }
    }
}
