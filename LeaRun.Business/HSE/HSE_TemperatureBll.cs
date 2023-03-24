using LeaRun.Entity.HSE;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.HSE
{
    public class HSE_TemperatureBll : RepositoryFactory<HSE_Temperature>
    {
        public DataTable GetDataTemperature(string keywords, string workdate, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from HSE_Temperature where 1=1 ");
            if (!string.IsNullOrEmpty(workdate))
            {
                sb.AppendFormat(@" and workdate='{0}' ", workdate);
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (code like '%{0}%' or username like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable GetDataTable(string KeyValue, string WorkDate)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from HSE_Temperature where 1=1 ");
            if (!string.IsNullOrEmpty(WorkDate))
            {
                sb.AppendFormat(@" and workdate='{0}' ", WorkDate);
            }
            if (!string.IsNullOrEmpty(KeyValue))
            {
                sb.AppendFormat(@" and (code like '%{0}%' or username like '%{0}%')", KeyValue);
            }
            return Repository().FindTableBySql(sb.ToString());
        }
    }
}
