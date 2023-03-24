//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;
using System.Text;
using System;

namespace LeaRun.Business
{
    /// <summary>
    /// ISS_Skype[ISS_Skype]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.02.17 11:20</date>
    /// </author>
    /// </summary>
    public class ISS_SkypeBll : RepositoryFactory<ISS_Skype>
    {

        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select  *  from ISS_Skype where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and username like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable SysGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select  *  from Sys_协同邮件公共表 where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and 邮件名称 like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public System.Data.DataTable FSGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select  *  from FS_切削液登记表 where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and (分类 like '%" + keywords + "%' or 日期 like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable FSGetPageListST(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select  *  from QA_检查报告 where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and  工单号 like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from MFG_生产刷卡表 where 1=1 and createtime='" + DateTime.Now.ToString("yyyy-MM-dd") + "' ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and ( deivename '%" + keywords + "%' or  sbbh '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable ZDGetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from ISS_自动更新表 where 1=1  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and ( 系统名称 '%" + keywords + "%' or  程序集 '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public System.Data.DataTable QAGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from CRK_主表 where 1=1  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and  料盘号 '%" + keywords + "%'  ");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable QAGetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"  select *,(select 尺寸要求 from QA_尺寸要求表 where 工序=gx and 尺寸号=xh) ccyq,
(select 尺寸最大值 from QA_尺寸要求表 where 工序=gx and 尺寸号=xh) zdz,
(select 尺寸最小值 from QA_尺寸要求表 where 工序=gx and 尺寸号=xh) zxz   from (
select *,(select gx from CRK_主表 b where b.id= a.sid) gx from CRK_子表 a ) t where 1=1 and sid='" + keywords + "' ");

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }



}