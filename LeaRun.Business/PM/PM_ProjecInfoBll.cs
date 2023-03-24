//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;


namespace LeaRun.Business
{
    /// <summary>
    /// 项目信息表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.01.30 14:15</date>
    /// </author>
    /// </summary>
    public class PM_ProjecInfoBll : RepositoryFactory<PM_ProjecInfo>
    {
        /// <summary>
        /// 获取项目表PM_ProjecInfo过滤where条件
        /// </summary>
        /// <returns></returns>
        public void getProjectSqlFilter(ref StringBuilder strSql, ref List<DbParameter> parameter)
        {
            if (ConfigHelper.AppSettings("DepartmentSelect") == "1")
            {
                string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
                string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
                string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));
                //StringBuilder strSql = new StringBuilder();
                if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
                {

                    if (SelectedType == "Company")
                    {
                        StringBuilder strSqlCompany = new StringBuilder();
                        Base_CompanyBll combll = new Base_CompanyBll();
                        string whereCompanyId = combll.GetChildrenList(SelectedId);
                        strSql.Append(@" and CompanyId in( " + whereCompanyId + " )");
                    }
                    else if (SelectedType == "Department")
                    {
                        strSql.Append(@" and DepartmentId=@prjDepartmentId");
                        parameter.Add(DbFactory.CreateDbParameter("@prjDepartmentId", SelectedId));
                    }

                }
            }
            //关联数据权限
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
                RepositoryFactory<Base_Module> repositoryfactory = new RepositoryFactory<Base_Module>();
                Base_Module Moduleentity = repositoryfactory.Repository().FindEntity(ModuleId);
                if (Moduleentity.DataScope == 1)
                {
                    strSql.Append(" AND ( ptid IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE ModuleId = @ModuleId and  ");
                    strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                    strSql.Append(" ) )");
                    parameter.Add(DbFactory.CreateDbParameter("@ModuleId", ModuleId));
                }


            }

        }
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            //ptid ,			    --主键
            //                                    pname ,				--项目名称
            //                                    pcategory ,			--工程类别
            //                                    parea ,				--建筑面积
            //                                    pcost,                --工程造价
            //                                    pmanager ,			--项目经理
            //                                    planbegintime ,		--计划开工时间
            //                                    planendtime ,		--计划竣工时间
            //                                    plocation, 			--工程地点
            //                                    createdate,          --创建日期
            //                                    DepartmentId         --部门ID
            strSql.Append(@" SELECT *   
                                      FROM      PM_ProjecInfo  WHERE 1=1 ");


            getProjectSqlFilter(ref strSql, ref parameter);
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (pname LIKE @keyword
                                    OR pcategory LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 项目信息下拉选择列表
        /// <author>
        ///		<name>she</name>
        ///		<date>2015.01.30 14:15</date>
        /// </author>
        /// </summary>
        public DataTable GetProjectList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@" SELECT    *                                            
                               FROM    PM_ProjecInfo 
                              WHERE    1=1 ");
            List<DbParameter> parameter = new List<DbParameter>();
            getProjectSqlFilter(ref strSql, ref parameter);
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }

        //public DataTable GetjdwdList()
        //{
        //    StringBuilder strSql = new StringBuilder();
        //    List<DbParameter> parameter = new List<DbParameter>();
        //    strSql.Append(@"SELECT  * FROM PM_ProjecInfo where 1=1 ");   
        //    getProjectSqlFilter(ref strSql, ref parameter);
        //    return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        //}
    }
}
