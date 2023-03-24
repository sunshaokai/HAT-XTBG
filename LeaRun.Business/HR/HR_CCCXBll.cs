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
    public class HR_CCCXBll : RepositoryFactory<HR_CCCX>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "ITEM282";
            }
            sb.Append(@" SELECT InsID,ITEM312,ITEM17,ITEM304,ITEM282,ITEM283,ITEM44+' '+ITEM47 as as14 from [10.2.50.27].FlowProd.[dbo].[ART00001383612200430_Ins] WHERE ITEM2 <> 'true'  ");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and ITEM282>='{0}' ", Year.Replace('-', '/'));
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and ITEM283<='{0}'", playear.Replace('-', '/'));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and ITEM312 like '%{0}%'", keywords);
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
