using LeaRun.Entity.HSE;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.HSE
{
    public class RiskAssessmentBll : RepositoryFactory<RiskAssessment>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year,string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select id,T_BM,T_SBXZ,T_HSERy,T_GWMC,T_PZR,T_TIME,T_BBH,T_GWMS,T_XGYY from RiskAssessment where 1=1 ");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and T_TIME>='{0}' ", Year);
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and T_TIME<='{0}'", playear);
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and T_BM like '%{0}%'", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public System.Data.DataTable OfficeOrdDataS(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from HES_安全应急点检记录 where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and 日期='{0}' ", keywords);
            }
          
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
