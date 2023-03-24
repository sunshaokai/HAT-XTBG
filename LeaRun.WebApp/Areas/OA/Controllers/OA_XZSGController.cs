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
    /// OA_ZCFL[资产分类]控制器
    /// </summary>
    public class OA_XZSGController : PublicController<OA_XZSG>
    {
        OA_XZSGBll oa_xzsgbll = new OA_XZSGBll();
        public ActionResult DepartIndex()
        {
            return View();
        }

        public ActionResult DepartForm()
        {
            return View();
        }

        public ActionResult LeaderForm()
        {
            return View();
        }
        
        public ActionResult DepartDetail()
        {
            return View();
        }

        public ActionResult LeaderIndex()
        {
            return View();
        }

        public ActionResult ConfirmIndex()
        {
            return View();
        }

        public ActionResult ConfirmForm()
        {
            return View();
        }

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, string starttime, string endtime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_xzsgbll.GetPageList(keywords, starttime, endtime, ref jqgridparam);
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


        public ActionResult GridPageListJsonNew(string keywords, string starttime, string endtime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_xzsgbll.GetPageListNew(keywords, ref jqgridparam);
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


        public ActionResult SubmitxmslForm(OA_XZSG entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();

                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_XZSG Oldentity = null;
             try {   if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = DataFactory.Database().FindEntity<OA_XZSG> (KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_BGSGConfirm", "mainid", KeyValue, isOpenTrans);
                }
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult GridPageListJsonNew1(string keywords, string starttime, string endtime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_xzsgbll.GetPageListNew1(keywords, ref jqgridparam);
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


        public ActionResult SetLeadFun(string lead, string KeyValue)
        {
            OA_XZSG oa_zcfl = repositoryfactory.Repository().FindEntity(KeyValue);
            oa_zcfl.lead = lead;
            int count = repositoryfactory.Repository().Update(oa_zcfl);
            var JsonData = new
            {
                rows = count
            };
            return Content(JsonData.ToJson());
        }


        public ActionResult GridPageListJson1(string keywords, string starttime, string endtime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_xzsgbll.GetPageList1(keywords, starttime, endtime, ref jqgridparam);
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


        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_XZSGCollect> lsg = DataFactory.Database().FindList<OA_XZSGCollect>(" and mainid='" + KeyValue + "' ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }

        public ActionResult SetSubConfirmForm(string KeyValue)
        {
            string strJson = "";
            List<OA_BGSGConfirm> lsg = DataFactory.Database().FindList<OA_BGSGConfirm>(" and mainid='" + KeyValue + "' ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }

        public ActionResult SubmitSubForm(OA_XZSG entity, List<OA_XZSGCollect> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_XZSG Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_XZSGCollect", "mainid", KeyValue, isOpenTrans);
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

                if (sub != null)
                {
                    foreach (OA_XZSGCollect sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        //sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<OA_XZSGCollect>(sub, isOpenTrans);
                }

                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult buildXZSFD(OA_BGSG entity, string KeyValue, string odd)
        {
            //返回值需参考
            try
            {
                string[] keyvalues = KeyValue.Split(new char[] { ',' });

                int allsum = 0;

                for (int i = 0; i < keyvalues.Length; i++)
                {
                    OA_BGSG oa_zcfl = DataFactory.Database().FindEntity<OA_BGSG>(keyvalues[i]);
                    allsum = Convert.ToInt32(oa_zcfl.sum) + allsum;
                }

                oa_xzsgbll.SetCollect(keyvalues, odd, allsum);

                var JsonData = new
                {
                    rows = "成功",
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
    }
}