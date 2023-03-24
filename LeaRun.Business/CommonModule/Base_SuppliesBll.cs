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
    /// 供应商表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.01.21 10:29</date>
    /// </author>
    /// </summary>
    public class Base_SuppliesBll : RepositoryFactory<Base_Supplies>
    {
        /// <summary>
        /// 获取供应商列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.SupplierId ,			    --供应商主键
                                                u.Code ,					--供应商编码
                                                u.FullName ,				--供应商名称
                                                u.Telephone ,				--电话
                                                u.Fax,                      --传真
                                                u.AccountsMethod ,			--结算方式ID
                                                c.FullName AS CompanyName ,	--结算方式
                                                u.LinkMan ,					--联系人
                                                u.LeadingOfficialId ,		--负责人
                                                u.Address 					--地址
                                                
                                      FROM      Base_Supplies u
                                                LEFT JOIN Base_DataDictionaryDetail c ON c.Code = u.AccountsMethod
                                                where c.DataDictionaryId='38db3bdd-7783-4e83-b72a-370aee9de726'
                                                                                    ) T WHERE 1=1");
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (Code LIKE @keyword
                                    OR FullName LIKE @keyword
                                    OR Telephone LIKE @keyword
                                    OR Fax LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(" AND ( UserId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
            //    strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
            //    strSql.Append(" ) )");
            //}
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}