//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// FileModule_pxjh[FileModule_pxjh]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.01.08 09:31</date>
    /// </author>
    /// </summary>
    public class FileModule_pxjhBll : RepositoryFactory<FileModule_pxjh>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select a.id, K_sqbm, [K_sqr], [K_sqrq], [K_sqbmlx], [K_bz1], [K_bz2], [K_bz3], [K_qz3], [K_qz1], [K_qz2], [K_rq1], [K_rq2], [K_rq3],a.k_bh,
   B_sqstatime, B_sqendtime, B_sqstatimeto, B_sqendtimeto from FileModule_pxjh a
 where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and k_bh like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        /// <summary>
        /// 一级
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public System.Data.DataTable GetPageListToo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select *,dateadd(minute,30,B_sqstatime) endtime from  FileModule_pxjh where 1=1 and K_bz2  is not  null ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and k_bh like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
      
        public System.Data.DataTable GetPageListTy(string rwy,string rwr,string groups, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string rw = "";
            if (groups != "" && groups != null)
            {
                rw = " and groups='" + groups + "'";
            }
            if (rwy != "" && rwy != null)
            {
                rw = " and task1='"+rwy+"'";
            }
            if (rwr != "" && rwr != null)
            {
                rw = " and task2='" + rwr + "'";
            }

            sb.AppendFormat(@"select * from  FileModule_file where CEOState='同意' and IPState='同意' {0}", rw);
          
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public System.Data.DataTable GetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            //if (!string.IsNullOrEmpty(keywords))
            //{
            //    names = string.Format(@" and B_SXRY = ( select RealName from  Base_User where Code like '%" + keywords + "%') or abstracts='"+keywords+"'");
            //}
            sb.AppendFormat(@"select id,p_pxkcmc,P_pxkcms,p_tgfs,p_pxsc,P_ipdj,ccid,bid ,p_pskc,	--主键
                                                    FileId, --主文档主键
                                                    FolderId, --文件夹主键
                                                    fullname, --主文档名称
                                                    Status, --审批状态
                                                    Version, --版本
                                                   VersionMark, --版本说明
                                                    CurrentMark, --当前版本
                                                   FILENAME, --文件名称
                                                    FileSize, --文件大小
                                                    FilePath, --文件路径
                                                    FileExtensions, --文件后缀名
                                                    FileType, --文件类型
                                                    Icon, --文件图标
                                                    CreateDate, --创建时间
                                                    CreateUserId, --创建人Id
                                                    CreateUserName, --创建人
                                                    FileDetail, --文件描述
                                                    ptid, --所属项目主键

                                                    abstracts from(
select b.id,bid, p_pskc, p_pxkcmc, p_tgfs, P_ipdj, P_pxkcms, p_pxsc,
 d.id as ccid, --主键
                                                    d.FileId, --主文档主键
                                                    d.FolderId, --文件夹主键
                                                    d.Name AS fullname, --主文档名称
                                                    d.Status, --审批状态
                                                    d.Version, --版本
                                                   d.VersionMark, --版本说明
                                                    d.CurrentMark, --当前版本
                                                   d.FILENAME, --文件名称
                                                    d.FileSize, --文件大小
                                                    d.FilePath, --文件路径
                                                    d.FileExtensions, --文件后缀名
                                                    d.FileType, --文件类型
                                                    d.Icon, --文件图标
                                                    d.CreateDate, --创建时间
                                                    d.CreateUserId, --创建人Id
                                                    d.CreateUserName, --创建人
                                                    d.FileDetail, --文件描述
                                                    d.ptid, --所属项目主键

                                                    d.abstracts
 from FileModule_pxjhTo b
left
 join FileModule_file d on d.abstracts = b.p_pskc
 where 1 = 1  and b.bid='{0}'  and CurrentMark='1') s
 ", keywords);

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }



        public System.Data.DataTable GetPageTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"  select * from  FileModule_pxjh where 1=1 and K_bz3  is not  null ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and k_bh like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListGet(string Username, string opit, string groups, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"   select * from FileModule_pxjhToo where 1=1 and B_SXRy= (select RealName from Base_User where Code='{0}') and B_state='1' ", Username);
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }

}