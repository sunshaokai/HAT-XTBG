using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

using LeaRun.WebApp.Areas.OA.Models;
using System.Web;
using LeaRun.Entity.EntityModel;
using Aspose.Pdf.Drawing;
using System.IO;
using LeaRun.Entity.OA;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_GYSCPXX[OA_GYSCPXX]控制器
    /// </summary>
    public class OA_GYSCPXXController : PublicController<OA_GYSCPXX>
    {
        OA_GYSCPXXBll OA_GYSCPXXBLL = new OA_GYSCPXXBll();
      
        public virtual ActionResult DetailNew(string KeyValue)
        {
            OA_GYSCPXX entity = repositoryfactory.Repository().FindEntity(KeyValue);
            CommonModelTemp cmt = new CommonModelTemp();
            cmt.classIfiation = entity.classification;
            return View("Detail",cmt);
        }
        public ActionResult ALForm()
        {
            return View();
        }
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_GYSCPXXBLL.GetGYSXXData(keywords, ref jqgridparam);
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
        public ActionResult SuForm(OA_GYSCPXX entity, string Salesid, string KeyValue)
        {
            try
            {
                string Codenum = "";
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                StringBuilder sbe = new StringBuilder();
                sbe.Append(string.Format(@"select * from OA_GYSCPXX where Coolingstyle='{0}'and Fuel='{1}'", Salesid, KeyValue));
                DataTable List = DataFactory.Database().FindTableBySql(sbe.ToString());
                if (DataHelper.IsExistRows(List))
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format(@"update OA_GYSCPXX set SupplierName='{0}',SupplierCode='{1}',ItemName='{2}', Suppliernumber='{3}', 
                                             TurboPart='{4}', TurboModel='{5}', Description ='{6}', MOQ='{7}', LeadTime='{8}', Parameters='{9}',
                                             CarModel='{10}', Meterial='{11}', ChraNo='{12}' where Coolingstyle='{13}'and Fuel='{14}'",
                                             entity.SupplierName,
                                             entity.SupplierCode,
                                             entity.ItemName,
                                             entity.Suppliernumber,
                                             entity.TurboPart,
                                             entity.TurboModel,
                                             entity.Description,
                                             entity.MOQ,
                                             entity.LeadTime,
                                             entity.Parameters,
                                             entity.CarModel,
                                             entity.Meterial,
                                             entity.ChraNo,
                                             Salesid,
                                             KeyValue));
                    int succesdate = DataFactory.Database().ExecuteBySql(sb);
                    if (succesdate > 0)
                    {
                        Codenum = "1";
                    }
                }
                else
                {
                    string treid = CommonHelper.GetGuid;
                    StringBuilder dater = new StringBuilder();
                    dater.Append(string.Format(@"INSERT INTO OA_GYSCPXX (id,SupplierName, SupplierCode, ItemName, Suppliernumber, TurboPart,TurboModel,
                                                 Description ,MOQ, LeadTime, Parameters,
                                                 CarModel,Meterial, ChraNo, Coolingstyle, Fuel) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',
                                                '{10}','{11}','{12}','{13}','{14}','{15}')",
                                             treid,
                                             entity.SupplierName,
                                             entity.SupplierCode,
                                             entity.ItemName,
                                             entity.Suppliernumber,
                                             entity.TurboPart,
                                             entity.TurboModel,
                                             entity.Description,
                                             entity.MOQ,
                                             entity.LeadTime,
                                             entity.Parameters,
                                             entity.CarModel,
                                             entity.Meterial,
                                             entity.ChraNo,
                                             Salesid,
                                             KeyValue));
                    int succesdate = DataFactory.Database().ExecuteBySql(dater);
                    if (succesdate > 0)
                    {
                        Codenum = "1";
                    }
                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SetFormNew(string KeyValue)
        {
            OA_GYSCPXX entity = repositoryfactory.Repository().FindEntity(KeyValue);
            string strJson = entity.ToJson();
            //自定义
            strJson = strJson.Insert(1, Base_FormAttributeBll.Instance.GetBuildForm(KeyValue));
            return Content(strJson);
        }
        public ActionResult SetFormDetail(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_FormAttributeValue where ObjectId ='{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            return Content(list.Rows[0]["objectparameterjson"].ToJson());

        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(OA_GYSCPXX entity, string KeyValue, string BuildFormJson)
        {
            try
            {
                string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_GYSCPXX Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                Base_FormAttributeBll.Instance.SaveBuildForm(BuildFormJson, entity.id, ModuleId, isOpenTrans);
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}
