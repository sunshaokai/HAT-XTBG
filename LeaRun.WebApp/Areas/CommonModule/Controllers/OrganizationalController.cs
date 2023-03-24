using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    public class OrganizationalController : PublicController<Base_Department>
    {
        Base_DepartmentBll base_departmentbll = new Base_DepartmentBll();
        Base_CompanyBll base_CompanyBll = new Base_CompanyBll();
        /// <summary>
        /// 【机构管理管理】返回表格JONS
        /// </summary>
        /// <param name="CompanyId">公司或部门ID</param>
        /// <returns></returns>
        public ActionResult GridListJson(string CompanyId)
        {
            DataTable ListData = new DataTable();
            ListData.Columns.Add("id", Type.GetType("System.String"));            //主键
            ListData.Columns.Add("code", Type.GetType("System.String"));          //编码
            ListData.Columns.Add("fullname", Type.GetType("System.String"));      //部门
            ListData.Columns.Add("shortname", Type.GetType("System.String"));     //简称
            ListData.Columns.Add("nature", Type.GetType("System.String"));        //性质
            ListData.Columns.Add("manager", Type.GetType("System.String"));       //负责人
            ListData.Columns.Add("phone", Type.GetType("System.String"));         //电话
            ListData.Columns.Add("fax", Type.GetType("System.String"));           //传真
            ListData.Columns.Add("companyid", Type.GetType("System.String"));     //所属公司Id
            ListData.Columns.Add("companyname", Type.GetType("System.String"));   //所属公司
            ListData.Columns.Add("enabled", Type.GetType("System.String"));       //有效
            ListData.Columns.Add("remark", Type.GetType("System.String"));        //说明
            ListData.Columns.Add("SortCode", Type.GetType("System.String"));        //说明
            ListData.Columns.Add("OrganizationalType", Type.GetType("System.String"));        //类别 1公司 2部门


            DataTable dtAllOrganionalInfo = base_departmentbll.GetAllOrganionalInfo();

            DataTable departmentListData = base_departmentbll.GetList(CompanyId);
            foreach (DataRow dr in departmentListData.Rows)
            {
                DataRow newDataRow = ListData.NewRow();
                newDataRow["id"] = dr["departmentid"];
                newDataRow["code"] = dr["code"];
                newDataRow["fullname"] = dr["fullname"];
                newDataRow["shortname"] = dr["shortname"];
                newDataRow["nature"] = dr["nature"];
                newDataRow["manager"] = dr["manager"];
                newDataRow["phone"] = dr["phone"];
                newDataRow["fax"] = dr["fax"];
                newDataRow["companyid"] = dr["companyid"];
                DataRow[] selOrgs = dtAllOrganionalInfo.Select(" DepartmentId ='" + dr["companyid"].ToString() + "' ");
                if (selOrgs.Length > 0)
                    newDataRow["companyname"] = selOrgs[0]["FullName"];

       
                newDataRow["enabled"] = dr["enabled"];
                newDataRow["enabled"] = dr["enabled"];
                newDataRow["remark"] = dr["remark"];
                newDataRow["SortCode"] = dr["SortCode"];
                newDataRow["OrganizationalType"] = "2";
                ListData.Rows.Add(newDataRow);
            }
            DataTable dtList = ListData.Clone();
            dtList.Columns["SortCode"].DataType = typeof(int);
            foreach (DataRow s in ListData.Rows)
            {
                dtList.ImportRow(s);
            }
            dtList.DefaultView.Sort="SortCode";
            dtList = dtList.DefaultView.ToTable();
            ListData.Clear();ListData = dtList;

            DataTable companyListData = base_CompanyBll.GetList(CompanyId);
            foreach (DataRow dr in companyListData.Rows)
            {
                DataRow newDataRow = ListData.NewRow();
                newDataRow["id"] = dr["CompanyId"];
                newDataRow["code"] = dr["code"];
                newDataRow["fullname"] = dr["fullname"];
                newDataRow["shortname"] = dr["shortname"];
                newDataRow["nature"] = dr["Category"];
                newDataRow["manager"] = dr["Contact"];
                newDataRow["phone"] = dr["Phone"];
                newDataRow["fax"] = dr["Fax"];
                newDataRow["companyid"] = dr["companyid"];
                DataRow[] selOrgs = dtAllOrganionalInfo.Select(" DepartmentId ='" + dr["companyid"].ToString() + "' ");
                if (selOrgs.Length>0)
                    newDataRow["companyname"] = selOrgs[0]["FullName"];
                
                 
                newDataRow["enabled"] = dr["Enabled"].ToString();

                newDataRow["remark"] = dr["Remark"].ToString();
                newDataRow["SortCode"] = dr["SortCode"].ToString();
                newDataRow["OrganizationalType"] = "1";
                ListData.Rows.Add(newDataRow);
            }
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }

        /// <summary>
        /// 物业组织架构
        /// </summary>
        /// <returns></returns>
        public ActionResult EMIndex()
        {
            return View();
        }
    }
}
