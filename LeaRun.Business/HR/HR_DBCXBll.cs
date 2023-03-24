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
    public class HR_DBCXBll : RepositoryFactory<HR_DBCX>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, string issf, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "ITEM5";
            }
            sb.Append(@" 
select 
ITEM1, ITEM2, ITEM3,ITEM9,ITEM5,REPLACE(ITEM4,':','：') as ITEM4,REPLACE(ITEM7,':','：') as  ITEM7,
ITEM10,ITEM11,ITEM12,REPLACE(ITEM19,':','：') as ITEM19,REPLACE(ITEM20,':','：') as ITEM20,ITEM8,
ITEM13,ITEM16,ITEM17,ITEM14 ,issf,case when item19<='12:00' and item20>='12:30' then '0' else  '1' end as  cbfy
 from [10.2.50.27].FlowProd.[dbo].[ART00421513684172713ITEM57] ins where 1=1 ");
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and ITEM11>='{0}' ", Year.Replace('-', '/'));
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and ITEM11<='{0}'", playear.Replace('-', '/'));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and ITEM1 like '%{0}%'", keywords);
            }
            if (!string.IsNullOrEmpty(issf))
            {
                if (issf=="1")
                {
                    sb.AppendFormat(@"and issf ='{0}'", issf);
                }
                else
                {
                    sb.AppendFormat(@"and issf is null");
                }
               
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public System.Data.DataTable OfficeOrdDataNew(string keywords, string Year, string playear, string issf, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "ITEM11";
            }
            sb.Append(string.Format(@" select ITEM1, ITEM2, ITEM3,ITEM9,ITEM5,REPLACE(ITEM4,':','：') as ITEM4,
 REPLACE(ITEM7,':','：') as  ITEM7,ITEM10,ITEM11,ITEM12,REPLACE(ITEM19,':','：') as ITEM19,
  case when DATEDIFF(HOUR, '2019-04-01 '+REPLACE(kqsj,'：',':'), '2019-04-01 '+REPLACE(jssj,'：',':')) >=5 then '0' else '1' end as cbfy,
 REPLACE(ITEM20,':','：') as ITEM20,ITEM8,ITEM13,ITEM16,ITEM17,ITEM14,kqsj,jssj,issf,
 DATEDIFF(HOUR, '2019-04-01 '+REPLACE(kqsj,'：',':'), '2019-04-01 '+REPLACE(jssj,'：',':')) hs from (
  select *,(select top 1 startTime from  [10.2.50.27].MYOA.[dbo].S_HR_CheckRecord where CheckCode=stuff(ITEM2,1,1,00)  and REPLACE( CheckDate,'-','/')=item11) as kqsj,
  (select top 1 endTime from  [10.2.50.27].MYOA.[dbo].S_HR_CheckRecord where CheckCode=stuff(ITEM2,1,1,00)  and REPLACE( CheckDate,'-','/')=item11) as jssj
              from [10.2.50.27].FlowProd.[dbo].[ART00421513684172713ITEM57] ins
			   where 1=1 ) m where 1=1 and ITEM12<>'0'
			  and REPLace(item11,'/','-')>='{0}' and REPLace(item11,'/','-')<='{1}'", Year, playear));
           
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and ITEM1 like '%{0}%'", keywords);
            }
            if (!string.IsNullOrEmpty(issf))
            {
                if (issf == "1")
                {
                    sb.AppendFormat(@"and issf ='{0}'", issf);
                }
                else
                {
                    sb.AppendFormat(@"and issf is null");
                }

            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
