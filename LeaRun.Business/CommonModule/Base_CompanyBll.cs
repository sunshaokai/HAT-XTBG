//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2014
// Software Developers @ Learun 2014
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
    /// 公司管理
    /// <author>
    ///		<name>she</name>
    ///		<date>2014.08.06 10:59</date>
    /// </author>
    /// </summary>
    public class Base_CompanyBll : RepositoryFactory<Base_Company>
    {
        /// <summary>
        /// 获取公司列表
        /// </summary>
        /// <returns></returns>
        public List<Base_Company> GetList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  c.CompanyId ,
                                    c.ParentId ,
                                    c.Category ,
                                    c.Code ,
                                    c.FullName ,
                                    c.ShortName ,
                                    c.Nature ,
                                    u.RealName AS Manager ,
                                    c.Contact ,
                                    c.Phone ,
                                    c.Fax ,
                                    c.Email ,
                                    c.ProvinceId ,
                                    c.Province ,
                                    c.CityId ,
                                    c.City ,
                                    c.CountyId ,
                                    c.County ,
                                    c.Address ,
                                    c.AccountInfo ,
                                    c.Postalcode ,
                                    c.Web ,
                                    c.Remark ,
                                    c.Enabled ,
                                    c.SortCode ,
                                    c.DeleteMark ,
                                    c.CreateDate ,
                                    c.CreateUserId ,
                                    c.CreateUserName ,
                                    c.ModifyDate ,
                                    c.ModifyUserId ,
                                    c.ModifyUserName
                            FROM    Base_Company c
                                    LEFT JOIN dbo.Base_User u ON u.UserId = c.Manager");
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(" AND ( c.CompanyId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                strSql.Append(" ) )");
            }
            strSql.Append(" ORDER BY c.SortCode ASC");
            return Repository().FindListBySql(strSql.ToString());
        }
        /// <summary>
        /// 获取指定公司的所有下级公司列表 
        /// </summary>
        /// <returns></returns>
        public DataTable GetList(string CompanyId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  c.CompanyId ,
                                    c.ParentId ,
                                    c.Category ,
                                    c.Code ,
                                    c.FullName ,
                                    c.ShortName ,
                                    c.Nature ,
                                    u.RealName AS Manager ,
                                    c.Contact ,
                                    c.Phone ,
                                    c.Fax ,
                                    c.Email ,
                                    c.ProvinceId ,
                                    c.Province ,
                                    c.CityId ,
                                    c.City ,
                                    c.CountyId ,
                                    c.County ,
                                    c.Address ,
                                    c.AccountInfo ,
                                    c.Postalcode ,
                                    c.Web ,
                                    c.Remark ,
                                    c.Enabled ,
                                    c.SortCode ,
                                    c.DeleteMark ,
                                    c.CreateDate ,
                                    c.CreateUserId ,
                                    c.CreateUserName ,
                                    c.ModifyDate ,
                                    c.ModifyUserId ,
                                    c.ModifyUserName
                            FROM    Base_Company c
                                    LEFT JOIN dbo.Base_User u ON u.UserId = c.Manager");
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(" AND ( c.CompanyId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                strSql.Append(" ) )");
            }
            if (!string.IsNullOrEmpty(CompanyId))
            {
                strSql.Append(" where ParentId ='" + CompanyId + "'");
            }
            strSql.Append(" ORDER BY c.SortCode ASC");
           
           
            return Repository().FindTableBySql(strSql.ToString());
        }
        /// <summary>
        /// 获取指定公司的所有下级公司列表(包含自己)
        /// </summary>
        /// <returns>string,“,”隔开的id</returns>
        public string GetChildrenList(string CompanyId)
        {
            StringBuilder strSql = new StringBuilder();

            strSql.Append(@" with myCompany as(select CompanyId,ParentId from Base_Company where CompanyId = @CompanyId
                                                    union all select Base_Company.CompanyId,Base_Company.ParentId from myCompany , Base_Company where myCompany.CompanyId = Base_Company.ParentId
                                                    ) select stuff((select ','''+ CompanyId+'''' from myCompany for xml path('')),1,1,'') as CompanyId ");
            List<DbParameter> parameterCompany = new List<DbParameter>();
            parameterCompany.Add(DbFactory.CreateDbParameter("@CompanyId", CompanyId));
            DataTable tCompany = Repository().FindTableBySql(strSql.ToString(), parameterCompany.ToArray());
            string allChildrenCompanyId = "";
            foreach (DataRow row in tCompany.Rows) {
                allChildrenCompanyId = row["CompanyId"].ToString(); 
            }
            if (string.IsNullOrEmpty(allChildrenCompanyId))
            {
                allChildrenCompanyId = "''";
            }
            return allChildrenCompanyId;
        }
    }
}