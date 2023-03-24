using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;
using LeaRun.WebApp.Areas.FlowModule.Models;
using LeaRun.DataAccess;
using LeaRun.WebApp.Areas.CommonModule.Controllers;
using System.Collections;
using System.Data.Common;
using System.Reflection;
using System.Text;
using System.IO;

namespace LeaRun.WebApp.Areas.dorm.Controllers
{
    /// <summary>
    /// UserManage[区域表]控制器
    /// </summary>
    public class UserManageController : PublicController<Base_User>
    {
        Base_UserBll base_userbll = new Base_UserBll();
        /// <summary>
        /// 【用户管理】返回用户列表JSON
        /// </summary>
        /// <param name="keywords">查询关键字</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">表格参数</param>
        /// <returns></returns>
        public ActionResult GridPageListJson(string keywords, string state, string CompanyId, string DepartmentId, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
               
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = base_userbll.GetPageListDorm(keywords, state, CompanyId, DepartmentId, ParameterJson, ref jqgridparam);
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
        public ActionResult DownLoadList(string id)
        {
            Dictionary<string, Stream> test = new Dictionary<string, Stream>();
            string sql = string.Format(@" select * from Base_CommonAccessory where CommonId='{0}'", id);
            DataTable Sdt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(Sdt))
            {
                for (int i = 0; i < Sdt.Rows.Count; i++)
                {
                    FileStream fs = new FileStream(Server.MapPath(Sdt.Rows[i]["FilePath"].ToString().Replace("\\", "/")), FileMode.Open);
                    Stream stream = fs;
                    test.Add(Sdt.Rows[i]["filename"].ToString() + Sdt.Rows[i]["filetype"].ToString(), stream);
                }
            }
            return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode("附件压缩包" + ".zip"));//压缩文件下载 
        }
        /// <summary>
        /// 【用户管理】提交表单
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="base_user">用户信息</param>
        /// <param name="base_employee">员工信息</param>
        /// <param name="BuildFormJson">自定义表单</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SubmitUserForm(string KeyValue, Base_User base_user, Base_Employee base_employee, string BuildFormJson)
        {
            string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
            IDatabase database = DataFactory.Database();
            int IsOK = 0;
            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + KeyValue + "'");
            try
            {
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (base_user.Leader == KeyValue)
                    {
                        throw new Exception("不能把自己设为直属领导");
                    }
                    DataTable dt = base_userbll.GetAllSubordinate(KeyValue);
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["userid"].ToString() == base_user.Leader)
                        {
                            throw new Exception("不能把直接下属或间接下属设为直属领导");
                        }
                    }
                }
              
                DbTransaction isOpenTrans = database.BeginTrans();
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                StringBuilder strey = new StringBuilder();
                strey.AppendFormat(@"select * from Base_Post where FullName='{0}'", base_user.PostName);
                DataTable listery = DataFactory.Database().FindTableBySql(strey.ToString());

                if (!string.IsNullOrEmpty(KeyValue))
                {
                    base_user.Modify(KeyValue);
                    base_employee.Modify(KeyValue);
                    IsOK = database.Update(base_user, isOpenTrans);
                    this.WriteLog(IsOK, base_user, user, KeyValue, ManageProvider.Provider.Current().UserName + "在" + DateTime.Now + "编辑并保存" + base_user.RealName + "的信息，合同无固定期限为" + base_user.IsFixedDate + Message);
                    DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new StringBuilder("update employee_room set name='"+base_user.RealName+ "', employee_number='"+base_user.Code+"' where IdentityCardNumber='" + base_user.IdentityCardNumber + "'"));
                    database.Commit();
                    if (base_user.State == "已离职")
                    {
                        DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new StringBuilder("insert into sys_sms values(getdate(),'员工离职提醒','工号：" + base_user.Code + "姓名：" + base_user.RealName + "已离职，请尽快为其办理退房手续！')"));
                    }
                }
                else
                {
                    base_user.Create();
                    base_user.SortCode = CommonHelper.GetInt(BaseFactory.BaseHelper().GetSortCode<Base_User>("SortCode"));
                    base_employee.Create();
                    base_employee.EmployeeId = base_user.UserId;
                    base_employee.UserId = base_user.UserId;
                    IsOK = database.Insert(base_user, isOpenTrans);
                    database.Commit();

                    Base_DataScopePermissionBll.Instance.AddScopeDefault(ModuleId, ManageProvider.Provider.Current().UserId, base_user.UserId, isOpenTrans);
                }
                Base_FormAttributeBll.Instance.SaveBuildForm(BuildFormJson, base_user.UserId, ModuleId, isOpenTrans);
                WriteLog(IsOK, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = base_user.UserId, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult FormAddEmpRoom()
        {
            DataFactory.Database("Dorm_SqlServer").ExecuteByProc("Pro_UpdateRoomUsed");
            return View();
        }
        employee_roomBll employee_roombll = new employee_roomBll();
        /// <summary>
        /// 办理入住信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult InsertEmployeeRomm(employee_room entity, string userid)
        {
            try
            {
                int IsOk = 0;
                string Message = userid == "" ? "新增成功。" : "编辑成功。";
                entity.Create();
                IsOk = employee_roombll.Insert(entity,userid);
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, "-1", "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 住宿数据明细
        /// </summary>
        /// <returns></returns>
        public ActionResult IndexEmpDetail()
        {
            return View();
        }
        employee_roomBll bll = new employee_roomBll();
        /// <summary>
        /// 【用户管理】返回用户列表JSON
        /// </summary>
        /// <param name="keywords">查询关键字</param>
        /// <param name="jqgridparam">表格参数</param>
        /// <returns></returns>
        public ActionResult GridZSListJson(string keywords, LeaRun.DataAccess.JqGridParamDataAccess jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetZSListDorm(keywords, ref jqgridparam);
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

        public ActionResult TXIndex()
        {
            return View();
        }
        /// <summary>
        /// 获取提醒数据
        /// </summary>
        /// <param name="keywords">查询关键字</param>
        /// <param name="jqgridparam">表格参数</param>
        /// <returns></returns>
        public ActionResult GridTXListJson(string keywords,string id, LeaRun.DataAccess.JqGridParamDataAccess jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetTXListDorm(keywords,id, ref jqgridparam);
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
        /// 办理入住页面
        /// </summary>
        /// <returns></returns>
        public ActionResult FormRZ()
        {
            return View();
        }
        /// <summary>
        /// 办理退房页面
        /// </summary>
        /// <returns></returns>
        public ActionResult FormTF()
        {
            return View();
        }
    }
}