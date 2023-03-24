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
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MLT.Controllers
{
    /// <summary>
    /// InvMasterLocationDetail[InvMasterLocationDetail]控制器
    /// </summary>
    public class InvMasterLocationDetailController : PublicController<InvMasterLocationDetail>
    {
        InvMasterLocationDetailBll bll = new InvMasterLocationDetailBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);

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
        public ActionResult MeForm()
        {
            return View();
        }
        public virtual ActionResult MESetForm(string KeyValue)
        {
            AI_动平衡计算表 entity = DataFactory.Database().FindEntity<AI_动平衡计算表>(KeyValue);
            return Content(entity.ToJson());
        }

        public virtual ActionResult MESubmitForm(AI_动平衡计算表 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    AI_动平衡计算表 Oldentity = DataFactory.Database().FindEntity<AI_动平衡计算表>(KeyValue);//获取没更新之前实体对象
                    entity.id = KeyValue;

                    IsOk = DataFactory.Database().Update<AI_动平衡计算表>(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert<AI_动平衡计算表>(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult QAGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.QAGetPageList(keywords, ref jqgridparam);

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
      
        public ActionResult DPIndex()
        {
            return View();
        }
        public ActionResult SkIndex()
        {
            return View();
        }
        public ActionResult QAfrom()
        {
            return View();
        }
        public ActionResult DEDelete(string KeyValue)
        {
            string sql = string.Format(@"delete from AI_动平衡计算表 where id='{0}'", KeyValue);
            DataTable mmDT = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
        }
          public ActionResult QAGridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.APGetPageListTo(keywords, ref jqgridparam);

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

        public ActionResult QASubmitForm(string KeyValue, InvMasterLocationDetail entity)
        {
            try
            {

                string sql = string.Format(@" update InvMasterLocationDetail set QA涂油抽检='{0}' where id='{1}'", entity.QA涂油抽检, KeyValue);
                DataFactory.Database().FindTableBySql(sql);
                return Content(new { Success = true, Message = "编辑成功！", Code = 1 }.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }
        public ActionResult SKBind()
        {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
         
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            List<string> attement = new List<string>();
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"  select itemnum,qtyonhand,qtyonhand1,location,lotserial,invstatus,datecreated,涂油日期,失效天数,'' sk,备注,已包装,QA涂油抽检   from InvMasterLocationDetail where (是否关闭 is null or 是否关闭='是') order by QtyOnHand desc   ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>件码</th>");
                sb.Append("<th style='" + thStyle + "'>批次号</th>");
                //sb.Append("<th style='" + thStyle + "'>现存数量-库存主记录</th>");
                sb.Append("<th style='" + thStyle + "'>库位</th>");
                sb.Append("<th style='" + thStyle + "'>数量（件）</th>");


                //sb.Append("<th style='" + thStyle + "'>状态</th>");
                sb.Append("<th style='" + thStyle + "'>生成日期</th>");
                sb.Append("<th style='" + thStyle + "'>最近涂油日期</th>");
                sb.Append("<th style='" + thStyle + "'>下次涂油日期</th>");
                sb.Append("<th style='" + thStyle + "'>已包装</th>");
                sb.Append("<th style='" + thStyle + "'>备注</th>");
                sb.Append("<th style='" + thStyle + "'>QA涂油抽检备注</th>");
                sb.Append("</tr>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    int sum = i + 1;

                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["itemnum"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["lotserial"].ToString() + "</td>");
                    //sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["qtyonhand1"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["location"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["qtyonhand1"].ToString().Replace(".00000", "") + "</td>");
                    // sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["invstatus"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["datecreated"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["涂油日期"].ToString() + "</td>");

                    if (dt.Rows[i]["涂油日期"].ToString() != "" && dt.Rows[i]["涂油日期"].ToString() != "&nbsp;" && dt.Rows[i]["失效天数"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["涂油日期"]).AddDays(Convert.ToInt32(dt.Rows[i]["失效天数"])).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["失效天数"].ToString() + "</td>");

                    }
                    if (dt.Rows[i]["已包装"].ToString() == "是")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["已包装"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>否</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["备注"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["QA涂油抽检"].ToString() + "</td>");
                    //if (dt.Rows[i]["涂油日期"].ToString() != "")
                    //{
                    //    if (dt.Rows[i]["失效天数"].ToString() != "")
                    //    {
                    //        if (Convert.ToDateTime(dt.Rows[i]["涂油日期"]).AddDays(Convert.ToInt32(dt.Rows[i]["失效天数"]) - 3) >= DateTime.Now)
                    //        {
                    //            dt.Rows[i]["sk"] = "正常";
                    //            sb.Append("<td style='" + tdStyle + "'>正常</td>");
                    //        }
                    //        else
                    //        {
                    //            if (Convert.ToDateTime(dt.Rows[i]["涂油日期"]).AddDays(Convert.ToInt32(dt.Rows[i]["失效天数"])) >= DateTime.Now)
                    //            {
                    //                sb.Append("<td style='" + tdStyle + "'>有效日不足三天</td>");
                    //                dt.Rows[i]["sk"] = "有效日不足三天";
                    //            }
                    //            else
                    //            {
                    //                sb.Append("<td style='" + tdStyle + "'>已逾期</td>");
                    //                dt.Rows[i]["sk"] = "已逾期";
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        sb.Append("<td style='" + tdStyle + "'>请填写失效日期</td>");
                    //        dt.Rows[i]["sk"] = "请填写失效日期";
                    //    }
                    //}
                    //else
                    //{
                    //    sb.Append("<td style='" + tdStyle + "'>请涂油</td>");
                    //    dt.Rows[i]["sk"] = "请涂油";
                    //}


                    sb.Append("</tr>");
                }

                sb.Append("</table>");

            }
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult APIndex()
        {
            return View();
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
        public virtual ActionResult SysSubmitForm(Base_APQP entity, List<Base_APQPTO> entitySon, string KeyValue)
        {
            try
            {


                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_APQP Oldentity = DataFactory.Database().FindEntity<Base_APQP>(KeyValue);
                    entity.id = KeyValue;

                    IsOk = DataFactory.Database().Update<Base_APQP>(entity);
                    string mssql = string.Format(@"delete from Base_APQPTO where bid='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(mssql);
                    foreach (Base_APQPTO sg in entitySon)
                    {
                        sg.Create();
                        sg.bid = entity.id;
                        sg.id = Guid.NewGuid().ToString();
                        DataFactory.Database().Insert(sg);
                    }
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert<Base_APQP>(entity);
                    foreach (Base_APQPTO sg in entitySon)
                    {
                        sg.Create();
                        sg.bid = entity.id;
                        sg.id = Guid.NewGuid().ToString();
                        DataFactory.Database().Insert(sg);
                    }
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult ApDetail()
        {
            return View();
        }

        public ActionResult APDelete(string KeyValue)
        {
            string sql=string.Format(@"delete from Base_APQP where id='{0}'",KeyValue);
           DataFactory.Database().FindTableBySql(sql);
               return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！："}.ToString());
        }
        public ActionResult APFrom()
        {
            return View();
        }
        public ActionResult SetSgqk(string KeyValue)
        {
            string strJson = "";
            List<Base_APQPTO> lsg = DataFactory.Database().FindList<Base_APQPTO>(" and bid='" + KeyValue + "' ");

            strJson = lsg.ToJson();

            return Content(strJson);
        }

        public ActionResult SysSetForm(string KeyValue)
        {
            Base_APQP entity = DataFactory.Database().FindEntity<Base_APQP>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult APGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.APGetPageList(keywords, ref jqgridparam);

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
    }
}