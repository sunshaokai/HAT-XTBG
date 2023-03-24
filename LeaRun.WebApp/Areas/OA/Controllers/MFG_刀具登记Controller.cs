using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using Newtonsoft.Json.Linq;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_FirstSubject[OA_FirstSubject]控制器
    /// </summary>
    public class MFG_刀具登记Controller : PublicController<MFG_刀具登记>
    {
        MFG_刀具登记Bll bll = new MFG_刀具登记Bll();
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

        public ActionResult GridPageListJsonTo(string keywords)
        {
            string sql = string.Format(@"	select * from  MFG_刀具管理 where bid='{0}' order by  登记日期 desc", keywords);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();

            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    row = new JObject();
                    row.Add("id", dt.Rows[i]["id"].ToString());
                    row.Add("bid", dt.Rows[i]["bid"].ToString());
                    row.Add("类别", dt.Rows[i]["类别"].ToString());
                    row.Add("刀具编号", dt.Rows[i]["刀具编号"].ToString());
                    row.Add("刀具名称", dt.Rows[i]["刀具名称"].ToString());
                    row.Add("登记日期", dt.Rows[i]["登记日期"].ToString());
                    row.Add("登记人", dt.Rows[i]["登记人"].ToString());
                    row.Add("状态", dt.Rows[i]["状态"].ToString());
                    jsonObject.rows.Add(row);
                }
                return Content(jsonObject.ToString());
            }
            return null;

        }
        public ActionResult AddDJ()
        {
            return View();
        }
        public  ActionResult SetFormTo(string KeyValue)
        {

            MFG_刀具管理 entity = DataFactory.Database().FindEntity<MFG_刀具管理>(KeyValue);
            return Content(entity.ToJson());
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
        public virtual ActionResult SubmitFormTo(MFG_刀具管理 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    MFG_刀具管理 Oldentity = DataFactory.Database().FindEntity<MFG_刀具管理>(KeyValue);//获取没更新之前实体对象
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.bid = KeyValue;
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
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
        public virtual ActionResult SubmitFormToo(MFG_刀具管理 entity, string KeyValue)
        {
            try
            {
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string sql = string.Format(@"update  MFG_刀具管理 set 刀具名称='{0}',刀具编号='{1}',状态='{2}',登记人='{3}',登记日期='{4}' where id='{5}'",
                        entity.刀具名称,entity.刀具编号,entity.状态,entity.登记人,entity.登记日期, KeyValue);
                    DataFactory.Database().FindTableBySql(sql);
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "编辑成功!" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult UpdaForm()
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public  ActionResult SubmitFormS(MFG_刀具登记 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    MFG_刀具登记 Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    entity.id = KeyValue;
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id= Guid.NewGuid().ToString();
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


        public ActionResult DeleDJ(string KeyValue)
        {
            //string sql = string.Format(@"delete from MFG_刀具管理 where id='{0}'",KeyValue);
            //DataFactory.Database().FindTableBySql(sql);
            //return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：已删除!"  }.ToString());
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;

                //直接删除
                IsOk = DataFactory.Database().Delete<MFG_刀具管理>(array);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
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

        public ActionResult SHowBh(string KeyValue)
        {
            string sql = string.Format(@" select CellName from [10.2.50.27].myoa.[dbo].T_Crib_Cell where ID=(select CellId from [10.2.50.27].myoa.[dbo].T_Crib_Tool where ToolCode='{0}' )", KeyValue);
            DataTable dt= DataFactory.Database().FindTableBySql(sql);
            string name = "N/A";
            if (dt.Rows.Count>0)
            {
                name = dt.Rows[0]["CellName"].ToString();
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = name }.ToString());
        }
        public ActionResult JJIndex()
        {
            return View();
        }
        public ActionResult JJPageListJson(string keywords,string kewoly, JqGridParam jqgridparam)
        {
            try
            {
                if (keywords=="检具")
                {
                    keywords = "5";
                }
                if (keywords == "工装")
                {
                    keywords = "2";
                }
                if (keywords == "刀具")
                {
                    keywords = "3";
                }
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.JJGetPageList(keywords, kewoly, ref jqgridparam);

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