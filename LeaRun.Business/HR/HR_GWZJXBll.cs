using LeaRun.Entity.HR;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.HR
{
    public class HR_GWZJXBll : RepositoryFactory<HR_GWZJXBll>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select Id,RealName,Code,frequency,CONVERT(varchar(100), Date, 23) as Date from HR_GWZJX where 1=1 ");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and Date>='{0}' ", Year);
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and Date<='{0}'", playear);
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and RealName='{0}'", keywords);
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable OfficeOrdData10(string keywords, string mouth, string playear, JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"select Id,S_ZGZH,S_ZGXM,S_YJG,S_HJRQ,S_HJNY from FundDetails where 1=1 ");
            if (mouth != "==请选择月份==" && mouth != null)
            {
                sb.AppendFormat(@" and  S_HJNY like '%" + playear + "." + mouth + "%' ");
            }
            if (playear != "==请选择年份==" && playear != null)
            {
                sb.AppendFormat(@" and  S_HJNY like '%" + playear + "%' ");
            }
            if (keywords != "" && keywords != null)
            {
                sb.AppendFormat(@" and  S_ZGXM like '%" + keywords + "%' ");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable OfficeOrdData11(string keywords, JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"select id,S_GRBH,S_XM,S_ZJHM,S_JFQSNY,S_JFZZNY,S_YLJFJS,S_YLDWJ,S_YLGRJ,S_YLDWJH,S_YLGRJH,S_SYDWJ,S_SYGRJ,S_GSDWJ,S_SYJ,S_GRXJ,S_GRJL,S_GSJL from Detailsecurity where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(" and S_JFQSNY='" + keywords + "'");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable OfficeOrdData12(string keywords,string isnf, JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            

            sb.AppendFormat(@"select id,G_Name,G_ZZLX,G_ZJHM,G_SKSSQQ,G_SKSSQZ,G_LJYBSG from Base_GRSDs where 1=1  ");
            if (!string.IsNullOrEmpty(keywords) && keywords != "==请选择==")
            {
                sb.Append(" and G_SKSSQQ like '%" + keywords + "-01%'");
            }
            if (!string.IsNullOrEmpty(isnf) && isnf != "==请选择==")
            {
                sb.Append(" and G_SKSSQQ like '%" + isnf + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
