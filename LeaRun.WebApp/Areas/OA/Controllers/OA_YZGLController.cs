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
    /// OA_YZGL[印章使用申请]控制器
    /// </summary>
    public class OA_YZGLController : PublicController<OA_YZGL>
    {
        OA_YZGLBll hr_yzglbll = new OA_YZGLBll();

        public ActionResult IndexNew(string id)
        {
            ViewBag.FlowID = id;
            return View("Index");
        }

        public ActionResult FormNew()
        {
            ViewBag.userid = ManageProvider.Provider.Current().UserId;
            ViewBag.username = ManageProvider.Provider.Current().UserName;
            ViewBag.companyid = ManageProvider.Provider.Current().CompanyId;
            ViewBag.companyname = ManageProvider.Provider.Current().CompanyName;
            ViewBag.departid = ManageProvider.Provider.Current().DepartmentId;
            ViewBag.departname = ManageProvider.Provider.Current().DepartmentName;
            return View("Form");
        }

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string starttime, string endtime, string username, string FlowID, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_yzglbll.GetPageList(starttime, endtime, username, FlowID, ref jqgridparam);
                ListData.Columns.Add("YZBH",typeof(string));
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    string YZBH = "";
                    List<OA_YZGLSub> lsg = DataFactory.Database().FindList<OA_YZGLSub>(" and mainid='" + ListData.Rows[i]["id"] + "' order by idx ");
                    for (int j = 0; j < lsg.Count; j++)
                    {
                        if (YZBH == "1" && (lsg[j].yzmc.Contains("公章") || lsg[j].yzmc.Contains("合同专用章")))
                        {
                            YZBH = "2";
                        }
                        else
                        {
                            if (lsg[j].yzmc.Contains("公章") || lsg[j].yzmc.Contains("合同专用章"))
                            {
                                YZBH = "0";
                            }
                        }
                        if (YZBH == "0" && (lsg[j].yzmc.Contains("法人名章") || lsg[j].yzmc.Contains("财务专用章")))
                        {
                            YZBH = "2";
                        }
                        else
                        {
                            if (lsg[j].yzmc.Contains("法人名章") || lsg[j].yzmc.Contains("财务专用章"))
                            {
                                YZBH = "1";
                            }
                        }
                    }
                    ListData.Rows[i]["YZBH"] = YZBH;
                }
                ListData.AcceptChanges();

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

        public ActionResult SpIndex(string id)
        {
            ViewBag.flowNo = id;
            ViewBag.IsFlow = false;
            ViewBag.No = id;
            return View();
        }

        public ActionResult WcIndex(string id)
        {
            ViewBag.flowNo = id;
            ViewBag.IsFlow = false;
            ViewBag.No = id;
            return View();
        }

        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        //[HttpPost]
        //[ValidateInput(false)]
        //[LoginAuthorize]
        //public virtual ActionResult SubmitFormNew(OA_YZGL entity, string KeyValue)
        //{
        //    try
        //    {
        //        int IsOk = 0;
        //        string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
        //        if (!string.IsNullOrEmpty(KeyValue))
        //        {
        //            OA_YZGL Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
        //            entity.Modify(KeyValue);
        //            IsOk = repositoryfactory.Repository().Update(entity);
        //            this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
        //        }
        //        else
        //        {
        //            entity.Create();
        //            IsOk = repositoryfactory.Repository().Insert(entity);
        //            this.WriteLog(IsOk, entity, null, KeyValue, Message);
        //        }
        //        return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormNew(string KeyValue)
        {
            OA_YZGL entity = DataFactory.Database().FindEntity<OA_YZGL>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }

            Base_Department depart = DataFactory.Database().FindEntityByWhere<Base_Department>("  and DepartmentId='" + entity.departid + "'");
            Base_DataDictionary base_DataDictionary = DataFactory.Database().FindEntityByWhere<Base_DataDictionary>(" and Code='流程类别'");
            Base_DataDictionaryDetail base_DataDictionarydetail = DataFactory.Database().FindEntityByWhere<Base_DataDictionaryDetail>(" and DataDictionaryId='"+ base_DataDictionary.DataDictionaryId + "' and Code='"+ entity.lclb + "'");
         
            string strJson = entity.ToJson();

            strJson = strJson.Insert(1, "\"departmentname\":\"" + depart.FullName + "\",");
            strJson = strJson.Insert(1, "\"lclbname\":\"" + base_DataDictionarydetail.FullName + "\",");

            return Content(strJson);
        }

        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitxmslForm(OA_YZGL entity, List<OA_YZGLSub> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_YZGL Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_YZGLSub", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                string YZBH = "";
                if (sub != null)
                {
                    foreach (OA_YZGLSub sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                        if (YZBH == "1" && (sg.yzmc.Contains("公章") || sg.yzmc.Contains("合同专用章")))
                        {
                            YZBH = "2";
                        }
                        else
                        {
                            if (sg.yzmc.Contains("公章") || sg.yzmc.Contains("合同专用章"))
                            {
                                YZBH = "0";
                            }
                        }
                        if (YZBH == "0" && (sg.yzmc.Contains("法人名章") || sg.yzmc.Contains("财务专用章")))
                        {
                            YZBH = "2";
                        }
                        else
                        {
                            if (sg.yzmc.Contains("法人名章") || sg.yzmc.Contains("财务专用章"))
                            {
                                YZBH = "1";
                            }
                        }
                    }
                    database.Insert<OA_YZGLSub>(sub, isOpenTrans);
                }
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message+"-"+YZBH }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    
        [LoginAuthorize]
        public ActionResult SetXxslsubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_YZGLSub> lsg = DataFactory.Database().FindList<OA_YZGLSub>(" and mainid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
    }
}