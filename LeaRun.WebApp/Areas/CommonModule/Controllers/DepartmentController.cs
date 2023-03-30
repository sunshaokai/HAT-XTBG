using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// 部门管理控制器
    /// </summary>
    public class DepartmentController : PublicController<Base_Department>
    {
        Base_DepartmentBll base_departmentbll = new Base_DepartmentBll();
        /// <summary>
        /// 【部门管理】返回 公司、部门 树JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            DataTable DataList = base_departmentbll.GetTree();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                // 手动加上根节点id（如果DataList中不包含根节点id）
                int addCompanyId = 1;
                foreach (DataRow row in DataList.Rows)
                {
                    if (row["parentid"].ToString() == "0")
                    {
                        addCompanyId = 0;
                        break;
                    }
                }
                if (addCompanyId == 1)
                {
                    DataTable dt = DataFactory.Database().FindTableBySql(@"select CompanyId,CompanyId AS DepartmentId,Code,FullName,ParentId,SortCode,'Company' AS Sort from Base_Company where ParentId='0'");
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = DataList.NewRow();
                        row["companyid"] = dt.Rows[0]["companyid"].ToString();
                        row["departmentid"] = dt.Rows[0]["departmentid"].ToString();
                        row["code"] = dt.Rows[0]["code"].ToString();
                        row["fullname"] = dt.Rows[0]["fullname"].ToString();
                        row["parentid"] = dt.Rows[0]["parentid"].ToString();
                        row["sortcode"] = dt.Rows[0]["sortcode"].ToString();
                        row["sort"] = dt.Rows[0]["sort"].ToString();
                        DataList.Rows.Add(row);
                    }
                }
                //

                foreach (DataRow row in DataList.Rows)
                {
                    string DepartmentId = row["departmentid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + DepartmentId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = DepartmentId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.AttributeA = "CompanyId";
                    tree.AttributeValueA = row["companyid"].ToString();
                    if (row["sort"].ToString() == "Company")
                    {
                        tree.isexpand = true;
                    }
                    else
                    {
                        tree.isexpand = false;
                    }
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.OrganizationalType = "0";
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.OrganizationalType = "1";
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.OrganizationalType = "2";
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }

        /// <summary>
        /// 【部门管理】返回 公司、部门 树JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult EMTreeJson()
        {
            DataTable DataList = base_departmentbll.EMGetTree();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                // 手动加上根节点id（如果DataList中不包含根节点id）
                int addCompanyId = 1;
                foreach (DataRow row in DataList.Rows)
                {
                    if (row["parentid"].ToString() == "0")
                    {
                        addCompanyId = 0;
                        break;
                    }
                }
                if (addCompanyId == 1)
                {
                    DataTable dt = DataFactory.Database().FindTableBySql(@"select CompanyId,CompanyId AS DepartmentId,Code,FullName,ParentId,SortCode,'Company' AS Sort from Base_Company where ParentId='0'");
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = DataList.NewRow();
                        row["companyid"] = dt.Rows[0]["companyid"].ToString();
                        row["departmentid"] = dt.Rows[0]["departmentid"].ToString();
                        row["code"] = dt.Rows[0]["code"].ToString();
                        row["fullname"] = dt.Rows[0]["fullname"].ToString();
                        row["parentid"] = dt.Rows[0]["parentid"].ToString();
                        row["sortcode"] = dt.Rows[0]["sortcode"].ToString();
                        row["sort"] = dt.Rows[0]["sort"].ToString();
                        DataList.Rows.Add(row);
                    }
                }
                //

                foreach (DataRow row in DataList.Rows)
                {
                    string DepartmentId = row["departmentid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + DepartmentId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = DepartmentId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.AttributeA = "CompanyId";
                    tree.AttributeValueA = row["companyid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.OrganizationalType = "0";
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.OrganizationalType = "1";
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.OrganizationalType = "2";
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }

        /// <summary>
        /// 【部门管理】返回 公司、部门 树JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult AllTreeJson()
        {
            DataTable dt = base_departmentbll.GetAllOrganionalInfo();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow row in dt.Rows)
                {
                    string DepartmentId = row["departmentid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(dt, "parentid='" + DepartmentId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = DepartmentId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.AttributeA = "CompanyId";
                    tree.AttributeValueA = row["companyid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.OrganizationalType = "0";
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.OrganizationalType = "1";
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.OrganizationalType = "2";
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }


        /// <summary>
        /// 查看自己部门的人员数据
        /// </summary>
        /// <returns></returns>
        public ActionResult AllTreeJsonDepartment()
        {
            DataTable dt = base_departmentbll.GetAllOrganionalInfoDepartment();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow row in dt.Rows)
                {
                    string DepartmentId = row["departmentid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(dt, "parentid='" + DepartmentId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = DepartmentId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.AttributeA = "CompanyId";
                    tree.AttributeValueA = row["companyid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.OrganizationalType = "0";
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.OrganizationalType = "1";
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.OrganizationalType = "2";
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }

        /// <summary>
        /// 【部门管理】返回表格JONS
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <returns></returns>
        public ActionResult GridListJson(string CompanyId)
        {
            DataTable ListData = base_departmentbll.GetList(CompanyId);
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }
        /// <summary>
        /// 【部门管理】根据公司id获取部门列表返回树JONS
        /// </summary>
        /// <param name="CompanyId">公司Id</param>
        /// <returns></returns>
        public ActionResult DepartmentTreeJson(string CompanyId)
        {
            DataTable ListData = base_departmentbll.GetList(CompanyId);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            foreach (DataRow item in ListData.Rows)
            {
                sb.Append("{");
                sb.Append("\"id\":\"" + item["departmentid"] + "\",");
                sb.Append("\"text\":\"" + item["fullname"] + "\",");
                sb.Append("\"value\":\"" + item["departmentid"] + "\",");
                sb.Append("\"img\":\"/Content/Images/Icon16/chart_organisation.png\",");
                sb.Append("\"isexpand\":true,");
                sb.Append("\"hasChildren\":false");
                sb.Append("},");
            }
            sb = sb.Remove(sb.Length - 1, 1);
            sb.Append("]");
            return Content(sb.ToString());
        }
        /// <summary>
        /// 【部门管理】返回列表JONS
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <returns></returns>
        public ActionResult ListJson(string CompanyId)
        {
            DataTable ListData = base_departmentbll.GetList(CompanyId);
            return Content(ListData.ToJson());
        }
        /// <summary>
        /// 【部门管理】删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteDepartment(string KeyValue)
        {
            Base_Department base_department = DataFactory.Database().FindEntity<Base_Department>(KeyValue);

            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                bool CheckValue = true;

                //检查一下子部门和子公司
                DataTable dtOrganization = base_departmentbll.GetAllOrganionalInfo();
               
                int DepartmentCount = DataHelper.GetNewDataTable(dtOrganization, "ParentId='" + KeyValue + "'").Rows.Count;
                if (DepartmentCount > 0)
                {
                    Message = "部门内有子部门或子公司，不能删除。";
                    CheckValue = false;
                }
                if (CheckValue)
                {
                    //检查部门下边是否有人员
                    int UserCount = DataFactory.Database().FindCount<Base_User>("DepartmentId", KeyValue);
                    if (UserCount > 0)
                    {
                        Message = "部门内有用户，不能删除。";
                        CheckValue = false;
                    }
                }
                if (CheckValue)
                {
                    IsOk = repositoryfactory.Repository().Delete(KeyValue);
                    if (IsOk > 0)
                    {
                        string s = base_department.ToString();
                        string s1 = s.Replace("\"\"", "null");
                        //string sql = "DepartmentId,CompanyId,ParentId,Code,FullName,ShortName,Nature,Manager,Phone,Fax,Email,Remark,Enabled,SortCode,DeleteMark,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName";
                        //XFJLController.recordSql("Base_Department", base_department.DepartmentId, base_department.CompanyId, "d", sql, s1, "0",null);

                        Message = "删除成功。";
                    }
                }
                WriteLog(IsOk, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



        public virtual ActionResult SubmitFormNew(Base_Department entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_Department Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);

      //              Base_Department base_company = repositoryfactory.Repository().FindEntity(KeyValue);
                    string s = entity.ToString();
                    string s1 = s.Replace("\"\"", "null");
                    //string sql = "DepartmentId,CompanyId,ParentId,Code,FullName,ShortName,Nature,Manager,Phone,Fax,Email,Remark,Enabled,SortCode,DeleteMark,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName";
                    //XFJLController.recordSql("Base_Department", entity.DepartmentId, entity.CompanyId, "u", sql, s1, "0",null);

                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();

                    string s = entity.ToString();
                    string s1 = s.Replace("\"\"", "null");
                    //string sql = "DepartmentId,CompanyId,ParentId,Code,FullName,ShortName,Nature,Manager,Phone,Fax,Email,Remark,Enabled,SortCode,DeleteMark,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName";
                    //XFJLController.recordSql("Base_Department", entity.DepartmentId, entity.CompanyId, "c", sql, s1, "0",null);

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






        
    }
}