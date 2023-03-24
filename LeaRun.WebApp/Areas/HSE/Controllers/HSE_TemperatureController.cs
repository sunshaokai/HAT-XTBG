

using LeaRun.Business;
using LeaRun.Business.HSE;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.HSE;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HSE.Controllers
{
    public class HSE_TemperatureController : PublicController<HSE_Temperature>
    {
        HSE_TemperatureBll bll = new HSE_TemperatureBll();
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult FormPassLogin()
        {
            return View("Form");
        }
        public ActionResult GridPageJsonNew(string keywords,string workdate, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetDataTemperature(keywords, workdate, ref jqgridparam);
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
        public ActionResult GetTemperatureEChartData(string code)
        {
            try
            {
                string sql = string.Format(@" select * from HSE_Temperature where code = '{0}' order by workdate asc", code);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (!DataHelper.IsExistRows(dt))
                {
                    return Content("该员工无体温监测数据");
                }
                List<EChartModel> li = new List<EChartModel>();

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    EChartModel ecm = new EChartModel();
                    ecm.group = "体温监测";
                    ecm.name = dt.Rows[j]["workdate"].ToString();
                    ecm.otherA = dt.Rows[j]["uptemperdatetime"].ToString();
                    ecm.type = "line";
                    if (dt.Rows[j]["uptemper"].ToString() == "")
                    {
                        ecm.value = Convert.ToDecimal(dt.Rows[j]["downtemper"].ToString() == "" ? null : dt.Rows[j]["downtemper"].ToString());
                    }
                    else
                    {
                        ecm.value = Convert.ToDecimal(dt.Rows[j]["uptemper"].ToString() == "" ? null : dt.Rows[j]["uptemper"].ToString());
                    }
                    li.Add(ecm);
                    //EChartModel ecm2 = new EChartModel();
                    //ecm2.group = "体温监测下班";
                    //ecm2.name = dt.Rows[j]["workdate"].ToString();
                    //ecm2.otherA = dt.Rows[j]["downtemperdatetime"].ToString();
                    //ecm2.type = "line";
                    //ecm2.value = Convert.ToDecimal(dt.Rows[j]["downtemper"].ToString() == "" ? "0": dt.Rows[j]["downtemper"].ToString());//显示每一个零件生产所耗时间
                    //li.Add(ecm2);
                }
                var JsonData = new
                {
                    datalist = li,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        public ActionResult SetTemperatureForm(string KeyValue, string WorkDate)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            Base_User base_user = DataFactory.Database().FindEntityByWhere<Base_User>(" and ControlCode like '%" + KeyValue + "%' and state in ('正式','试用期')");
            string strJson = base_user.ToJson();

            DataTable ListData = bll.GetDataTable(KeyValue, WorkDate);
            if (ListData != null && ListData.Rows.Count > 0)
            {
                strJson = strJson.Insert(1, ListData.ToJson().Replace("{", "").Replace("}", "").Replace("[", "").Replace("]", "") + ",");
            }
            return Content(strJson);
        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public virtual ActionResult SubmitFormNew(HSE_Temperature entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                HSE_Temperature isExists = repositoryfactory.Repository().FindEntityByWhere(" and workdate='"+entity.workdate+"' and code='"+entity.code+"'");
                if (isExists.code == null)
                {
                    if (!string.IsNullOrEmpty(KeyValue) && KeyValue != "undefined")
                    {
                        HSE_Temperature Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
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
                    if (entity.uptemper != null && (Convert.ToDouble(entity.uptemper) < 36.1 || Convert.ToDouble(entity.uptemper) > 37.2))
                    {
                        //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Louie.Lu@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" }, null, "体温异常报警", "员工：" + entity.username + "上班体温：" + entity.uptemper + "℃ 超出正常范围！");

                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Louie.Lu@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" }, null, "体温异常报警", "员工：" + entity.username + "上班体温：" + entity.uptemper + "℃ 超出正常范围！");
                    }
                    if (entity.downtemper != null && (Convert.ToDouble(entity.downtemper) < 36.1 || Convert.ToDouble(entity.downtemper) > 37.2))
                    {
                        //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Louie.Lu@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" }, null, "体温异常报警", "员工：" + entity.username + "下班体温：" + entity.downtemper + "℃ 超出正常范围！");

                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Kyle.Sun@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" }, null, "体温异常报警", "员工：" + entity.username + "下班体温：" + entity.downtemper + "℃ 超出正常范围！");
                    }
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
