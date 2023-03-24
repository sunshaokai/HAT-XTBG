//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_AutomobileArchives[OA_AutomobileArchives]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.21 10:08</date>
    /// </author>
    /// </summary>
    public class OA_AutomobileArchivesBll : RepositoryFactory<OA_AutomobileArchives>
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


        //GetPageList
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.*,a.FullName as CompanyName ,b.FullName as  DepartmentName FROM OA_AutomobileArchives u
                            left join Base_Company as a on a.CompanyId=u.CompanyId
                            left join Base_Department as b on b.DepartmentId=u.DepartmentId
                             WHERE 1=1  ");
            //getProjectSqlFilter(ref strSql, ref parameter);
            
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( u.LicensePlateNum like '%" + keyword + "%' or u.VehicleModel like '%" + keyword + "%' or  u.VehicleColor like '%" + keyword + "%' or  u.SeatNum like '%" + keyword + "%' "+
              "  or  u.EngineNum like '%" + keyword + "%' or  u.FrameNum like '%" + keyword + "%'  or  a.FullName like '%" + keyword + "%'  or  b.FullName  like '%" + keyword + "%'    ) ");
            }


            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}