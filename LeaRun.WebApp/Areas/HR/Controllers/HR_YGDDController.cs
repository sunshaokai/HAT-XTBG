using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_YGDD[员工调动]控制器
    /// </summary>
    public class HR_YGDDController : PublicController<HR_YGDD>
    {
        HR_YGDDBll hr_htddbll = new HR_YGDDBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string starttime, string endtime, string username, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_htddbll.GetPageList(starttime, endtime, username, ref jqgridparam);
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
        /// 根据userId获取员工信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ActionResult GetUserInfoByUserID(string userId)
        {
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(userId);
            Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId);
            Base_Department base_department = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId);
            Base_ObjectUserRelation base_objectuserrelation = DataFactory.Database().FindEntityByWhere<Base_ObjectUserRelation>(" and category='3' and userid='"+ base_user.UserId + "'");
            Base_Post base_post = DataFactory.Database().FindEntityByWhere<Base_Post>(" and PostId='" + base_objectuserrelation.ObjectId + "'");
            var JsonData = new
            {
                username = base_user.RealName,
                companyid = base_user.CompanyId,
                companyname = base_company.FullName,
                departid = base_user.DepartmentId,
                departname = base_department.FullName,
                gwid = base_post.PostId,
                gwname = base_post.FullName
            };
            return Content(JsonData.ToJson());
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
        public ActionResult SubmitFormNew(HR_YGDD entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_YGDD Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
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
                if (IsOk > 0)
                {
                    Base_User base_user = DataFactory.Database().FindEntity<Base_User>(entity.userid);
                    base_user.CompanyId = entity.xcompanyid;
                    base_user.DepartmentId = entity.xbmid;
                    DataFactory.Database().Update<Base_User>(base_user);

                    Base_ObjectUserRelation base_objectuserrelation = DataFactory.Database().FindEntityByWhere<Base_ObjectUserRelation>(" and category='3' and userid='"+entity.userid+"'");
                    base_objectuserrelation.ObjectId = entity.xgwid;
                    DataFactory.Database().Update<Base_ObjectUserRelation>(base_objectuserrelation);
                }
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