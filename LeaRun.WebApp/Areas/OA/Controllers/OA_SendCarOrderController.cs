using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_SendCarOrder[派车单]控制器
    /// </summary>
    public class OA_SendCarOrderController : PublicController<OA_SendCarOrder>
    {
        OA_SendCarOrderBll mOA_SendCarOrderBll = new OA_SendCarOrderBll();

        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mOA_SendCarOrderBll.GetPageList(keywords, ref jqgridparam);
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
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetSendCarOrderForm(string KeyValue)
        {
            OA_SendCarOrder tOA_SendCarOrder = DataFactory.Database().FindEntity<OA_SendCarOrder>(KeyValue);
            if (tOA_SendCarOrder == null)
            {
                return Content("");
            }
            Base_User base_User = DataFactory.Database().FindEntity<Base_User>(tOA_SendCarOrder.CreateUserId);
            
            string strJson = tOA_SendCarOrder.ToJson();
            //用车申请
            OA_ApplicationCar tOA_ApplicationCar = DataFactory.Database().FindEntity<OA_ApplicationCar>(tOA_SendCarOrder.AcId);
            Base_Company base_Company = DataFactory.Database().FindEntity<Base_Company>(tOA_ApplicationCar.CompanyId);
            Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(tOA_ApplicationCar.DepartmentId);
            Base_User Acbase_User = DataFactory.Database().FindEntity<Base_User>(tOA_ApplicationCar.CreateUserId);
            OA_AutomobileArchives tOA_AutomobileArchives = DataFactory.Database().FindEntity<OA_AutomobileArchives>(tOA_SendCarOrder.AmaId);
            Base_User DriverUser = DataFactory.Database().FindEntity<Base_User>(tOA_SendCarOrder.DriverUserId);
            //用车申请单
            strJson = strJson.Insert(1, "\"AcName\":\"" + tOA_ApplicationCar.Title + "\",");
            //用车开始时间
            strJson = strJson.Insert(1, "\"ApplicationStartDate\":\"" + tOA_ApplicationCar.ApplicationStartDate + "\",");
            //用车结束时间
            strJson = strJson.Insert(1, "\"ApplicationEndDate\":\"" + tOA_ApplicationCar.ApplicationEndDate + "\",");
            //所在公司
            strJson = strJson.Insert(1, "\"ApplicationCompanyName\":\"" + base_Company.FullName + "\",");
            //所在部门
            strJson = strJson.Insert(1, "\"ApplicationDepartmentName\":\"" + base_Department.FullName + "\",");
            //申请人
            strJson = strJson.Insert(1, "\"ApplicationCreateUserName\":\"" + Acbase_User.RealName + "\",");
            //派遣车辆
            strJson = strJson.Insert(1, "\"AmaName\":\"" + tOA_AutomobileArchives.LicensePlateNum + "\",");
            //驾驶员
            strJson = strJson.Insert(1, "\"DriverUserName\":\"" + DriverUser.RealName + "\",");
            //创建人
            strJson = strJson.Insert(1, "\"CreateUserName\":\"" + base_User.RealName + "\",");
           
             
            return Content(strJson);
        }
        string ModuleId = "4732aea3-bdcc-4ed3-b250-5e5c8fe22305";
        Base_CodeRuleBll base_coderulebll = new Base_CodeRuleBll();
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
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SendCarOrderSubmitForm(OA_SendCarOrder entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_SendCarOrder Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.SendCode=  PCode();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    //改写用车申请状态
                    OA_ApplicationCar tOA_ApplicationCar = DataFactory.Database().FindEntity<OA_ApplicationCar>(entity.AcId);
                    tOA_ApplicationCar.IsSendCar = 1;
                   
                    RepositoryFactory<OA_ApplicationCar> repositoryfactorytOApplicationCar = new RepositoryFactory<OA_ApplicationCar>();
                    repositoryfactorytOApplicationCar.Repository().Update(tOA_ApplicationCar);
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


        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public virtual ActionResult ApplicationCarListSelect()
        {
            return View();
        }
       
        [ManagerPermission(PermissionMode.Enforce)]
        public virtual ActionResult CarListSelect()
        {
            return View();
        }

 
        [ManagerPermission(PermissionMode.Enforce)]
        public virtual ActionResult UserSelect()
        {
            return View();
        }

    }
}