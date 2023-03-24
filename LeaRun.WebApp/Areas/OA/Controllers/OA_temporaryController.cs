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
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_temporary[OA_temporary]控制器
    /// </summary>
    public class OA_temporaryController : PublicController<OA_temporary>
    {
        OA_temporaryBll OA_temporary = new OA_temporaryBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"select * from OA_temporary where 1=1 ");
                DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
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
        public ActionResult SubmitForm1(OA_temporary entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_temporary Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = DataFactory.Database().FindEntity<OA_temporary>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    entity.state = "0";
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }

        public ActionResult gh(OA_temporary entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            try
            {
                int IsOk = 0;
                string Message = "归还成功";
                OA_temporary Oldentity = null;
                Oldentity = DataFactory.Database().FindEntity<OA_temporary>(KeyValue);//获取没更新之前实体对象
                entity.Modify(KeyValue);
                entity.state = "1";
                entity.endtime = DateTime.Now;
                IsOk = database.Update(entity);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult Namemethod(string KeyValue)
        {
            Base_User entity = DataFactory.Database().FindEntityByWhere<Base_User>("and Code='" + KeyValue+"'");
            var Joserc = new
            {
                rows = entity.RealName
            };
            return Content(Joserc.ToJson());
        }
    }
}