using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Text;
using System.Data;
using LongbooGantt.handler;
using LeaRun.Repository;

using LeaRun.DataAccess;
using System.Data.Common;
using Newtonsoft.Json.Linq;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// PM_PlanTemplete[计划模板]控制器
    /// </summary>
    public class PM_PlanTempleteController : PublicController<PM_PlanTemplete>
    {
        PM_PlanTempleteBll PlanTempleteBll = new PM_PlanTempleteBll();
        /// <summary>
        /// 计划模板明细表单
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult TaskForm()
        {
            return View();
        }


        /// <summary>
        /// 计划模板明细列表
        /// </summary>
        /// <param name="id">计划模板id</param>
        /// <returns></returns>
        public ActionResult TreeGridListJson(string id)
        {
            DataTable ListData = PlanTempleteBll.GetList(id);
            //StringBuilder sb = new StringBuilder();
            //sb.Append("{ \"rows\": [");
            //sb.Append(TreeGridJson(ListData, -1));
            //sb.Append("]}");
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }

        private string TreeGridJson(List<PM_PlanTempleteDetail> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<PM_PlanTempleteDetail> ChildNodeList = ListData.FindAll(t => t.parent_id == Convert.ToInt32(ParentId));
            if (ChildNodeList.Count > 0) { index++; }
            foreach (PM_PlanTempleteDetail entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                bool isLeaf = ListData.Count<PM_PlanTempleteDetail>(t => t.parent_id == Convert.ToInt32(entity.id)) == 0 ? true : false;
                strJson = strJson.Insert(1, "\"isLeaf\":" + isLeaf.ToString().ToLower() + ",");
                strJson = strJson.Insert(1, "\"expanded\":true,");
                sb.Append(strJson);
                sb.Append(TreeGridJson(ListData, index, entity.id.ToString()));
            }
            return sb.ToString().Replace("}{", "},{");
        }
        /// <summary>
        /// 读取mpp文件
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        //public ActionResult readMppJson(string url, string ptid)
        //{
        //    string prjFileName = Server.MapPath(url);
        //    MppHandle mpp = new MppHandle();
        //    DataTable dt = mpp.ReadMPPToDataTable(prjFileName);
        //    var JsonData = new
        //    {
        //        rows = dt,
        //    };
        //    dt.Columns.Add("ptid", typeof(string), "'" + ptid + "'");
        //    PlanTempleteBll.SaveTaskTemplate(dt, ptid);
        //    return Content(JsonData.ToJson());
        //}
        public override ActionResult SubmitForm(PM_PlanTemplete entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_PlanTemplete Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);

                    //新建模板，导入，保存。必须在此更新 PM_PlanTempleteDetail 表中 ptid 字段。
                    IDatabase database = DataFactory.Database();
                    DbTransaction isOpenTrans = database.BeginTrans();
                    StringBuilder strSql = new StringBuilder();
                    strSql.Append(@"update PM_PlanTempleteDetail set ptid='" + entity.ptid + "' where ptid=''");
                    database.ExecuteBySql(strSql, isOpenTrans);
                    database.Commit();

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
        /// 新建模板导入后，模态框不选择保存，则删除 PM_PlanTempleteDetail 表中 所有 ptid=''行
        /// </summary>
        /// <returns></returns>
        public ActionResult DeleteTempleteDetail()
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                strSql.Append(@"delete from PM_PlanTempleteDetail where ptid=''");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "操作成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult Uploadify()
        {

            return View();
        }

        /// <summary>
        /// 判断是否为末级子节点
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GetDropItem(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            try
            {
                /*
                DataTable dt = database.FindTableBySql("select * from PM_PlanTempleteDetail where guid='" + KeyValue + "'");
                if (dt.Rows.Count > 0)
                {
                    if(dt.Rows[0]["wbs"].ToString() == "0")
                    {
                        return Content("false");
                    }
                    else
                    {
                        string str = dt.Rows[0]["wbs"].ToString() + ".1";
                        DataTable dt1 = database.FindTableBySql("select * from PM_PlanTempleteDetail where wbs='" + str + "' and ptid='" + dt.Rows[0]["ptid"].ToString() + "'");
                        if (dt1.Rows.Count > 0)
                        {
                            return Content("false");
                        }
                        else
                        {
                            return Content("true");
                        }
                    }
                }
                return Content("false");
                */
                DataTable dt = database.FindTableBySql("select * from PM_PlanTempleteDetail where guid='" + KeyValue + "'");
                if (dt.Rows.Count > 0)
                {
                    if ((bool)dt.Rows[0]["isLeaf"] == true)
                    {
                        return Content("true");
                    }
                }
                return Content("false");
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }


        /// <summary>
        /// 任务表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetTaskForm(string KeyValue)
        {
            //IDatabase database = DataFactory.Database();
            //PM_PlanTempleteDetail entity=database.FindEntity<PM_PlanTempleteDetail>(KeyValue);
            return Content(DataFactory.Database().FindEntity<PM_PlanTempleteDetail>(KeyValue).ToJson());
        }

        /// <summary>
        /// 提交任务表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitTaskForm(PM_PlanTempleteDetail entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_PlanTempleteDetail Oldentity = DataFactory.Database().FindEntity<PM_PlanTempleteDetail>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                    Base_SysLogBll.Instance.WriteLog(Oldentity, entity, OperationType.Update, IsOk.ToString(), Message);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SysLogBll.Instance.WriteLog(null, entity, OperationType.Update, "-1", "操作失败：" + ex.Message);
                }
                else
                {
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, "-1", "操作失败：" + ex.Message);
                }
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



    }
}