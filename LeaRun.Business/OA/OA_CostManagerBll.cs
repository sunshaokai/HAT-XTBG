//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_CostManager[费用管理]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.23 15:19</date>
    /// </author>
    /// </summary>
    public class OA_CostManagerBll : RepositoryFactory<OA_CostManager>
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


        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string FlowID, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
           
            strSql.Append(@"select a.*,car.LicensePlateNum as cph,b.FullName as CostNameNew,d.FullName as CompanyName ,e.FullName as  DepartmentName ,f.wfsta,f.oid,f.flowendnode,f.wfstate
,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from [dbo].[OA_CostManager]  a
  left join OA_AutomobileArchives car on a.LicensePlateNum = car.AmaId                            
left join Base_DataDictionaryDetail b on a.CostName=b.Code 
                            left join    Base_User c on a.CreateUserId = c.Code
							left join Base_Company as d on c.CompanyId=d.CompanyId
                            left join Base_Department as e on c.DepartmentId=e.DepartmentId" +
                            " LEFT JOIN ND" + FlowID + "Rpt f  ON a.CostId = f.keyvalue " +
                            "   left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1  and  a.CreateUserId='" + ManageProvider.Provider.Current().UserId + "' ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND PayDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND PayDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (car.LicensePlateNum LIKE @keyword
                                    OR CostName LIKE @keyword
                                    OR a.PayAmount LIKE @keyword
                                    OR ReceiveDepart LIKE @keyword
                                    OR PlayPerson LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            //getProjectSqlFilter(ref strSql, ref parameter);

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageListSelect(string fymc, string userid, string FlowID, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,car.LicensePlateNum as cph,b.FullName as CostNameNew,d.FullName as CompanyName ,e.FullName as  DepartmentName ,f.wfsta,f.oid,f.flowendnode,f.wfstate
,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID from [dbo].[OA_CostManager]  a
  left join OA_AutomobileArchives car on a.LicensePlateNum = car.AmaId                            
left join Base_DataDictionaryDetail b on a.CostName=b.Code 
                            left join    Base_User c on a.CreateUserId = c.Code
							left join Base_Company as d on c.CompanyId=d.CompanyId
                            left join Base_Department as e on c.DepartmentId=e.DepartmentId" +
                            " LEFT JOIN ND" + FlowID + "Rpt f  ON a.CostId = f.keyvalue " +
                            "   left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1 ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND PayDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND PayDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(userid))
            {
                strSql.Append(@" AND a.CreateUserId = @userid ");
                parameter.Add(DbFactory.CreateDbParameter("@userid", userid));
            }
            if (!string.IsNullOrEmpty(fymc))
            {
                strSql.Append(@" AND b.Code = @fymc ");
                parameter.Add(DbFactory.CreateDbParameter("@fymc", fymc));
            }
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public DataTable GetTotalData(string FlowID, string StartTime, string EndTime, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.AmaId,a.licenseplatenum,a.VehicleBrand,a.VehicleColor,a.VehicleModel,sum(isnull(b.PayAmount,0)) as fy from OA_AutomobileArchives a
left join OA_CostManager b on a.AmaId=b.LicensePlateNum" +
                            " LEFT JOIN ND" + FlowID + "Rpt f  ON b.CostId = f.keyvalue WHERE f.wfsta=1");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND PayDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND PayDate<= '" + EndTime + "'");
            }
           
            strSql.Append(@" group by a.AmaId,a.licenseplatenum,a.VehicleBrand,a.VehicleColor,a.VehicleModel");
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}