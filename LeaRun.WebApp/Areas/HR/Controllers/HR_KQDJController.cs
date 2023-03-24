using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_KQDJ[考勤登记]控制器
    /// </summary>
    public class HR_KQDJController : PublicController<HR_KQDJ>
    {
        HR_KQDJBll hr_kqdjbll = new HR_KQDJBll();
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
                DataTable ListData = hr_kqdjbll.GetPageList(starttime, endtime, username, ref jqgridparam);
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
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GetCQLData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_kqdjbll.GetCQLData(DateTime.Now.Year, DateTime.Now.AddMonths(-1).Month);
                var JsonData = new
                {
                    rows = ListData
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
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitFormNew(HR_KQDJ entity)
        {
            try
            {
                int IsOk = 0;
                string Message = "签到成功。";
                entity.Create();
                IsOk = repositoryfactory.Repository().Insert(entity);
                this.WriteLog(IsOk, entity, null, entity.id, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, entity.id, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "签到失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult GetQdInfo(HR_KQDJ entity)
        {
            DateTime dt = Convert.ToDateTime(entity.qdrq);
            HR_KQDJ newEntity = repositoryfactory.Repository().FindEntityByWhere(" and Year(qdrq)='"+dt.Year+"' and month(qdrq)='"+dt.Month+"' and day(qdrq)='"+dt.Day+"' and userid='" + entity.userid+"'");
            string result = "";
            if (newEntity.userid != "" && newEntity.userid != null)
            {
                result = "1";
            }
            else
            {
                result = "0";
            }
            return Content(new JsonMessage { Success = true, Code = result, Message = "已签到" }.ToString());
        }

        public ActionResult KQDJReport()
        {
            return View();
        }

        /// <summary>
        /// 返回关键节点列。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGridColModel(string KeyValue, string year, string month)
        {
            IDatabase database = DataFactory.Database();
            IList<object> colModel = new List<object>();
            colModel.Add(new { label = "userid", name = "userid", index = "userid", width = 0, align = "center", sortable = false, hidden = true, frozen = true });
            colModel.Add(new { label = "员工姓名", name = "username", index = "username", width = 200, align = "center", sortable = false, frozen = true });
            try
            {
                //获取每月天数生成动态列
                int days = DateTime.DaysInMonth(Convert.ToInt32(year), Convert.ToInt32(month));
                for (int i = 1; i < days+1; i++)
                {
                    colModel.Add(new { label = i.ToString(), name = i.ToString(), index = i.ToString(), width = 50, align = "center", sortable = false,
                        formatter = "fontFormatter"
                    });
                }
                colModel.Add(new
                {
                    label = "统计",
                    name = "total",
                    index = "total",
                    width = 50,
                    align = "center",
                    sortable = false
                });
                var JsonData = new
                {
                    colModel = colModel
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
        /// 返回关键节点进度列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageListJsonNew(string departid, string KeyValue, string year, string month)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"select a.* from Base_User a left join Base_Department b on a.DepartmentId = b.DepartmentId where 1=1");
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    strSql.Append(@" and a.realname like '%"+KeyValue+"%'");
                }

                if (!string.IsNullOrEmpty(departid) && departid != "null")
                {
                    strSql.Append(@" and b.DepartmentId ='" + departid + "'");
                }
                strSql.Append(@" order by a.realname");
                DataTable dt = database.FindTableBySql(strSql.ToString());
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        row = new JObject();
                        string userid = dt.Rows[i]["userid"].ToString();
                        row.Add("userid", userid);
                        row.Add("username", dt.Rows[i]["realname"].ToString());
                        int days = DateTime.DaysInMonth(Convert.ToInt32(year), Convert.ToInt32(month));
                        int totalCount = 0;
                        for (int j = 1; j < days + 1; j++)
                        {
                            DataTable dt1 = database.FindTableBySql("select * from [dbo].[HR_KQDJ] where year(qdrq) = '"+year+ "' and month(qdrq) = '" + month + "' and day(qdrq) = '"+j.ToString()+"' and userid = '"+ userid + "'");
                            if (dt1.Rows.Count>0)
                            {
                                row.Add(j.ToString(), "√");
                                totalCount++;
                            }
                            else
                            {
                                row.Add(j.ToString(), "×");
                            }
                        }
                        row.Add("total", totalCount.ToString());
                        jsonObject.rows.Add(row);
                    }
                }

                return Content(jsonObject.ToString());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

    }
}