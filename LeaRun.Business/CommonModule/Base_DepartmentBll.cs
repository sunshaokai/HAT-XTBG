//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2014
// Software Developers @ Learun 2014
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
    /// 部门管理
    /// <author>
    ///		<name>she</name>
    ///		<date>2014.08.07 12:34</date>
    /// </author>
    /// </summary>
    public class Base_DepartmentBll : RepositoryFactory<Base_Department>
    {
        /// <summary>
        /// 获取 公司、部门 列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetTree()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    CompanyId,				
												CompanyId AS DepartmentId ,
                                                Code ,					
                                                FullName ,				
                                                ParentId ,				
                                                SortCode,				
                                                'Company' AS Sort,
                                                enabled			
                                      FROM      Base_Company 			
                                      UNION
                                      SELECT    CompanyId,				
												DepartmentId,			
                                                Code ,					
                                                FullName ,				
                                                CompanyId AS ParentId ,	
                                                SortCode,				
                                                'Department' AS Sort,
                                                enabled		
                                      FROM      Base_Department			
                                    ) T WHERE 1=1 and Enabled='1' ");
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                //strSql.Append(" AND ( DepartmentId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                //strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                //strSql.Append(" ) )");
            }
            strSql.Append(" ORDER BY SortCode ASC");
            return Repository().FindTableBySql(strSql.ToString());
        }


        /// <summary>
        /// 获取 公司、部门 列表
        /// </summary>
        /// <returns></returns>
        public DataTable EMGetTree()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    CompanyId,				
												CompanyId AS DepartmentId ,
                                                Code ,					
                                                FullName ,				
                                                ParentId ,				
                                                SortCode,				
                                                'Company' AS Sort		
                                      FROM      Base_Company WHERE IsSystem = 1			
                                      UNION
                                      SELECT    CompanyId,				
												DepartmentId,			
                                                Code ,					
                                                FullName ,				
                                                CompanyId AS ParentId ,	
                                                SortCode,				
                                                'Department' AS Sort	
                                      FROM      Base_Department			
                                    ) T WHERE 1=1 ");
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(" AND ( DepartmentId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                strSql.Append(" ) )");
            }
            strSql.Append(" ORDER BY SortCode ASC");
            return Repository().FindTableBySql(strSql.ToString());
        }
        public DataTable GetAllOrganionalInfo()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    CompanyId,				
												CompanyId AS DepartmentId ,
                                                Code ,					
                                                FullName ,				
                                                ParentId ,				
                                                SortCode,				
                                                'Company' AS Sort,
                                                enabled			
                                      FROM      Base_Company			
                                      UNION
                                      SELECT    CompanyId,				
												DepartmentId,			
                                                Code ,					
                                                FullName ,				
                                                CompanyId AS ParentId ,	
                                                SortCode,				
                                                'Department' AS Sort,
                                                 enabled	
                                      FROM      Base_Department			
                                    ) T WHERE 1=1 ");
          
            strSql.Append(" ORDER BY SortCode ASC");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetAllOrganionalInfoDepartment()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    CompanyId,				
												CompanyId AS DepartmentId ,
                                                Code ,					
                                                FullName ,				
                                                ParentId ,				
                                                SortCode,				
                                                'Company' AS Sort		
                                      FROM      Base_Company			
                                      UNION
                                      SELECT    CompanyId,				
												DepartmentId,			
                                                Code ,					
                                                FullName ,				
                                                CompanyId AS ParentId ,	
                                                SortCode,				
                                                'Department' AS Sort	
                                      FROM      Base_Department			
                                    ) T WHERE 1=1 AND DepartmentId='"+ManageProvider.Provider.Current().DepartmentId+"' or DepartmentId='"+ManageProvider.Provider.Current().CompanyId+ "'  or CompanyId='1'");
          
            strSql.Append(" ORDER BY SortCode ASC");
            return Repository().FindTableBySql(strSql.ToString());
        }

        /// <summary>
        /// 根据公司id获取部门 列表
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <returns></returns>
        public DataTable GetList(string CompanyId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    d.DepartmentId ,
                                                c.FullName AS CompanyName ,
                                                d.CompanyId ,
                                                d.Code ,
                                                d.FullName ,
                                                d.ShortName ,
                                                d.Nature ,
                                                u.RealName AS Manager ,
                                                d.Phone ,
                                                d.Fax ,
                                                d.Enabled ,
                                                d.SortCode ,
                                                d.Remark
                                      FROM      Base_Department d
                                                LEFT JOIN Base_Company c ON c.CompanyId = d.CompanyId
                                                LEFT JOIN dbo.Base_User u ON u.UserId = d.Manager
                                    ) T
                            WHERE   1 = 1  and enabled='1' ");
            List<DbParameter> parameter = new List<DbParameter>();
            if (!string.IsNullOrEmpty(CompanyId))
            {
                strSql.Append(" AND CompanyId = @CompanyId");
                parameter.Add(DbFactory.CreateDbParameter("@CompanyId", CompanyId));
            }
            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(" AND ( DepartmentId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
            //    strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
            //    strSql.Append(" ) )");
            //}
            strSql.Append(" ORDER BY CompanyId ASC,SortCode ASC");
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }


        /// <summary>
        /// 根据公司id获取部门 列表
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <returns></returns>
        public List<Base_Department> GetListWithCompanyId(string CompanyId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    d.DepartmentId ,
                                                c.FullName AS CompanyName ,
                                                d.CompanyId ,
                                                d.Code ,
                                                d.FullName ,
                                                d.ShortName ,
                                                d.Nature ,
                                                u.RealName AS Manager ,
                                                d.Phone ,
                                                d.Fax ,
                                                d.Enabled ,
                                                d.SortCode ,
                                                d.Remark
                                      FROM      Base_Department d
                                                LEFT JOIN Base_Company c ON c.CompanyId = d.CompanyId
                                                LEFT JOIN dbo.Base_User u ON u.UserId = d.Manager
                                    ) T
                            WHERE   1 = 1 ");
            List<DbParameter> parameter = new List<DbParameter>();
            if (!string.IsNullOrEmpty(CompanyId))
            {
                strSql.Append(" AND CompanyId = @CompanyId");
                parameter.Add(DbFactory.CreateDbParameter("@CompanyId", CompanyId));
            }
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(" AND ( DepartmentId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                strSql.Append(" ) )");
            }
            strSql.Append(" ORDER BY CompanyId ASC,SortCode ASC");
            return Repository().FindListBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}