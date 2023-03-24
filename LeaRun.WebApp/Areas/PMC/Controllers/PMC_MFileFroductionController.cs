using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.DataAccess;
using System.Collections;
using System.Collections.Generic;
using LeaRun.Entity.HSE;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.Mvc;
using LeaRun.Repository;
using System.Data.Common;

namespace LeaRun.WebApp.Areas.PMC.Controllers
{
    /// <summary>
    /// PMC_MFileFroduction[PMC_MFileFroduction]控制器
    /// </summary>
    public class PMC_MFileFroductionController : PublicController<PMC_MFileFroduction>
    {
        PMC_MFileFroductionBll PMC_MFileFroductionBll = new PMC_MFileFroductionBll();
        IDatabase database = DataFactory.Database();
        public ActionResult MIndex()
        {
            return View();
        }
        public ActionResult MForm()
        {
            return View();
        }
        public ActionResult MFormNew()
        {
            return View();
        }
        public ActionResult MDetail()
        {
            return View();
        }
        public ActionResult XIndex()
        {
            return View();
        }
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = PMC_MFileFroductionBll.OfficeOrdData(keywords, ref jqgridparam);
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
        
            public ActionResult GridPageJsonList(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                string sqls = "";
                if (keywords != "")
                    sqls = "and EnquiryList like '%" + keywords + "%' ";
                sb.AppendFormat(@"  
  select a.id as aid,a.mainid,a.Matter,a.Preposition,a.Contont,a.Responsibledepartment,a.ResponsiblePerson,a.ApprovalDepartment,a.ApprovalPerson,a.LampColor,a.Reason ,b.id as bid,b.EnquiryList,b.FileName,b.MFile,b.MFileName from PMC_MFileFroduction_To a
  left join PMC_MFileFroduction b on a.mainid=b.id  where 1=1 {0}
order by  cast(Matter as int) 
", sqls);
                StringBuilder sb1 = new StringBuilder();
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }
        }
        public ActionResult GridPageJsonMasterItem(string parentID)
        {
            string strJson = "";
            string sql = string.Format(@" select a.*,b.FileName,b.FilePath from PMC_MFileFroduction_To a
  left join Base_CommonAccessory b on a.id=b.CommonId where mainid='{0}' and 1=1  order by  cast(Matter as int)
 ", parentID);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@" 
select * from PMC_MFileFroduction_To where mainid='{0}'order by  cast(Matter as int) ", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public ActionResult SubmitFormNew(PMC_MFileFroduction entity, List<PMC_MFileFroduction_To> sub, string KeyValue)
        {
            DbTransaction isOpenTrans = database.BeginTrans();
            PMC_MFileFroduction entity1 = DataFactory.Database().FindEntityByWhere<PMC_MFileFroduction>(" and id='" + KeyValue + "'");
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                PMC_MFileFroduction Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    entity.id = KeyValue;
                    IsOk = database.Update(entity);
                    database.Delete("PMC_MFileFroduction_To", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity);
                }
                string subIdArray = "";
                if (sub != null)
                {
                    foreach (PMC_MFileFroduction_To sg in sub)
                    {
                        sg.Create();
                        sg.mainid = entity.id;
                        subIdArray += sg.id + ",";
                    }
                    database.Insert<PMC_MFileFroduction_To>(sub, isOpenTrans);
                }
                if (subIdArray != "")
                {
                    subIdArray = subIdArray.TrimEnd(',');
                }
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
               
                return Content(new JsonMessage { Success = true, Code = "1", Message = subIdArray }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        //文件下载
        public void Download(string KeyValue)
        {
            string filepath = "";
            string filename = "";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_CommonAccessory where CommonId = '{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                filepath = list.Rows[0]["filepath"].ToString();
                filename = list.Rows[0]["filename"].ToString();
            }

            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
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
                sb.AppendFormat(@"delete from PMC_MFileFroduction where id = '{0}'", KeyValue);
                ssb.AppendFormat(@"delete from PMC_MFileFroduction_to where mainid = '{0}'", KeyValue);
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
    }
}