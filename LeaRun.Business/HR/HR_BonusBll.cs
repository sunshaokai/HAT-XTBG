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
    public class HR_BonusBll : RepositoryFactory<HR_BonusBll>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select Id,RealName,Code,Bonus,CONVERT(varchar(100), Date, 23) as Date,BonusProject from HR_Bonus where 1=1 ");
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
    }
}
