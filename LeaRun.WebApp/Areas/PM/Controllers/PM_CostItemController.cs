using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Common;
using LeaRun.DataAccess;
using LeaRun.Repository;
using System.Text;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 项目成本科目设置控制器
    /// </summary>
    public class PM_CostItemController : PublicController<PM_CostItem>
    {
        
        /// <summary>
        /// 选择模版界面视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public virtual ActionResult ImportSelect()
        {
            return View();
        }
        /// <summary>
        /// 导入模板
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult ImportSave(string citid, string ptid)
        {
            var Message = "引入失败。";
            int IsOk = 0;
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {               

                PM_CostItem cc = new PM_CostItem();
                cc.Create();
                StringBuilder strSql = new StringBuilder();
                List<DbParameter> parameter = new List<DbParameter>();
                strSql.Append(@"delete from PM_CostItem where ptid = @ptid; ");
                strSql.Append(@"insert into PM_CostItem(piid,ptid,picode,piname,remark,parentid,orderid,CreateDate,CreateUserId,CreateUserName,pibudget,templateid) 
                                     select newid(),@ptid,citcode,citname,comments,parentid ,orderid,@CreateDate,@CreateUserId,@CreateUserName,0,@citid
                                       from PM_CostItemTemplate_d 
                                      where PM_CostItemTemplate_d.citid = @citid");


                parameter.Add(DbFactory.CreateDbParameter("@citid", citid));
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
                parameter.Add(DbFactory.CreateDbParameter("@CreateDate", cc.CreateDate));
                parameter.Add(DbFactory.CreateDbParameter("@CreateUserId", cc.CreateUserId));
                parameter.Add(DbFactory.CreateDbParameter("@CreateUserName", cc.CreateUserName));

                IsOk = database.ExecuteBySql(strSql, parameter.ToArray(), isOpenTrans);

                if (IsOk > 0)
                {
                    database.Commit();
                    Message = "引入成功。";
                }
                else
                {
                    database.Rollback();
                }
                WriteLog(IsOk, citid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                WriteLog(-1, citid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult ProjectListJson()
        {
            PM_ProjecInfoBll pm_projecInfobll = new PM_ProjecInfoBll();
            DataTable ListData = pm_projecInfobll.GetProjectList();
            return Content(ListData.ToJson());
        }


         public ActionResult TreeGridListJson(string id)
        {
            PM_CostItemBll pm_cibll = new PM_CostItemBll();
            List<PM_CostItem> ListData = pm_cibll.GetList(id);
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": [");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]}");
            return Content(sb.ToString());
        }
        //int lft = 1, rgt = 1000000;
        private string TreeGridJson(List<PM_CostItem> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            //List<PM_CostItemTemplate_d> ChildNodeList = ListData.FindAll(t => t.citcode.Contains(t.citcode + "."));
            //if (ChildNodeList.Count > 0) { index++; }
            foreach (PM_CostItem entity in ListData)
            {
                
                entity.level = entity.picode.Split('.').Length - 1;
                entity.isLeaf = ListData.Count<PM_CostItem>(t => t.picode.StartsWith(entity.picode + ".")) == 0 ? true : false;
                
                if (entity.level > 0)
                {
                    string parentcode = entity.picode.Substring(0, entity.picode.LastIndexOf("."));
                    entity.parentid = ListData.Find(t => t.picode == parentcode).piid;

                }
                else
                {
                    entity.parentid = "";
                }
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"expanded\":true,");                
                strJson = strJson.Insert(1, "\"kmname\":\"" + entity.piname + "\",");
                sb.Append(strJson);
                //sb.Append(TreeGridJson(entity, index, entity.did));
            }
            return sb.ToString().Replace("}{", "},{");
        }

         /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public  ActionResult BudgetIndex()
        {
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult BudgetList(string ptid)
        {
            ViewBag.ptid = ptid;
            return View();
            
        }
        /// <summary>
        /// 批量提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SaveBudget(string BuildFormJson)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                string Message = "保存成功";                
                List<PM_CostItem> atdList = BuildFormJson.JonsToList<PM_CostItem>();
                
                foreach (PM_CostItem row in atdList)
                {
                   
                    row.Modify(row.piid);                    
                    int ret = database.Update(row, isOpenTrans);
                    if (ret<0)
                    {
                        database.Rollback();
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "保存失败!"  }.ToString());
                    }
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

    }
}