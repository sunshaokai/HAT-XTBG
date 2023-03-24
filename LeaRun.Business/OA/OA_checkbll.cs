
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
    public class OA_checkbll : RepositoryFactory<进料检验清单>
    {

        public DataTable Getdata(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from 进料检验清单 where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
               // sb.AppendFormat(@" and (SupplierName like '%{0}%' or SupplierCode like '%{0}%' or ItemName like '%{0}%' or LeadTime like '%{0}%' or Fuel like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
 