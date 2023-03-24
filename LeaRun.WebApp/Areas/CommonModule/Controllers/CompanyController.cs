using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// 公司管理控制器
    /// </summary>
    public class CompanyController : PublicController<Base_Company>
    {
        Base_CompanyBll base_companybll = new Base_CompanyBll();
        Base_ProvinceCityBll base_provincecitybll = new Base_ProvinceCityBll();
        private Base_DataDictionaryBll base_datadictionarybll = new Base_DataDictionaryBll();
        Base_DepartmentBll base_departmentbll = new Base_DepartmentBll();
        /// <summary>
        /// 【公司管理】返回树JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            List<Base_Company> list = base_companybll.GetList();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_Company item in list)
            {
                bool hasChildren = false;
                IList childnode = list.FindAll(t => t.ParentId == item.CompanyId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = item.CompanyId;
                tree.text = item.FullName;
                tree.value = item.CompanyId;
                tree.Attribute = "Category";
                tree.AttributeValue = item.Category;
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                tree.parentId = item.ParentId;
                if (item.ParentId == "0")
                {
                    tree.img = "/Content/Images/Icon16/molecule.png";
                }
                else
                {
                    tree.img = "/Content/Images/Icon16/hostname.png";
                }
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 【公司管理】返回公司列表JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeGridListJson()
        {
            List<Base_Company> ListData = base_companybll.GetList();
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": [");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]}");
            return Content(sb.ToString());
        }
        int lft = 1, rgt = 1000000;
        public string TreeGridJson(List<Base_Company> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<Base_Company> ChildNodeList = ListData.FindAll(t => t.ParentId == ParentId);
            if (ChildNodeList.Count > 0) { index++; }
            foreach (Base_Company entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                strJson = strJson.Insert(1, "\"isLeaf\":" + (ListData.Count<Base_Company>(t => t.ParentId == entity.CompanyId) == 0 ? true : false).ToString().ToLower() + ",");
                strJson = strJson.Insert(1, "\"expanded\":true,");
                strJson = strJson.Insert(1, "\"lft\":" + lft++ + ",");
                strJson = strJson.Insert(1, "\"rgt\":" + rgt-- + ",");
                sb.Append(strJson);
                sb.Append(TreeGridJson(ListData, index, entity.CompanyId));
            }
            return sb.ToString().Replace("}{", "},{");
        }
        /// <summary>
        /// 【公司管理】返回列表JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult ListJson(string ParentId)
        {
            List<Base_Company> list = base_companybll.GetList();
            if (!string.IsNullOrEmpty(ParentId))
            {
                list = list.FindAll(t => t.ParentId == ParentId);
            }
            return Content(list.ToJson());
        }
        /// <summary>
        /// 【公司管理】删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteCompany(string KeyValue)
        {
            Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(KeyValue);

            try
            {
                DataTable dtOrganization = base_departmentbll.GetAllOrganionalInfo();
                var Message = "删除失败。";
                int IsOk = 0;
                int DepartmentCount = DataHelper.GetNewDataTable(dtOrganization, "ParentId='" + KeyValue + "'").Rows.Count;
          
             //   int DepartmentCount = Convert.ToInt32(DataFactory.Database().FindCount<Base_Department>("CompanyId", KeyValue));
                if (DepartmentCount == 0)
                {
                    IsOk = repositoryfactory.Repository().Delete(KeyValue);
                    if (IsOk > 0)
                    {

                        string s = base_company.ToString();
                        string s1 = s.Replace("\"\"", "null");
                        string sql = "CompanyId,ParentId,Category,Code,FullName,ShortName,Nature,Manager,Contact,Phone,Fax,Email,ProvinceId,Province,CityId,City,CountyId,County,Address,AccountInfo,Postalcode,Web,Remark,Enabled,SortCode,DeleteMark,IsSystem,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName";
                        XFJLController.recordSql("Base_Company", base_company.CompanyId, base_company.Code, "d", sql, s1, "0", null);

                        Message = "删除成功。";
                    }
                }
                else
                {
                    Message = "公司内有部门或子公司，不能删除。";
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
        /// <summary>
        /// 【公司管理】表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public virtual ActionResult SetCompanyForm(string KeyValue)
        {
            Base_Company entity = repositoryfactory.Repository().FindEntity(KeyValue);
            string strJson = entity.ToJson();
            //自定义
            strJson = strJson.Insert(1, Base_FormAttributeBll.Instance.GetBuildForm(KeyValue));
            return Content(strJson);
        }
        public ActionResult SetCompanyDetail(string KeyValue)
        {
            Base_Company entity = repositoryfactory.Repository().FindEntity(KeyValue);
            ///地区数据
            List<Base_ProvinceCity> provincecityListData = base_provincecitybll.GetList();
            //公司分类
            List<Base_DataDictionaryDetail> CompanyCategorylist = base_datadictionarybll.GetDataDictionaryDetailListByCode("CompanyCategory");
            Base_DataDictionaryDetail tBase_DataDictionaryDetail = CompanyCategorylist.Where(t => t.Code == entity.Category).FirstOrDefault();
            if (tBase_DataDictionaryDetail != null) entity.Category = tBase_DataDictionaryDetail.FullName;
            //公司性质
            //List<Base_DataDictionaryDetail> CompanyNaturelist = base_datadictionarybll.GetDataDictionaryDetailListByCode("CompanyNature");
            //Base_DataDictionaryDetail tCompanyDictionaryDetail = CompanyCategorylist.Where(t => t.Code == entity.Nature).FirstOrDefault();
            //if (tCompanyDictionaryDetail != null) entity.Nature = tBase_DataDictionaryDetail.FullName;

            //所在省
            Base_ProvinceCity tProvince = provincecityListData.Where(t => t.Code == entity.ProvinceId).FirstOrDefault();
            if (tProvince != null) entity.Province = tProvince.FullName;

            //所在市
            Base_ProvinceCity tCity = provincecityListData.Where(t => t.Code == entity.CityId).FirstOrDefault();
            if (tCity != null) entity.City = tCity.FullName;
            //所在县区
            Base_ProvinceCity tCounty = provincecityListData.Where(t => t.Code == entity.CountyId).FirstOrDefault();
            if (tCounty != null) entity.County = tCounty.FullName;
            string strJson = entity.ToJson();
            //自定义
            strJson = strJson.Insert(1, Base_FormAttributeBll.Instance.GetBuildForm(KeyValue));
            return Content(strJson);

        }
        /// <summary>
        /// 【公司管理】提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <param name="BuildFormJson">自定义表单</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public virtual ActionResult SubmitCompanyForm(Base_Company entity, string KeyValue, string BuildFormJson)
        {
            string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_Company Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);

                   //Base_Company base_company = repositoryfactory.Repository().FindEntity(KeyValue);
                    string s = entity.ToString();
                    string s1 = s.Replace("\"\"", "null");
                    string sql = "CompanyId,ParentId,Category,Code,FullName,ShortName,Nature,Manager,Contact,Phone,Fax,Email,ProvinceId,Province,CityId,City,CountyId,County,Address,AccountInfo,Postalcode,Web,Remark,Enabled,SortCode,DeleteMark,IsSystem,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName";
                    XFJLController.recordSql("Base_Company", entity.CompanyId, entity.Code, "u", sql, s1, "0", null);

                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);

                    string s = entity.ToString();
                    string s1 = s.Replace("\"\"", "null");
                    string sql = "CompanyId,ParentId,Category,Code,FullName,ShortName,Nature,Manager,Contact,Phone,Fax,Email,ProvinceId,Province,CityId,City,CountyId,County,Address,AccountInfo,Postalcode,Web,Remark,Enabled,SortCode,DeleteMark,IsSystem,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName";
                    XFJLController.recordSql("Base_Company", entity.CompanyId, entity.Code, "c", sql, s1, "0", isOpenTrans);

                    Base_DataScopePermissionBll.Instance.AddScopeDefault(ModuleId, ManageProvider.Provider.Current().UserId, entity.CompanyId, isOpenTrans);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                Base_FormAttributeBll.Instance.SaveBuildForm(BuildFormJson, entity.CompanyId, ModuleId, isOpenTrans);
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}