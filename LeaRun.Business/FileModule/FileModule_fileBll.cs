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
    /// FileModule_file[图档管理文件表]
    /// </summary>
    public class FileModule_fileBll : RepositoryFactory<FileModule_file>
    {
        /// <summary>
        /// 根据文件夹Id 查询所有子文件夹（递归）
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        public List<FileModule_folder> GetChildrenNodeList(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"WITH  cte
                                  AS ( SELECT   a.FolderId ,
                                                a.ParentId
                                       FROM     FileModule_folder a
                                       WHERE    FolderId = @FolderId
                                       UNION ALL
                                       SELECT   k.FolderId ,
                                                k.ParentId
                                       FROM     dbo.FileModule_folder k
                                                INNER JOIN cte c ON c.FolderId = k.ParentId
                                     )
                            SELECT  *
                            FROM    FileModule_folder
                            WHERE   FolderId IN ( SELECT FolderId FROM cte )");
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return DataFactory.Database().FindListBySql<FileModule_folder>(strSql.ToString(), parameter.ToArray());
        }
        public List<FileModule_folderTo> GetChildrenNodeListTo(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"WITH  cte
                                  AS ( SELECT   a.FolderId ,
                                                a.ParentId
                                       FROM     FileModule_folderTo a
                                       WHERE    FolderId = @FolderId
                                       UNION ALL
                                       SELECT   k.FolderId ,
                                                k.ParentId
                                       FROM     dbo.FileModule_folderTo k
                                                INNER JOIN cte c ON c.FolderId = k.ParentId
                                     )
                            SELECT  *
                            FROM    FileModule_folderTo
                            WHERE   FolderId IN ( SELECT FolderId FROM cte )");
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return DataFactory.Database().FindListBySql<FileModule_folderTo>(strSql.ToString(), parameter.ToArray());
        }
     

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
                                          FROM      FileModule_file a
                                          LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                        ) T WHERE 1=1 AND ptid = @FolderId AND CurrentMark = 1");
                }
                else
                {

                    string fol = "";
                    List<FileModule_folder> list = GetChildrenNodeList(FolderId);
                    foreach (FileModule_folder item in list)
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
                                              FROM      FileModule_file a
                                                LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                                ) T WHERE 1=1 AND FolderId IN (" + fol + ") AND CurrentMark = 1");
                    //parameter.Add(DbFactory.CreateDbParameter("@fol", fol));
                }
            }
            else
            {
              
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
                                            FROM    FileModule_file a
                                            LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                            ) T WHERE 1=1 AND fullname LIKE @Name AND CurrentMark = 1");
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
            }

            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetListTo(string keywords, string groups, string task1, string task2, string FolderId, string UserId,string ParentId, ref JqGridParam jqgridparam)
        {
            ///task2是ceo审核状态
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            if (string.IsNullOrEmpty(groups))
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
                                                    c.pname AS pname, 		    --所属项目名称
a.opit,a.IPState,a.CEOState,a.IPContext,a.CEOContext,a.IPTo,a.CEOTo
                                          FROM      FileModule_file a
                                          LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                        ) T WHERE 1=1    AND ptid = @FolderId AND CurrentMark = 1");
                }
                else
                {
                    
                    string fol = "";
                    List<FileModule_folderTo> list = GetChildrenNodeListTo(FolderId);
                    foreach (FileModule_folderTo item in list)
                    {
                        fol += "'" + item.FolderId + "'" + ",";
                    }
                    if (fol.Length > 0)
                    {
                        fol = fol.Substring(0, fol.Length - 1);
                    }



                    string ffol = "";
                    if (fol!="")
                    {
                        ffol = " and FolderId IN (" + fol + ")";
                    }
                    if (keywords!=""&&keywords!=null)
                    {
                        ffol += " and(abstracts like '%"+ keywords+ "%' or  VersionMark like '%"+ keywords + "%')";
                    }


                
                    strSql.AppendFormat(@"SELECT    a.id ,	--主键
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
                                                        a.task1,            --任务1
                                                        a.task2,            --任务2
                                                        ip = (select k.fullname from Base_DataDictionaryDetail k 
														left join Base_DataDictionary m on k.DataDictionaryId=m.DataDictionaryId where k.code=a.ip and m.code='IP'),               --ip
														  groups ,               --组别
                                                        a.abstracts  ,      --内容简介    
a.opit,a.IPState,a.CEOState,a.IPContext,a.CEOContext,a.IPTo,a.CEOTo,isexam=(select top 1 count(id) from Exam_live.dbo.t_5
where c_1 like abstracts+'%' and c_8=1)
                                              FROM      FileModule_file a
                                               WHERE 1=1 {0}    AND CurrentMark = 1 ", ffol);
                  
                }
            }
            else
            {
             
                string str = "";
                if (groups!="")
                {
                    str = " AND GROUPS ='" + groups + "'";
                }
                if (task1!="")
                {
                    str += "AND  task1='" + task1 + "'";
                }

           


                strSql.AppendFormat(@"SELECT  *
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
                                                    a.task1,            --任务1
                                                    a.task2,            --任务2
                                                    ip = (select k.fullname from Base_DataDictionaryDetail k 
														left join Base_DataDictionary m on k.DataDictionaryId=m.DataDictionaryId where k.code=a.ip and m.code='IP'),               --ip
														  groups ,               --组别
                                                    a.abstracts,        --内容简介   
                                                    a.ptid ,		    --所属项目主键
                                                    c.pname AS pname, 		    --所属项目名称
a.opit,a.IPState,a.CEOState,a.IPContext,a.CEOContext,a.IPTo,a.CEOTo,isexam=(select top 1 count(id) from Exam_live.dbo.t_5
where c_1 like abstracts+'%' and c_8=1)
                                            FROM    FileModule_file a
                                            LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                            ) T WHERE 1=1 AND fullname LIKE @Name {0} AND CurrentMark = 1", str);
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
                parameter.Add(DbFactory.CreateDbParameter("@groups", "%" + groups + "%"));
                parameter.Add(DbFactory.CreateDbParameter("@task1", "%" + task1 + "%"));
            }

            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
        
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }




        /// <summary>
        /// 2020.6.30 去除老板审核条件
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="groups"></param>
        /// <param name="task1"></param>
        /// <param name="task2"></param>
        /// <param name="FolderId"></param>
        /// <param name="UserId"></param>
        /// <param name="ParentId"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetListToIndexpexi(string keywords, string groups, string task1, string task2, string FolderId, string UserId, string ParentId, ref JqGridParam jqgridparam)
        {
            ///task2是ceo审核状态
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            if (string.IsNullOrEmpty(groups))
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
                                                    c.pname AS pname, 		    --所属项目名称
a.opit,a.IPState,a.CEOState,a.IPContext,a.CEOContext,a.IPTo,a.CEOTo
                                          FROM      FileModule_file a
                                          LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                        ) T WHERE 1=1  and a.CEOTo<>'2' or a.CEOTo is null  AND ptid = @FolderId AND CurrentMark = 1");
                }
                else
                {

                    string fol = "";
                    List<FileModule_folderTo> list = GetChildrenNodeListTo(FolderId);
                    foreach (FileModule_folderTo item in list)
                    {
                        fol += "'" + item.FolderId + "'" + ",";
                    }
                    if (fol.Length > 0)
                    {
                        fol = fol.Substring(0, fol.Length - 1);
                    }



                    string ffol = "";
                    if (fol != "")
                    {
                        ffol = " and FolderId IN (" + fol + ")";
                    }
                    if (keywords != "" && keywords != null)
                    {
                        ffol += " and(abstracts like '%" + keywords + "%' or  VersionMark like '%" + keywords + "%')";
                    }


                    if (task2 != "")
                    {
                        if (task2 == "已审批")
                        {
                            ffol += "AND  a.CEOTo= '2'  ";
                        }
                        else if (task2 == "审批中")
                        {
                            ffol += "AND  a.CEOTo= '1'  ";
                        }
                        else if (task2 == "未审批")
                        {
                            ffol += "AND ( a.CEOTo= '3'or a.CEOTo is null)  ";
                        }
                        else
                        {
                            ffol += "AND ( a.CEOTo <>'2'  or a.CEOTo is null )";
                        }

                    }
                    else
                    {
                        ffol += "AND  ( a.CEOTo <>'2'  or a.CEOTo is null ) ";
                    }

                    strSql.AppendFormat(@"SELECT    a.id ,	--主键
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
                                                        a.task1,            --任务1
                                                        a.task2,            --任务2
                                                        ip = (select k.fullname from Base_DataDictionaryDetail k 
														left join Base_DataDictionary m on k.DataDictionaryId=m.DataDictionaryId where k.code=a.ip and m.code='IP'),               --ip
														  groups ,               --组别
                                                        a.abstracts  ,      --内容简介    
a.opit,a.IPState,a.CEOState,a.IPContext,a.CEOContext,a.IPTo,a.CEOTo,isexam=(select top 1 count(id) from Exam_live.dbo.t_5
where c_1 like abstracts+'%' and c_8=1)
                                              FROM      FileModule_file a
                                               WHERE 1=1 {0}    AND CurrentMark = 1 ", ffol);

                }
            }
            else
            {

                string str = "";
                if (groups != "")
                {
                    str = " AND GROUPS ='" + groups + "'";
                }
                if (task1 != "")
                {
                    str += "AND  task1='" + task1 + "'";
                }

                if (task2 != "")
                {
                    if (task2 == "已审批")
                    {
                        str += "AND  a.CEOTo= '2'  ";
                    }
                    else if (task2 == "审批中")
                    {
                        str += "AND  a.CEOTo= '1'  ";
                    }
                    else if (task2 == "未审批")
                    {
                        str += "AND  (a.CEOTo= '3' or a.CEOTo is null  )  ";
                    }
                    else
                    {
                        str += "AND   ( a.CEOTo <>'2'  or a.CEOTo is null )  ";
                    }
                }
                else
                {
                    str += "AND  ( a.CEOTo <>'2'  or a.CEOTo is null ) ";
                }


                strSql.AppendFormat(@"SELECT  *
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
                                                    a.task1,            --任务1
                                                    a.task2,            --任务2
                                                    ip = (select k.fullname from Base_DataDictionaryDetail k 
														left join Base_DataDictionary m on k.DataDictionaryId=m.DataDictionaryId where k.code=a.ip and m.code='IP'),               --ip
														  groups ,               --组别
                                                    a.abstracts,        --内容简介   
                                                    a.ptid ,		    --所属项目主键
                                                    c.pname AS pname, 		    --所属项目名称
a.opit,a.IPState,a.CEOState,a.IPContext,a.CEOContext,a.IPTo,a.CEOTo,isexam=(select top 1 count(id) from Exam_live.dbo.t_5
where c_1 like abstracts+'%' and c_8=1)
                                            FROM    FileModule_file a
                                            LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                            ) T WHERE 1=1 AND fullname LIKE @Name {0} AND CurrentMark = 1", str);
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
                parameter.Add(DbFactory.CreateDbParameter("@groups", "%" + groups + "%"));
                parameter.Add(DbFactory.CreateDbParameter("@task1", "%" + task1 + "%"));
            }

            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));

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
            strSql.Append(@"SELECT  * FROM FileModule_file WHERE FileId = @FileId");
            parameter.Add(DbFactory.CreateDbParameter("@FileId", FileId));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetHistoryListTo(string FileId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT    a.id ,	--主键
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
                                                        a.task1,            --任务1
                                                        a.task2,            --任务2
                                                        ip = (select k.fullname from Base_DataDictionaryDetail k 
														left join Base_DataDictionary m on k.DataDictionaryId=m.DataDictionaryId where k.code=a.ip and m.code='IP'),               --ip
														  groups,               --组别
                                                        a.abstracts        --内容简介    
                                              FROM      FileModule_file a
											
                                               WHERE FileId IN ('" + FileId + "')");
            parameter.Add(DbFactory.CreateDbParameter("@FileId", FileId));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetFileList(string TargetId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM FileModule_file WHERE TargetId = @TargetId");
            parameter.Add(DbFactory.CreateDbParameter("@TargetId", TargetId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetFileListByFolderId(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM FileModule_file WHERE FolderId = @FolderId");// or TargetId=@FolderId
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetFileListByFolderIdTo(string FolderId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM FileModule_file WHERE FolderId = @FolderId");// or TargetId=@FolderId
            parameter.Add(DbFactory.CreateDbParameter("@FolderId", FolderId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetListByDataScope(string keywords, string FolderId, string UserId)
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
                                          FROM      FileModule_file where 1=1 ");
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
                                          FROM      FileModule_folder
                                        ) A WHERE 1=1 AND FolderId = @FolderId");
            }
            else
            {
                strSql.Append(@" WITH   cte
                                      AS ( SELECT   a.FolderId ,
                                                    a.ParentId
                                           FROM     FileModule_folder a
                                           WHERE    FolderId = @FolderId
                                           UNION ALL
                                           SELECT   k.FolderId ,
                                                    k.ParentId
                                           FROM     dbo.FileModule_folder k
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
                                FROM    FileModule_file 
                                WHERE 1=1 ");
              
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