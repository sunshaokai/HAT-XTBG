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
    /// OA_SendCarOrder[派车单]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.23 13:32</date>
    /// </author>
    /// </summary>
    public class OA_SendCarOrderBll : RepositoryFactory<OA_SendCarOrder>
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

        public DataTable GetPageList(string keyword,ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.*,a.RealName as DriverUserName ,b.RealName as  CreateUserName  ,c.LicensePlateNum ,d.Title     FROM OA_SendCarOrder u
                            left join Base_User as a on a.UserId=u.DriverUserId
                            left join Base_User as b on b.UserId=u.CreateUserId " +
                          " left join OA_AutomobileArchives as c on c.AmaId=u.AmaId " +
                          " left join OA_ApplicationCar as d on d.AcId=u.AcId " +
                            "   WHERE 1=1    ");
            getProjectSqlFilter(ref strSql, ref parameter);

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( u.SendCode like '%" + keyword + "%'  or  a.LicensePlateNum like '%" + keyword + "%'  or  b.RealName  like '%" + keyword + "%'    ) ");
            }


            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
