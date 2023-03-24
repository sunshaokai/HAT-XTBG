//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.DataAccess;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Data;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// PPAP_Main[PPAP_Main]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.08.21 14:06</date>
    /// </author>
    /// </summary>
    public class PPAP_MainBll : RepositoryFactory<PPAP_Main>
    {
        /// <summary>
        /// 根据文件夹Id 查询所有子文件夹（递归）
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        public List<PPAP_Content> GetChildrenNodeList(string MainId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from PPAP_Content where mainid=@mainid");
            parameter.Add(DbFactory.CreateDbParameter("@mainid", MainId));
            return DataFactory.Database().FindListBySql<PPAP_Content>(strSql.ToString(), parameter.ToArray());
        }
        ///// <summary>
        ///// 获取文件列表
        ///// </summary>
        ///// <param name="keywords">文件名搜索条件</param>
        ///// <param name="FolderId">文件夹ID</param>
        ///// <param name="UserId">用户ID</param>
        ///// <param name="ParentId">判断父节点是否是根目录节点</param>
        ///// <returns></returns>
        public DataTable GetList(string keywords, string MainId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            if (string.IsNullOrEmpty(keywords))
            {
                strSql.AppendFormat(@"select  a.[id], a.[mainid], a.[StartTime], a.[EndTime], a.[Number],a.onesp,twosp,threesp, a.[Name], a.[First], a.[Second], a.[Third], a.[Reason], a.[uploadify], a.[CreateDate], a.[CreateUserId], a.[CreateUserName], a.[ModifyDate], a.[ModifyUserId],a.XMFZR, a.[ModifyUserName],isnull( b.FileName,'暂无') as FileName from PPAP_Content  a left join Base_CommonAccessory b on a.id=b.CommonId where a.mainid='{0}'", MainId);
               
            }
            else
            {
                strSql.Append(@"select * from PPAP_Content b
left join PPAP_Main a on b.mainid=a.id");
                parameter.Add(DbFactory.CreateDbParameter("@Name", "%" + keywords + "%"));
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}

