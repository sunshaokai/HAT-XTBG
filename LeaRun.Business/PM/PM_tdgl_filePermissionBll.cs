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
    /// PM_tdgl_filePermission[图档管理文件权限表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.06.17 14:38</date>
    /// </author>
    /// </summary>
    public class PM_tdgl_filePermissionBll : RepositoryFactory<PM_tdgl_filePermission>
    {
        /// <summary>
        /// 成员列表
        /// </summary>
        /// <param name="FileId">主文档Id</param>
        /// <returns></returns>
        public DataTable GetListAll(string FileId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.UserId ,				--用户ID
                                                u.Account ,				--账户
                                                u.RealName ,			--姓名
                                                u.Code ,				--工号
                                                u.Gender ,				--性别
                                                u.CompanyId ,			--公司ID
                                                u.DepartmentId ,		--部门ID
                                                u.SortCode ,			--排序码
                                                ou.ObjectId,			--是否存在
                                                ou.FileId				--主文档ID
                                      FROM      Base_User u
                                                LEFT JOIN PM_tdgl_filePermission ou ON ou.FileId = @FileId AND ou.ObjectId = u.UserId
                                    ) T WHERE 1=1");
            strSql.Append(" ORDER BY ObjectId DESC,SortCode ASC");
            parameter.Add(DbFactory.CreateDbParameter("@FileId", FileId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        /// <summary>
        /// 成员列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetList()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            //strSql.Append(@"SELECT * FROM Base_User WHERE 1=1");
            strSql.Append(@"SELECT * FROM Base_User WHERE UserId <> @UserId");//审批人员不能是自己
            strSql.Append(" ORDER BY SortCode ASC");
            parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }

        
        /// <summary>
        /// 执行权限认证
        /// </summary>
        /// <param name="id">文件Id</param>
        /// <param name="UserId">用户Id</param>
        /// <returns></returns>
        public bool ActionAuthorize(string id, string UserId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT * FROM PM_tdgl_file WHERE id = @id AND CreateUserId = @UserId");
            parameter.Add(DbFactory.CreateDbParameter("@id", id));
            parameter.Add(DbFactory.CreateDbParameter("@UserId", UserId));
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
            if (ListData != null && ListData.Rows.Count != 0)
            {
                return true;
            }
            return false;
        }
        
    }
}