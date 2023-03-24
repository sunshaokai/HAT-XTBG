using LeaRun.Entity;
using LeaRun.Utilities;
using System.Web.Mvc;
using LeaRun.Repository;
using System;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Collections.Generic;
using System.Diagnostics;
using LeaRun.Business;
using System.Data;
using System.Text;
namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 工程日志表控制器
    /// </summary>
    public class PM_gcrzController : PublicController<PM_gcrz>
    {
        PM_gcrzBll pp_bll = new PM_gcrzBll();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SetDetailForm(string KeyValue)
        {
            PM_gcrz pm_gcrz = DataFactory.Database().FindEntity<PM_gcrz>(KeyValue);
            string strJson = pm_gcrz.ToJson();

            if (pm_gcrz.ptid != null)//填写工程日志允许不选项目
            { 
                PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_gcrz.ptid);
                strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称
            }
            string brguanlirenName = "";
            if (!string.IsNullOrEmpty(pm_gcrz.brguanlirenid))
            {
                foreach (string varbrguanlirenid in pm_gcrz.brguanlirenid.Split(','))
                {
                    if (!string.IsNullOrEmpty(varbrguanlirenid))
                    {
                        Base_User brguanlirenNameuser = DataFactory.Database().FindEntity<Base_User>(varbrguanlirenid);
                        brguanlirenName += brguanlirenNameuser.RealName + ",";
                    }

                }
                if (!string.IsNullOrEmpty(brguanlirenName))
                {
                    brguanlirenName = brguanlirenName.Substring(0, brguanlirenName.Length - 1);
                }
            }
            strJson = strJson.Insert(1, "\"brguanlirenName\":\"" + brguanlirenName + "\",");//项目名称
            Base_User xmfuzherenuser = DataFactory.Database().FindEntity<Base_User>(pm_gcrz.xmfuzheren);
            strJson = strJson.Insert(1, "\"xmfuzherenName\":\"" + xmfuzherenuser.RealName + "\",");//项目名称
            //List<PM_gcrz_shigong> lsg = DataFactory.Database().FindList<PM_gcrz_shigong>("gid", KeyValue);
            //if (lsg.Count > 0)
            //{
            //    strJson = strJson.Insert(1, "\"shigong\":\"" + lsg.ToJson() + "\",");
            //}
            //获取 附件信息
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_gcrz.gid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            return Content(strJson);
        }



        [LoginAuthorize]
        public ActionResult SetgcrzForm(string KeyValue)
        {
            PM_gcrz pm_gcrz = repositoryfactory.Repository().FindEntity(KeyValue);
            string strJson = pm_gcrz.ToJson();
            string brguanlirenName = "";
            if (!string.IsNullOrEmpty(pm_gcrz.brguanlirenid))
            {
                foreach (string varbrguanlirenid in pm_gcrz.brguanlirenid.Split(','))
                {
                    if (!string.IsNullOrEmpty(varbrguanlirenid))
                    {
                        Base_User brguanlirenNameuser = DataFactory.Database().FindEntity<Base_User>(varbrguanlirenid);
                        brguanlirenName += brguanlirenNameuser.RealName + ",";
                    }

                }
                if (!string.IsNullOrEmpty(brguanlirenName))
                {
                    brguanlirenName = brguanlirenName.Substring(0, brguanlirenName.Length - 1);
                }
            }
            // Base_User brguanlirenNameuser = DataFactory.Database().FindEntity<Base_User>(pm_gcrz.brguanlirenid);
            strJson = strJson.Insert(1, "\"brguanlirenName\":\"" + brguanlirenName + "\",");//项目名称
            Base_User xmfuzherenuser = DataFactory.Database().FindEntity<Base_User>(pm_gcrz.xmfuzheren);
            strJson = strJson.Insert(1, "\"xmfuzherenName\":\"" + xmfuzherenuser.RealName + "\",");//项目名称
            //获取 附件信息
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_gcrz.gid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            return Content(strJson);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SetShiGongForm(string KeyValue)
        {
            string strJson = "";
            List<PM_gcrz_shigong> lsg = DataFactory.Database().FindList<PM_gcrz_shigong>(" and gid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="shigong"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SubmitgcrzForm(PM_gcrz entity, List<PM_gcrz_shigong> shigong, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            //string fujianId = Request.Form["fujianid"];
            //string[] _fujianId = Request.Form["_fujianid"].Substring(0).Split('*');
            //string[] fujianDetail = Request.Form["fujianDetail"].Substring(0).Split('*');
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                PM_gcrz Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("PM_gcrz_shigong", "gid", KeyValue, isOpenTrans);
                    foreach (PM_gcrz_shigong sg in shigong)
                    {
                        sg.Create();
                        sg.gid = KeyValue;
                        sg.idx = shigong.IndexOf(sg);
                    }
                    database.Insert<PM_gcrz_shigong>(shigong, isOpenTrans);
                    /*
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.gid + "' where NetworkFileId in (" + fujianId + ")");
                        for (int i = 0; i < _fujianId.Length; i++)
                        {
                            strSql.Append(@"update Base_NetworkFile set FileDetail='" + fujianDetail[i] + "' where NetworkFileId='" + _fujianId[i] + "'");
                        }
                    }
                    */
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);
                    foreach (PM_gcrz_shigong sg in shigong)
                    {
                        sg.Create();
                        sg.gid = entity.gid;
                        sg.idx = shigong.IndexOf(sg);
                    }
                    database.Insert<PM_gcrz_shigong>(shigong, isOpenTrans);
                    /*
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.gid + "' where NetworkFileId in (" + fujianId + ")");
                        for (int i = 0; i < _fujianId.Length; i++)
                        {
                            strSql.Append(@"update Base_NetworkFile set FileDetail='" + fujianDetail[i] + "' where NetworkFileId='" + _fujianId[i] + "'");
                        }
                    }
                    */ 
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }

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
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {

                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pp_bll.GetPageList(keywords, ref jqgridparam);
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
        /// 查询列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public virtual ActionResult Query()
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
        public ActionResult QueryGridPageListJson(string keywords, string ptid, string createuser, string riqi1, string riqi2, string company, JqGridParam jqgridparam)
        {
            try
            {

                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pp_bll.QueryGetPageList(keywords, ptid, createuser, riqi1, riqi2, company, ref jqgridparam);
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
        /// 明细视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public override ActionResult Detail()
        {
            return View();
        }

    }
}