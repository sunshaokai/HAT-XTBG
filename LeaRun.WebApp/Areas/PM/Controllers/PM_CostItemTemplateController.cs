using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using LeaRun.DataAccess;
using LeaRun.Repository;
using System.Data.Common;



namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 成本科目模板管理表控制器
    /// </summary>
    public class PM_CostItemTemplateController : PublicController<PM_CostItemTemplate>
    {
        PM_CostItemTemplate_dBll pm_planreportbll = new PM_CostItemTemplate_dBll();
        public ActionResult GetCostItemTemplateList(string citid, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = pm_planreportbll.GetCostItemTemplateList(citid);                
                var JsonData = new
                {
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

        public ActionResult TreeGridListJson(string id)
        {
            List<PM_CostItemTemplate_d> ListData = pm_planreportbll.GetList(id);
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": [");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]}");
            return Content(sb.ToString());
        }
        //int lft = 1, rgt = 1000000;
        private string TreeGridJson(List<PM_CostItemTemplate_d> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            //List<PM_CostItemTemplate_d> ChildNodeList = ListData.FindAll(t => t.citcode.Contains(t.citcode + "."));
            //if (ChildNodeList.Count > 0) { index++; }
            foreach (PM_CostItemTemplate_d entity in ListData)
            {
                
                entity.level = entity.citcode.Split('.').Length - 1;//.Contains(entity.citcode + ".")
                entity.isLeaf = ListData.Count<PM_CostItemTemplate_d>(t => t.citcode.StartsWith(entity.citcode + ".")) == 0 ? true : false;
                
                if (entity.level>0)
                {
                    string parentcode = entity.citcode.Substring(0, entity.citcode.LastIndexOf("."));
                    entity.parentid=ListData.Find(t => t.citcode == parentcode).did;

                }
                else
                {
                    entity.parentid = "";
                }
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"expanded\":true,");                
                sb.Append(strJson);
                //sb.Append(TreeGridJson(entity, index, entity.did));
            }
            return sb.ToString().Replace("}{", "},{");
        }

        public virtual ActionResult Form1()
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
        public override ActionResult SubmitForm(PM_CostItemTemplate entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_CostItemTemplate Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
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
                string JsonMessage = "{ \"Success\" : true, \"Code\" : " + IsOk.ToString() + ", \"Message\" : \"" + Message + "\", \"OtherInfo\" : \"" + entity.citid + "\" }";
                return Content(JsonMessage);
                //return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message, OtherInfo = entity.citid }.ToString()); 
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        
        public ActionResult ExcelImportDialog(string KeyValue)
        {
            string moduleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
            //模板主表
            Base_ExcelImport base_excellimport = DataFactory.Database().FindEntity<Base_ExcelImport>("ModuleId", moduleId);
            if (base_excellimport.ModuleId != null)
            {
                ViewBag.ModuleId = moduleId;
                ViewBag.ImportFileName = base_excellimport.ImportFileName;
                ViewBag.ImportName = base_excellimport.ImportName;
                ViewBag.ImportId = base_excellimport.ImportId;
                ViewBag.KeyValue = KeyValue;
            }
            else
            {
                ViewBag.ModuleId = "0";
            }
            return View();
        }


        #region 导入
        /// <summary>
        /// 导入Excell数据
        /// </summary>
        /// <returns></returns>
        public ActionResult ImportExel()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            string citid = Request["citid"];//表名
            try
            {
                string moduleId = Request["moduleId"];//表名
                //citid = Request["citid"];//表名
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (IsXls != ".xls" && IsXls != ".xlsx")
                {
                    IsOk = 0;
                }
                else
                {

                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.IndexOf(".xlsx") > 0)
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    DataTable dt = ImportExcel.ExcelToDataTable(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    IsOk = pm_planreportbll.ImportExcel(moduleId, dt, out Result, ref citid);
                }

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                parentkey = citid
            };
            return Content(JsonData.ToJson());
        }
        #endregion

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public override ActionResult Delete(string KeyValue, string ParentId, string DeleteMark)
        {
            var Message = "删除失败。";
            int IsOk = 0;
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {                
                IsOk = database.Delete("PM_CostItemTemplate_d", "citid", KeyValue, isOpenTrans);
                IsOk = database.Delete("PM_CostItemTemplate", "citid", KeyValue, isOpenTrans);
                
                if (IsOk > 0)
                {
                    database.Commit();
                    Message = "删除成功。";
                }
                else
                {
                    database.Rollback();
                }
                WriteLog(IsOk, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                WriteLog(-1, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

    }
}