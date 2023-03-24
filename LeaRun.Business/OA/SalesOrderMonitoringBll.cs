using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.OA
{
    public class SalesOrderMonitoringBll: RepositoryFactory<SalesOrderMonitoring>
    {
        public DataTable SalesOrdData(string keywords, ref JqGridParam jqgridparam)
        {
            jqgridparam.sidx = "ordertime";
            jqgridparam.sord = "desc";
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from SalesOrderMonitoring where 1=1 and (  ModifyUserName<>'2' or ModifyUserName is null) ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (SupplierName like '%{0}%' or SupplierCode like '%{0}%' or ItemName like '%{0}%' or LeadTime like '%{0}%' or Fuel like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
