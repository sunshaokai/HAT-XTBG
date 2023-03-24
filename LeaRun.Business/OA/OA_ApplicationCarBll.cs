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
    /// OA_ApplicationCar[OA_ApplicationCar]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.21 17:13</date>
    /// </author>
    /// </summary>
    public class OA_ApplicationCarBll : RepositoryFactory<OA_ApplicationCar>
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
        public DataTable GetPageList(string keyword, string FlowID, string StartTime, string EndTime, string SelType, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
           
            strSql.Append(@"SELECT u.*,a.FullName as CompanyName ,b.FullName as  DepartmentName,f.wfsta,f.oid,f.flowendnode,f.wfstate,
k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc),c.RealName as createusername FROM OA_ApplicationCar u
left join Base_User c on u.CreateUserId = c.UserId
                            left join Base_Company as a on a.CompanyId=u.CompanyId
                            left join Base_Department as b on b.DepartmentId=u.DepartmentId " +
                            " LEFT JOIN ND" + FlowID + "Rpt f  ON u.acid = f.keyvalue " +
                            "  left join WF_GenerWorkFlow k on f.oid = k.workid  WHERE 1=1  and  u.CreateUserId='" + ManageProvider.Provider.Current().UserId + "' ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND u.CreateDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND u.CreateDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND u.title like '%" + keyword + "%' ");
            }


            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        //GridPageListJsonNoSel

        public DataTable GridPageListJsonNoSel(string keyword,   ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.*,a.FullName as CompanyName ,b.FullName as  DepartmentName ,c.RealName as  createusername    FROM OA_ApplicationCar u
                            left join Base_Company as a on a.CompanyId=u.CompanyId
                            left join Base_Department as b on b.DepartmentId=u.DepartmentId " +
                           "   left join Base_User as c on c.UserId=u.CreateUserId " +
                            "   WHERE 1=1  and u.AcId not in ( select AcId  from OA_SendCarOrder  )    ");
            getProjectSqlFilter(ref strSql, ref parameter);

            //if (!string.IsNullOrEmpty(keyword))
            //{
            //    strSql.Append(@" AND ( u.LicensePlateNum like '%" + keyword + "%' or u.VehicleModel like '%" + keyword + "%' or  u.VehicleColor like '%" + keyword + "%' or  u.SeatNum like '%" + keyword + "%' " +
            //  "  or  u.EngineNum like '%" + keyword + "%' or  u.FrameNum like '%" + keyword + "%'  or  a.FullName like '%" + keyword + "%'  or  b.FullName  like '%" + keyword + "%'    ) ");
            //}


            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}
