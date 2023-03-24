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
using System.Web;
//using HAWebMvc.Util;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ZCFL[资产分类]控制器
    /// </summary>
    public class OA_BGSGController : PublicController<OA_BGSG>
    {
        OA_BGSGBll OA_BGSGbll = new OA_BGSGBll();
        public ActionResult DepartIndex()
        {
            return View();
        }

        public ActionResult DepartForm()
        {
            return View();
        }

        public ActionResult KSForm()
        {
            return View();
        }

        public ActionResult finceDetail()
        {
            return View();
        }

        public ActionResult DepartDetail()
        {
            return View();
        }

        public ActionResult KSIndex()
        {
            return View();
        }

        public ActionResult finceIndex()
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
        public ActionResult GridPageListJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_BGSGbll.GetPageListNew(keywords, ref jqgridparam);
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


        public ActionResult GridPageListJsonKS(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_BGSGbll.GetPageListKS(keywords, ref jqgridparam);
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


        public ActionResult GridPageListJsonFince(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_BGSGbll.GetPageListFince(keywords, ref jqgridparam);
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

        public ActionResult GridPageListJsonConfirm(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_BGSGbll.GetPageListConfirm(keywords, ref jqgridparam);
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
        





        public ActionResult GridPageListJson(string keywords, string starttime, string endtime,string ckname, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_BGSGbll.GetPageList(keywords, starttime, endtime, ckname, ref jqgridparam);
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

        public ActionResult SetLeadFunLead(string Lead,string leaduserid,string KeyValue)
        {
            OA_BGSG oa_zcfl = repositoryfactory.Repository().FindEntity(KeyValue);
            oa_zcfl.Lead = Lead;
            oa_zcfl.leaduserid = leaduserid;
            int count = repositoryfactory.Repository().Update(oa_zcfl);


            string msg = "";
            if (count == 1)
            {
                if (Lead == "3")
                {
                    msg = "审核通过！";
                }
                else if (Lead == "4")
                {
                    msg = "审核未通过！";
                }
            }

            var JsonData = new
            {
                rows = msg
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult SetCause(OA_BGSGCause entity, string cause, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {


                int IsOk = 0;

                entity.Create();
                entity.mainid=KeyValue;
                entity.cause = cause;

                IsOk = database.Insert<OA_BGSGCause>(entity);
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                database.Commit();

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString() }.ToString());
            }
            catch (Exception )
            {
                database.Rollback();
                return null;
            }
        }

        public ActionResult SetKsCause(OA_BGSGCause entity, string kscause, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                entity.Create();
                entity.mainid = KeyValue;
                entity.kscause = kscause;
                IsOk = database.Insert<OA_BGSGCause>(entity);
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString() }.ToString());
            }
            catch (Exception )
            {
                database.Rollback();
                return null;
            }
        }

        public ActionResult getCause(OA_BGSGCause entity,string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                OA_BGSGCause basgCause = DataFactory.Database().FindEntityBySql<OA_BGSGCause>("select TOP 1 * from OA_BGSGCause WHERE mainid='" + KeyValue + "' ORDER BY createdate desc");
                string msg = basgCause.cause;
                var JsonData = new
                {
                    rows = msg
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {
                database.Rollback();
                return null;
            }
        }

        public ActionResult getKsCause(OA_BGSGCause entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                OA_BGSGCause basgCause = DataFactory.Database().FindEntityBySql<OA_BGSGCause>("select TOP 1 * from OA_BGSGCause WHERE mainid='" + KeyValue + "' ORDER BY createdate desc");
                string msg = basgCause.kscause;
                var JsonData = new
                {
                    rows = msg
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {
                database.Rollback();
                return null;
            }
        }

        public ActionResult SetLeadFunNew(string Lead, string leadksuserid,string kscause, string KeyValue)
        {
            OA_BGSG oa_zcfl = repositoryfactory.Repository().FindEntity(KeyValue);
            oa_zcfl.leadks = Lead;
            if (Lead == "4")
            {
                oa_zcfl.Lead = "0";
            }
            oa_zcfl.leadksuserid = leadksuserid;
            int count = repositoryfactory.Repository().Update(oa_zcfl);
            string msg = "";
            if (count == 1)
            {
                if (Lead == "3")
                {
                    msg = "审核通过！";
                }
                else if (Lead == "4")
                {
                    Base_User base_user = DataFactory.Database().FindEntity<Base_User>(oa_zcfl.CreateUserId);
                    List<string> li = new List<string>();
                    if(!string.IsNullOrEmpty(base_user.Email))
                    {
                        li.Add(base_user.Email);
                    }
                    if (li.Count > 0)
                    {
                        HAWebMvc.Util.EmailUtil.SendExchangeEmail(li, "申请被打回", kscause);
                    }
                   

                    msg = "审核未通过！";
                }
            }

            var JsonData = new
            {
                rows = msg
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult SetLeadFunFince(string leadfince, string leadfinceuserid, string KeyValue)
        {
            OA_BGSG oa_zcfl = repositoryfactory.Repository().FindEntity(KeyValue);
            oa_zcfl.leadfince = leadfince;
            oa_zcfl.leadfinceuserid = leadfinceuserid;
            int count = repositoryfactory.Repository().Update(oa_zcfl);
            string msg = "";
            if (count == 1)
            {
                if (leadfince == "3")
                {
                    msg = "审核通过！";
                }
                else if (leadfince == "4")
                {
                    msg = "审核未通过！";
                }
            }

            var JsonData = new
            {
                rows = msg
            };
            return Content(JsonData.ToJson());
        }


        

        public ActionResult SubmitxmslFormNew(OA_BGSG entity, List<OA_BGSGConfirm> sub, string KeyValue)
        {
            OA_BGSGBll bgsgbll = new OA_BGSGBll();
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_BGSG Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_BGSGConfirm", "mainid", KeyValue, isOpenTrans);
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

                int sumall = 0;

                if (sub != null)
                {
                    foreach (OA_BGSGConfirm sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sumall = (int)sg.sum + sumall;
                        if (sg.instorage == 1)
                        {
                            bgsgbll.setKCB(sg);
                        }
                        sg.idx = sub.IndexOf(sg);

                    }
                    database.Insert<OA_BGSGConfirm>(sub, isOpenTrans);
                }
              

                entity.sum = sumall;

                database.Update(entity, isOpenTrans);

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
        [LoginAuthorize]

        public ActionResult SubmitxmslForm(OA_BGSG entity, List<OA_BGSGConfirm> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_BGSG Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_BGSGConfirm", "mainid", KeyValue, isOpenTrans);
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

                int sumall = 0;

                if (sub != null)
                {
                    foreach (OA_BGSGConfirm sg in sub)
                    {
                        sg.Create();
                        sg.CreateDate =Convert.ToDateTime( entity.ApplicationDate);
                        sg.mainid = KeyValue;
                        sumall=(int)sg.sum+sumall;
                        sg.instorage = 1;
                        //sg.sum = sg.price * sg.Number;
                        sg.idx = sub.IndexOf(sg);

                    }
                    database.Insert<OA_BGSGConfirm>(sub, isOpenTrans);
                }

                entity.sum = sumall;

                database.Update(entity, isOpenTrans);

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
        [LoginAuthorize]
        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_BGSGConfirm> lsg = DataFactory.Database().FindList<OA_BGSGConfirm>(" and mainid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }

      
    }



}