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
    /// PM_tdgl_file[图档管理文件表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.06.17 14:36</date>
    /// </author>
    /// </summary>
    public class PM_tdgl_fileBll : RepositoryFactory<PM_tdgl_file>
    {
        /// <summary>
        /// 根据文件夹Id 查询所有子文件夹（递归）
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        public List<PM_tdgl_folder> GetChildrenNodeList(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"WITH  cte
                                  AS ( SELECT   a.FolderId ,
                                                a.ParentId
                                       FROM     PM_tdgl_folder a
                                       WHERE    FolderId = @FolderId
                                       UNION ALL
                                       SELECT   k.FolderId ,
                                                k.ParentId
                                       FROM     dbo.PM_tdgl_folder k
                                                INNER JOIN cte c ON c.FolderId = k.ParentId
                                     )
                            SELECT  *
                            FROM    PM_tdgl_folder
                            WHERE   FolderId IN ( SELECT FolderId FROM cte )");
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return DataFactory.Database().FindListBySql<PM_tdgl_folder>(strSql.ToString(), parameter.ToArray());
        }
       
        /*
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
                                FROM    ( SELECT    id ,	--主键
                                                    FileId ,	--主文档主键
                                                    FolderId ,				--文件夹主键
                                                    Name AS fullname,
                                                    FILENAME ,				--文件名称
                                                    FileSize ,				--文件大小
                                                    FilePath,               --文件路径
                                                    FileType ,				--文件类型
                                                    Icon ,					--文件图标
                                                    CreateDate ,			--创建时间
                                                    CreateUserId,			--创建人Id
                                                    CreateUserName ,		--创建人
                                                    FileDetail ,		    --文件描述
                                                    0 AS SortCode ,		    --排序编码
                                                    0 AS Sort				--分类0-文件、1-文件夹
                                          FROM      PM_tdgl_file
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
                                                    SortCode ,				--排序编码
                                                    1 AS Sort				--分类0-文件、1-文件夹
                                          FROM      PM_tdgl_folder
                                        ) A WHERE 1=1 AND FolderId = @FolderId");
            }
            else
            {
                strSql.Append(@" WITH   cte
                                      AS ( SELECT   a.FolderId ,
                                                    a.ParentId
                                           FROM     PM_tdgl_folder a
                                           WHERE    FolderId = @FolderId
                                           UNION ALL
                                           SELECT   k.FolderId ,
                                                    k.ParentId
                                           FROM     dbo.PM_tdgl_folder k
                                                    INNER JOIN cte c ON c.FolderId = k.ParentId
                                         )
                                SELECT  id ,	--主键
                                        FileId ,	--主文档主键
                                        FolderId ,				--文件夹主键
                                        Name AS fullname ,
                                        FILENAME ,				--文件名称
                                        FileSize ,				--文件大小
                                        FileType ,				--文件类型
                                        Icon ,					--文件图标
                                        CreateDate ,			--创建时间
                                        CreateUserId ,			--创建人Id
                                        CreateUserName ,		--创建人
                                        FileDetail ,		    --文件描述
                                        0 AS SortCode ,		    --排序编码
                                        0 AS Sort				--分类0-文件、1-文件夹
                                FROM    PM_tdgl_file
                                WHERE   fullname LIKE @Name
                                        AND FolderId IN ( SELECT    FolderId FROM cte )");
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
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
        */

        /// <summary>
        /// 获取文件列表
        /// </summary>
        /// <param name="keywords">文件名搜索条件</param>
        /// <param name="FolderId">文件夹ID</param>
        /// <param name="UserId">用户ID</param>
        /// <param name="ParentId">判断父节点是否是根目录节点</param>
        /// <returns></returns>
        public DataTable GetList(string keywords, string FolderId, string UserId, string ParentId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            if (string.IsNullOrEmpty(keywords))
            {
                if (ParentId == "0")//项目目录根节点，选择该项目下所有文件
                {
                    strSql.Append(@"SELECT  *
                                FROM    ( SELECT    a.id ,	--主键
                                                    a.FileId ,	--主文档主键
                                                    a.FolderId ,				--文件夹主键
                                                    a.Name AS fullname,         --主文档名称
                                                    a.Status ,				--审批状态
                                                    a.Version ,				--版本
                                                    a.VersionMark ,				--版本说明
                                                    a.CurrentMark ,				--当前版本
                                                    a.FILENAME ,				--文件名称
                                                    a.FileSize ,				--文件大小
                                                    a.FilePath,               --文件路径
                                                    a.FileExtensions,           --文件后缀名
                                                    a.FileType ,				--文件类型
                                                    a.Icon ,					--文件图标
                                                    a.CreateDate ,			--创建时间
                                                    a.CreateUserId,			--创建人Id
                                                    a.CreateUserName ,		--创建人
                                                    a.FileDetail ,		    --文件描述
                                                    a.ptid ,		    --所属项目主键
                                                    c.pname AS pname 		    --所属项目名称
                                          FROM      PM_tdgl_file a
                                          LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                        ) T WHERE 1=1 AND ptid = @FolderId AND CurrentMark = 1");
                }
                else 
                {
                    /* //with附近有语法错误，使用FindTablePageBySql
                    strSql.Append(@" WITH   cte
                                          AS ( SELECT   a.FolderId ,
                                                        a.ParentId
                                               FROM     PM_tdgl_folder a
                                               WHERE    FolderId = @FolderId
                                               UNION ALL
                                               SELECT   k.FolderId ,
                                                        k.ParentId
                                               FROM     dbo.PM_tdgl_folder k
                                                        INNER JOIN cte c ON c.FolderId = k.ParentId
                                             )
                                    SELECT  *
                                    FROM    ( SELECT    a.id ,	--主键
                                                        a.FileId ,	--主文档主键
                                                        a.FolderId ,				--文件夹主键
                                                        a.Name AS fullname,         --主文档名称
                                                        a.Status ,				--审批状态
                                                        a.Version ,				--版本
                                                        a.VersionMark ,				--版本说明
                                                        a.CurrentMark ,				--当前版本
                                                        a.FILENAME ,				--文件名称
                                                        a.FileSize ,				--文件大小
                                                        a.FilePath,               --文件路径
                                                        a.FileExtensions,           --文件后缀名
                                                        a.FileType ,				--文件类型
                                                        a.Icon ,					--文件图标
                                                        a.CreateDate ,			--创建时间
                                                        a.CreateUserId,			--创建人Id
                                                        a.CreateUserName ,		--创建人
                                                        a.FileDetail ,		    --文件描述
                                                        a.ptid ,		    --所属项目主键
                                                        c.pname AS pname 		    --所属项目名称
                                              FROM      PM_tdgl_file a
                                                LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                                ) T WHERE 1=1 AND FolderId IN ( SELECT FolderId FROM cte ) AND CurrentMark = 1");
                    */

                    string fol = "";
                    List<PM_tdgl_folder> list = GetChildrenNodeList(FolderId);
                    foreach (PM_tdgl_folder item in list)
                    {
                        fol += "'" + item.FolderId + "'" + ",";
                    }
                    if (fol.Length > 0)
                    {
                        fol = fol.Substring(0, fol.Length - 1);
                    }

                    strSql.Append(@"SELECT  *
                                    FROM    ( SELECT    a.id ,	--主键
                                                        a.FileId ,	--主文档主键
                                                        a.FolderId ,				--文件夹主键
                                                        a.Name AS fullname,         --主文档名称
                                                        a.Status ,				--审批状态
                                                        a.Version ,				--版本
                                                        a.VersionMark ,				--版本说明
                                                        a.CurrentMark ,				--当前版本
                                                        a.FILENAME ,				--文件名称
                                                        a.FileSize ,				--文件大小
                                                        a.FilePath,               --文件路径
                                                        a.FileExtensions,           --文件后缀名
                                                        a.FileType ,				--文件类型
                                                        a.Icon ,					--文件图标
                                                        a.CreateDate ,			--创建时间
                                                        a.CreateUserId,			--创建人Id
                                                        a.CreateUserName ,		--创建人
                                                        a.FileDetail ,		    --文件描述
                                                        a.ptid ,		    --所属项目主键
                                                        c.pname AS pname 		    --所属项目名称
                                              FROM      PM_tdgl_file a
                                                LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                                ) T WHERE 1=1 AND FolderId IN (" + fol + ") AND CurrentMark = 1");
                    //parameter.Add(DbFactory.CreateDbParameter("@fol", fol));
                }
            }
            else
            {
                /*  只查询选中文件夹下面的所有文件
                strSql.Append(@" WITH   cte
                                          AS ( SELECT   a.FolderId ,
                                                        a.ParentId
                                               FROM     PM_tdgl_folder a
                                               WHERE    FolderId = @FolderId
                                               UNION ALL
                                               SELECT   k.FolderId ,
                                                        k.ParentId
                                               FROM     dbo.PM_tdgl_folder k
                                                        INNER JOIN cte c ON c.FolderId = k.ParentId
                                             )
                                    SELECT  *
                                    FROM    ( SELECT    a.id ,	--主键
                                                        a.FileId ,	--主文档主键
                                                        a.FolderId ,				--文件夹主键
                                                        a.Name AS fullname,         --主文档名称
                                                        a.Status ,				--审批状态
                                                        a.Version ,				--版本
                                                        a.VersionMark ,				--版本说明
                                                        a.CurrentMark ,				--当前版本
                                                        a.FILENAME ,				--文件名称
                                                        a.FileSize ,				--文件大小
                                                        a.FilePath,               --文件路径
                                                        a.FileExtensions,           --文件后缀名
                                                        a.FileType ,				--文件类型
                                                        a.Icon ,					--文件图标
                                                        a.CreateDate ,			--创建时间
                                                        a.CreateUserId,			--创建人Id
                                                        a.CreateUserName ,		--创建人
                                                        a.FileDetail ,		    --文件描述
                                                        a.ptid ,		    --所属项目主键
                                                        c.pname AS pname 		    --所属项目名称
                                              FROM      PM_tdgl_file a
                                                LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                                ) T WHERE 1=1 AND fullname LIKE @Name
                                                AND FolderId IN ( SELECT FolderId FROM cte ) AND CurrentMark = 1");
                 */

                //查询所有项目中的文件
                strSql.Append(@"SELECT  *
                                FROM    ( SELECT    a.id ,	--主键
                                                    a.FileId ,	--主文档主键
                                                    a.FolderId ,				--文件夹主键
                                                    a.Name AS fullname,         --主文档名称
                                                    a.Status ,				--审批状态
                                                    a.Version ,				--版本
                                                    a.VersionMark ,				--版本说明
                                                    a.CurrentMark ,				--当前版本
                                                    a.FILENAME ,				--文件名称
                                                    a.FileSize ,				--文件大小
                                                    a.FilePath,               --文件路径
                                                    a.FileExtensions,           --文件后缀名
                                                    a.FileType ,				--文件类型
                                                    a.Icon ,					--文件图标
                                                    a.CreateDate ,			--创建时间
                                                    a.CreateUserId,			--创建人Id
                                                    a.CreateUserName ,		--创建人
                                                    a.FileDetail ,		    --文件描述
                                                    a.ptid ,		    --所属项目主键
                                                    c.pname AS pname 		    --所属项目名称
                                            FROM    PM_tdgl_file a
                                            LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                            ) T WHERE 1=1 AND fullname LIKE @Name AND CurrentMark = 1");
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
            }

            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            //if (!string.IsNullOrEmpty(UserId))
            //{
            //    strSql.Append(" AND CreateUserId = @UserId");
            //    parameter.Add(DbFactory.CreateDbParameter("@UserId", UserId));
            //}
            //strSql.Append(" ORDER BY Sort DESC , SortCode ASC,CreateDate DESC");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 获取文件历史版本
        /// </summary>
        /// <param name="FileId">主文档ID</param>
        /// <returns></returns>
        public DataTable GetHistoryList(string FileId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM PM_tdgl_file WHERE FileId = @FileId");
            parameter.Add(DbFactory.CreateDbParameter("@FileId", FileId));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetFileList(string TargetId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM PM_tdgl_file WHERE TargetId = @TargetId");
            parameter.Add(DbFactory.CreateDbParameter("@TargetId", TargetId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetFileListByFolderId(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM PM_tdgl_file WHERE FolderId = @FolderId");// or TargetId=@FolderId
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
                                FROM    ( SELECT    id ,	--主键
                                                    FileId ,	--主文档主键
                                                    FolderId ,				--文件夹主键
                                                    Name AS fullname,
                                                    FILENAME ,				--文件名称
                                                    FileSize ,				--文件大小
                                                    FilePath,               --文件路径
                                                    FileType ,				--文件类型
                                                    Icon ,					--文件图标
                                                    CreateDate ,			--创建时间
                                                    CreateUserId,			--创建人Id
                                                    CreateUserName ,		--创建人
                                                    FileDetail ,		    --文件描述
                                                    0 AS SortCode ,		    --排序编码
                                                    0 AS Sort				--分类0-文件、1-文件夹
                                          FROM      PM_tdgl_file where 1=1 ");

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
                                                    SortCode ,				--排序编码
                                                    1 AS Sort				--分类0-文件、1-文件夹
                                          FROM      PM_tdgl_folder
                                        ) A WHERE 1=1 AND FolderId = @FolderId");
            }
            else
            {
                strSql.Append(@" WITH   cte
                                      AS ( SELECT   a.FolderId ,
                                                    a.ParentId
                                           FROM     PM_tdgl_folder a
                                           WHERE    FolderId = @FolderId
                                           UNION ALL
                                           SELECT   k.FolderId ,
                                                    k.ParentId
                                           FROM     dbo.PM_tdgl_folder k
                                                    INNER JOIN cte c ON c.FolderId = k.ParentId
                                         )
                                SELECT  id ,	--主键
                                        FileId ,	--主文档主键
                                        FolderId ,				--文件夹主键
                                        Name AS fullname ,
                                        FILENAME ,				--文件名称
                                        FileSize ,				--文件大小
                                        FileType ,				--文件类型
                                        Icon ,					--文件图标
                                        CreateDate ,			--创建时间
                                        CreateUserId ,			--创建人Id
                                        CreateUserName ,		--创建人
                                        FileDetail ,		    --文件描述
                                        0 AS SortCode ,		    --排序编码
                                        0 AS Sort				--分类0-文件、1-文件夹
                                FROM    PM_tdgl_file 
                                WHERE 1=1 ");
                //strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
                //PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
                // prjbll.getProjectSqlFilter(ref strSql, ref parameter);
                // strSql.Append(@" )");
                strSql.Append(@"        and fullname LIKE @Name
                                        AND FolderId IN ( SELECT    FolderId FROM cte )");
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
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