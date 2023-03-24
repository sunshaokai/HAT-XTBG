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
    public class HR_JBCXBll: RepositoryFactory<HR_JBCX>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "ITEM5";
            }
            sb.Append(@"
			  select  ITEM1, ITEM2, ITEM3,ITEM9,ITEM5,item5 as itemk5, REPLACE(ITEM4,':','：') as ITEM4,REPLACE(ITEM7,':','：') as  ITEM7,ITEM10,ITEM11,ITEM12,ITEM8,ITEM13,ITEM16,ITEM17,ITEM14 
from [10.2.50.27].FlowProd.[dbo].[ART00441551347556306ITEM57] ins where 1=1
");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and ITEM5>='{0}' ", Year.Replace('-', '/'));
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and ITEM5<='{0}'", playear.Replace('-', '/'));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and ITEM1 like '%{0}%'", keywords);
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
