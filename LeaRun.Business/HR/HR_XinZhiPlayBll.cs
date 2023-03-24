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
    public class HR_XinZhiPlayBll : RepositoryFactory<HR_XinZhiPlay>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year,string playear,string qjlx, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "ITEM35";
            }
            sb.Append(@"   select insid, case when PATINDEX('%（%' , ITEM50) > 0 then replace(SUBSTRING(ITEM50 ,PATINDEX('%（%' , ITEM50)+1,4),'）','') else item50 end as ITEM50,
  ITEM52,ITEM51,ITEM39,ITEM35+' '+ITEM13+'：'+item41 as ITEM35,ITEM18+' '+ITEM36+'：'+item32 as ITEM18,ITEM34,ITEM9,ITEM97 
  from   [10.2.50.27].FlowProd.[dbo].[ART00091374030279573_Ins] 
   where 1=1 and ITEM34 !='0' and ITEM35!='' and ITEM82 in ('主管审批通过','人事确认通过','人事确定餐补完成','代理人确认通过')");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and ITEM35>='{0}' ", Year.Replace('-','/'));
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and ITEM18<='{0}'", playear.Replace('-','/'));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and ITEM50 like'%{0}%'", keywords);
            }
            if (!string.IsNullOrEmpty(qjlx))
            {
                sb.AppendFormat(@" and ITEM39='{0}' ", qjlx);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
