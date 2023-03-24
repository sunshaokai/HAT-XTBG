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
    /// 网络硬盘文件表
    /// <author>
    ///		<name>she</name>
    ///		<date>2014.10.16 10:54</date>
    /// </author>
    /// </summary>
    public class Base_NetworkFileBll : RepositoryFactory<Base_NetworkFile>
    {
        /// <summary>
        /// 根据文件夹Id 查询所有子文件夹（递归）
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        public List<Base_NetworkFolder> GetChildrenNodeList(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"WITH  cte
                                  AS ( SELECT   a.FolderId ,
                                                a.ParentId
                                       FROM     Base_NetworkFolder a
                                       WHERE    FolderId = @FolderId
                                       UNION ALL
                                       SELECT   k.FolderId ,
                                                k.ParentId
                                       FROM     dbo.Base_NetworkFolder k
                                                INNER JOIN cte c ON c.FolderId = k.ParentId
                                     )
                            SELECT  *
                            FROM    Base_NetworkFolder
                            WHERE   FolderId IN ( SELECT FolderId FROM cte )");
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return DataFactory.Database().FindListBySql<Base_NetworkFolder>(strSql.ToString(), parameter.ToArray());
        }
        /// <summary>
        /// 获取文件、文件夹 列表
        /// </summary>
        /// <param name="keywords">文件名搜索条件</param>
        /// <param name="FolderId">文件夹ID</param>
        /// <param name="DepartmentId">用户ID</param>
        /// <returns></returns>
        public DataTable GetList(string keywords, string FolderId, string UserId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            if (string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@"SELECT  *
                                FROM    ( SELECT    NetworkFileId AS Id ,	--主键
                                                    FolderId ,				--文件夹主键
                                                    filename AS fullname,
                                                    FILENAME ,				--文件名称
                                                    FileSize ,				--文件大小
                                                    FilePath,               --文件路径
                                                    FileType ,				--文件类型
                                                    Icon ,					--文件图标
                                                    CreateDate ,			--创建时间
                                                    CreateUserId,			--创建人Id
                                                    CreateUserName ,		--创建人
                                                    FileDetail ,		    --文件描述
                                                    2 AS IsPublic ,		    --是否公共 1-公共、0-我的
                                                    0 AS SortCode ,		    --排序编码
                                                    0 AS Sort				--分类0-文件、1-文件夹
                                          FROM      Base_NetworkFile
                                          UNION
                                          SELECT    FolderId AS Id ,		--主键
                                                    ParentId AS FolderId ,	--文件夹主键
                                                    FolderName AS fullname,
                                                    FolderName,               --文件路径
                                                    FolderName ,			--文件夹名称
                                                    '' AS FileSize ,		--文件夹大小
                                                    '文件夹' AS FileType ,	--类型
                                                    '-1' AS Icon ,			--图标
                                                    CreateDate ,			--创建时间
                                                    CreateUserId,			--创建人Id
                                                    CreateUserName ,		--创建人
                                                    NULL,                   --文件描述
                                                    IsPublic ,				--是否公共 1-公共、0-我的
                                                    SortCode ,				--排序编码
                                                    1 AS Sort				--分类0-文件、1-文件夹
                                          FROM      Base_NetworkFolder
                                        ) A WHERE 1=1 AND FolderId = @FolderId");
            }
            else
            {
                strSql.Append(@" WITH   cte
                                      AS ( SELECT   a.FolderId ,
                                                    a.ParentId
                                           FROM     Base_NetworkFolder a
                                           WHERE    FolderId = @FolderId
                                           UNION ALL
                                           SELECT   k.FolderId ,
                                                    k.ParentId
                                           FROM     dbo.Base_NetworkFolder k
                                                    INNER JOIN cte c ON c.FolderId = k.ParentId
                                         )
                                SELECT  NetworkFileId AS Id ,	--主键
                                        FolderId ,				--文件夹主键
                                        filename AS fullname ,
                                        FILENAME ,				--文件名称
                                        FileSize ,				--文件大小
                                        FileType ,				--文件类型
                                        Icon ,					--文件图标
                                        CreateDate ,			--创建时间
                                        CreateUserId ,			--创建人Id
                                        CreateUserName ,		--创建人
                                        FileDetail ,		    --文件描述
                                        2 AS IsPublic ,		    --是否公共 1-公共、0-我的
                                        0 AS SortCode ,		    --排序编码
                                        0 AS Sort				--分类0-文件、1-文件夹
                                FROM    Base_NetworkFile
                                WHERE   FileName LIKE @FileName
                                        AND FolderId IN ( SELECT    FolderId FROM cte )");
                parameter.Add(DbFactory.CreateDbParameter("@FileName", "%" + keywords + "%"));
            }
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            //if (!string.IsNullOrEmpty(UserId))
            //{
            //    strSql.Append(" AND CreateUserId = @UserId");
            //    parameter.Add(DbFactory.CreateDbParameter("@UserId", UserId));
            //}
            strSql.Append(" ORDER BY Sort DESC , SortCode ASC,CreateDate DESC");
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }

        public DataTable GetNetworkFileList(string TargetId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM Base_NetworkFile WHERE TargetId = @TargetId");
            parameter.Add(DbFactory.CreateDbParameter("@TargetId", TargetId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetNetworkFileListByFolderId(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM Base_NetworkFile WHERE FolderId = @FolderId or TargetId=@FolderId");
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetListByDataScope(string keywords, string FolderId, string UserId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            //string departmentIdCookie = RequestHelper.UrlDecode(CookieHelper.GetCookie("DepartmentSelectId"));
            //string departmentId = departmentIdCookie.Substring(0, departmentIdCookie.LastIndexOf(',')).ToString();
            if (string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@"SELECT  *
                                FROM    ( SELECT    NetworkFileId AS Id ,	--主键
                                                    FolderId ,				--文件夹主键
                                                    filename AS fullname,
                                                    FILENAME ,				--文件名称
                                                    FileSize ,				--文件大小
                                                    FilePath,               --文件路径
                                                    FileType ,				--文件类型
                                                    Icon ,					--文件图标
                                                    CreateDate ,			--创建时间
                                                    CreateUserId,			--创建人Id
                                                    CreateUserName ,		--创建人
                                                    FileDetail ,		    --文件描述
                                                    2 AS IsPublic ,		    --是否公共 1-公共、0-我的
                                                    0 AS SortCode ,		    --排序编码
                                                    0 AS Sort				--分类0-文件、1-文件夹
                                          FROM      Base_NetworkFile where 1=1 ");

                //strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
                //PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
                //prjbll.getProjectSqlFilter(ref strSql, ref parameter);
                //strSql.Append(@" ) ");
                strSql.Append(@"
                                          UNION
                                          SELECT    FolderId AS Id ,		--主键
                                                    ParentId AS FolderId ,	--文件夹主键
                                                    FolderName AS fullname,
                                                    FolderName,               --文件路径
                                                    FolderName ,			--文件夹名称
                                                    '' AS FileSize ,		--文件夹大小
                                                    '文件夹' AS FileType ,	--类型
                                                    '-1' AS Icon ,			--图标
                                                    CreateDate ,			--创建时间
                                                    CreateUserId,			--创建人Id
                                                    CreateUserName ,		--创建人
                                                    NULL,                   --文件描述
                                                    IsPublic ,				--是否公共 1-公共、0-我的
                                                    SortCode ,				--排序编码
                                                    1 AS Sort				--分类0-文件、1-文件夹
                                          FROM      Base_NetworkFolder
                                        ) A WHERE 1=1 AND FolderId = @FolderId");
            }
            else
            {
                strSql.Append(@" WITH   cte
                                      AS ( SELECT   a.FolderId ,
                                                    a.ParentId
                                           FROM     Base_NetworkFolder a
                                           WHERE    FolderId = @FolderId
                                           UNION ALL
                                           SELECT   k.FolderId ,
                                                    k.ParentId
                                           FROM     dbo.Base_NetworkFolder k
                                                    INNER JOIN cte c ON c.FolderId = k.ParentId
                                         )
                                SELECT  NetworkFileId AS Id ,	--主键
                                        FolderId ,				--文件夹主键
                                        filename AS fullname ,
                                        FILENAME ,				--文件名称
                                        FileSize ,				--文件大小
                                        FileType ,				--文件类型
                                        Icon ,					--文件图标
                                        CreateDate ,			--创建时间
                                        CreateUserId ,			--创建人Id
                                        CreateUserName ,		--创建人
                                        FileDetail ,		    --文件描述
                                        2 AS IsPublic ,		    --是否公共 1-公共、0-我的
                                        0 AS SortCode ,		    --排序编码
                                        0 AS Sort				--分类0-文件、1-文件夹
                                FROM    Base_NetworkFile 
                                WHERE 1=1 ");
                //strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
                //PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
               // prjbll.getProjectSqlFilter(ref strSql, ref parameter);
               // strSql.Append(@" )");
                strSql.Append(@"        and FileName LIKE @FileName
                                        AND FolderId IN ( SELECT    FolderId FROM cte )");
                parameter.Add(DbFactory.CreateDbParameter("@FileName", "%" + keywords + "%"));
            }
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
           // parameter.Add(DbFactory.CreateDbParameter("@DepartmentId", departmentId));
            if (!string.IsNullOrEmpty(UserId))
            {
                strSql.Append(" AND CreateUserId = @UserId");
                parameter.Add(DbFactory.CreateDbParameter("@UserId", UserId));
            }
            strSql.Append(" ORDER BY Sort DESC , SortCode ASC,CreateDate DESC");
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}