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
    public class HR_GWWCBll : RepositoryFactory<HR_GWWC>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "item33";
            }
            sb.Append(@"  select a.ITEM6 as item1,a.item54 as item2,a.item55, ITEM113 as item3,a.item46+'：'+ a.item48 as item424, a.item50+'：'+ a.item52 as item4,a.item33,
  case when ('2019-04-01 '+a.item46+':'+ a.item48) >='2019-04-01 12:30' or ('2019-04-01 '+a.item50+':'+ a.item52) <= '2019-04-01 12:00' then '0' else '1' end as item5,isnull( b.item43,0) as item43
   from [10.2.50.27].FlowProd.[dbo].[ART00191428915005800_Ins] a
  left join [10.2.50.27].FlowProd.[dbo].[ART00361547694259986_Ins] b on a.item6=b.item86 
   left join [10.2.50.27].FlowProd.[dbo].[ART00351547692453069_Ins] c on a.item6=c.item102
   WHERE a.ITEM106 <> 'true' AND (a.ITEM9 = '人事处理完毕' or b.item88='私车公用行政处理完成' or b.item88='流程结束' or c.item115='公务车行政审批结束')
 ");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and a.item33>='{0}' ", Year.Replace('-','/'));
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and a.item33<='{0}'", playear.Replace('-','/'));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and a.item54 like'%{0}%'", keywords);
            }
            
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
