using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Data;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 项目信息表控制器
    /// </summary>
    public class PM_ProjecInfoController : PublicController<PM_ProjecInfo>
    {
        PM_ProjecInfoBll pp_bll = new PM_ProjecInfoBll();
        string ModuleId = "f26a64be-e9e7-48c9-bd10-320c9c7f6227";
        Base_CodeRuleBll base_coderulebll = new Base_CodeRuleBll();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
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
        //[ManagerPermission(PermissionMode.Ignore)]
        public ActionResult SetProjectForm(string KeyValue)
        {
            PM_ProjecInfo base_user = DataFactory.Database().FindEntity<PM_ProjecInfo>(KeyValue);
            if (base_user == null)
            {
                return Content("");
            }
            Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId);
            PM_CustomerInfo CustomerInfo = DataFactory.Database().FindEntity<PM_CustomerInfo>(base_user.prowner);
            string strJson = base_user.ToJson();
            //公司
            strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_company.FullName + "\",");
            strJson = strJson.Insert(1, "\"cjfname\":\"" + CustomerInfo.cname + "\",");
            return Content(strJson);
        }

        public virtual ActionResult SubmitPJForm(PM_ProjecInfo entity, string KeyValue, string BuildFormJson)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                PM_ProjecInfo Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);
                    //总计划表新增一条记录
                    PM_Plan pp = new PM_Plan();
                    pp.Create();
                    pp.ptid = entity.ptid;
                    database.Insert(pp, isOpenTrans);
                    //成本预算表新增一条记录
                    PM_Cost pc = new PM_Cost();
                    pc.Create();
                    pc.ptid = entity.ptid;
                    database.Insert(pc, isOpenTrans);
                    base_coderulebll.OccupyBillCode(ManageProvider.Provider.Current().UserId, ModuleId, isOpenTrans);
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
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
        /// 获取项目经纬度
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="ciid"></param>
        /// <returns></returns>
        public ActionResult GetjwdList(string KeyValue, string ciid)
        {

            DataTable ListData = pp_bll.GetProjectList();

            var JsonData = new
            {
                rows = ListData,
            };
            string strJson = JsonData.ToJson();
            return Content(strJson);

        }
        /// <summary>
        /// 获取当前用户的项目列表
        /// </summary>
        /// <returns></returns>
        public ActionResult ProjectListJson()
        {
            PM_ProjecInfoBll pm_projecInfobll = new PM_ProjecInfoBll();
            DataTable ListData = pm_projecInfobll.GetProjectList();
            return Content(ListData.ToJson());
        }
        /// <summary>
        /// 获取自动单据编码
        /// </summary>
        /// <returns></returns>
        private string PCode()
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            return base_coderulebll.GetBillCode(UserId, ModuleId);
        }
        /// <summary>
        /// 表单
        /// </summary>
        /// <returns></returns>
        public override ActionResult Form()
        {
            string KeyValue = Request["KeyValue"];
            if (string.IsNullOrEmpty(KeyValue))
            {
                ViewBag.pcode = this.PCode();
            }
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult DeskList()
        {
            return View();
        }
        ///// <summary>
        ///// 明细视图
        ///// </summary>
        ///// <returns></returns>
        //[ManagerPermission(PermissionMode.Ignore)]
        //public override ActionResult Detail()
        //{
        //    return View();
        //}

        #region 项目参建方
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>        
        public ActionResult PCIndex()
        {
            return View();
        }
        /// <summary>
        /// 项目参建方表单
        /// </summary>
        /// <returns></returns>
        public ActionResult PCForm()
        {

            return View();
        }
        /// <summary>
        /// 项目参建方明细视图
        /// </summary>
        /// <returns></returns>        
        public ActionResult PCDetail()
        {
            return View();
        }

        #region 【参建方 列表】
        /// <summary>
        /// 项目参建方列表
        /// </summary>
        PM_ProjectCustomerBll pc_bll = new PM_ProjectCustomerBll();
        public ActionResult PCGridPageListJson(string ptid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pc_bll.GetPageList(ptid, ref jqgridparam);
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
        #endregion

        #region 【参建方列表表单赋值】
        /// <summary>
        /// 项目参建方表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult PCSetForm(string KeyValue)
        {
            PM_ProjectCustomer base_user = DataFactory.Database().FindEntity<PM_ProjectCustomer>(KeyValue);
            if (base_user == null)
            {
                return Content("");
            }
            //Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId);
            PM_CustomerInfo CustomerInfo = DataFactory.Database().FindEntity<PM_CustomerInfo>(base_user.cid);
            string strJson = base_user.ToJson();
            //公司
            //strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_company.FullName + "\",");
            strJson = strJson.Insert(1, "\"cjfname\":\"" + CustomerInfo.cname + "\",");
            return Content(strJson);
        }
        /// <summary>
        /// 项目参建方明细查看表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult PCSetDetailForm(string KeyValue)
        {
            PM_ProjectCustomer ProjectCustomer = DataFactory.Database().FindEntity<PM_ProjectCustomer>(KeyValue);
            if (ProjectCustomer == null)
            {
                return Content("");
            }            
            PM_CustomerInfo CustomerInfo = DataFactory.Database().FindEntity<PM_CustomerInfo>(ProjectCustomer.cid);
            string strJson = CustomerInfo.ToJson();
            strJson = strJson.Insert(1, "\"remark\":\"" + ProjectCustomer.remark + "\",");
            return Content(strJson);
        }
        #endregion

        #region 【参建方 删除】
        /// <summary>
        /// 项目参建方删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [LoginAuthorize]
        public ActionResult PCDelete(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                RepositoryFactory<PM_ProjectCustomer> repositoryfactory = new RepositoryFactory<PM_ProjectCustomer>();
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = repositoryfactory.Repository().Delete(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<PM_ProjectCustomer>().ToString();
                    PM_ProjectCustomer entity = new PM_ProjectCustomer();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = repositoryfactory.Repository().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                WriteLog(IsOk, array, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 【参建方 新增和修改】
        /// <summary>
        /// 项目参建方保存表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult PCSubmitForm(PM_ProjectCustomer entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                RepositoryFactory<PM_ProjectCustomer> repositoryfactory = new RepositoryFactory<PM_ProjectCustomer>();
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_ProjectCustomer Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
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
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 【写日志】
        /// <summary>
        /// 写入作业日志（新增、修改）
        /// </summary>
        /// <param name="IsOk">操作状态</param>
        /// <param name="entity">实体对象</param>
        /// <param name="Oldentity">之前实体对象</param>
        /// <param name="Message">备注信息</param>
        public void WriteLog(int IsOk, PM_ProjectCustomer entity, PM_ProjectCustomer Oldentity, string KeyValue, string Message = "")
        {
            if (!string.IsNullOrEmpty(KeyValue))
            {
                Base_SysLogBll.Instance.WriteLog(Oldentity, entity, OperationType.Update, IsOk.ToString(), Message);
            }
            else
            {
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
            }
        }
        #endregion

        #endregion

    }
}