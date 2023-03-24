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
using LeaRun.Entity.FileModule;

namespace LeaRun.Business
{
    /// <summary>
    /// FileModule_pxjh[FileModule_pxjh]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.01.08 09:31</date>
    /// </author>
    /// </summary>
    public class FileModule_ExceBll : RepositoryFactory<FileModule_Exce>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select * from  FileModule_Exce where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and name like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListA(string keywords, string bm, string ry, string zb, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select * from (select CreateDate,CreateUserName,(select top 1 DepartmentName from Base_User where RealName= a.CreateUserName) depname,abstracts,FileName,
 case when groups='1' then 'CW加工' when groups='2' then 'SWA加工' when groups='3' then 'ALL' when groups='4' then '新人培训' else '' end groups,task1,task2 
				from  FileModule_file a ) t where 1=1 and task1 is not null");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and (CreateDate like '%" + keywords + "%' or depname like '%" + keywords + "%'or CreateUserName like '%" + keywords + "%'or groups like '%" + keywords + "%' ) ");
            }
            if (!string.IsNullOrEmpty(bm))
            {
                sb.Append(@"  and CreateDate>='" + bm + "' and CreateDate<='" + ry + "'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListB(string keywords, string bm, string ry, string xmbh, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"  	select B_stattime,B_BM,B_SXRY,K_bh,'0.5H' sc,C_FS,dateadd(minute,30,B_sqstatime) endtime,P_pxkcms from FileModule_pxjhTo a
	left join FileModule_pxjhToo b on a.id=b.mainid
	left join FileModule_pxjh c on a.bid=c.id  where B_stattime is not null  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and (B_BM like '%" + keywords + "%' or B_SXRY like '%" + keywords + "%' or k_bh like '%" + keywords + "%') and  B_stattime>='" + bm + "' ");
            }
            if (!string.IsNullOrEmpty(bm))
            {
                sb.Append(@" and  B_stattime>='" + bm + "' and  B_stattime<='" + ry + "'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListC(string keywords, string yg, string kczsb, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" 	select * from FileModule_Exce where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and (name like '%" + keywords + "%' or departname like '%" + keywords + "%' or czsb like '" + keywords + "')");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable SJSPMCData(string type, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string tsl="62044f2f-5c28-43f2-acb2-232352a41316";
            if (type=="SWA")
            {
                tsl="62044f2f-5c28-43f2-acb2-232352a41316";
            }else
            {
                   tsl="d127cff5-9e63-4ff3-b3cc-beda7c6201ff";
            }
            sb.AppendFormat(@"select * from Base_DataDictionaryDetail where DataDictionaryId ='{0}' ", tsl);


            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }

}