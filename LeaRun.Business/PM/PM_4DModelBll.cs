//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 4D模型表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.07.30 15:05</date>
    /// </author>
    /// </summary>
    public class PM_4DModelBll : RepositoryFactory<PM_4DModel>
    {
        /// <summary>
        /// 获取用户列表
        /// </summary>        
        /// <param name="ptid">项目ID</param>      
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string ptid,ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT [modelid]
                              ,[name]
                              ,[urn]
                              ,a.[ptid]
	                          ,b.pname
                          FROM [dbo].[PM_4DModel] a
                          left join PM_ProjecInfo b on a.ptid = b.ptid 
                          where 1=1 
                          ");


            if (!string.IsNullOrEmpty(ptid))
            {
                strSql.Append(@" AND a.ptid = @ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            }
            //关联数据权限
            strSql.Append(@" AND a.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");


            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(" AND ( a.ptid IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
            //    strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
            //    strSql.Append(" ) )");
            //}

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(),ref jqgridparam);
        }
    }
}