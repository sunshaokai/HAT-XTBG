using LeaRun.DataAccess;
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
    public class HR_DBCZBll : RepositoryFactory<HR_DBCZ>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year, string playear, ref JqGridParamDataAccess jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(jqgridparam.sidx))
            {
                jqgridparam.sidx = "ITEM18";
            }
            sb.AppendFormat(@"select *,case when item15=0 then DATEDIFF(DAY,ITEM18,ITEM19)+1 else item15 end as ITEM14 from (
select *,(select count(*) from myoa.dbo.S_HR_CheckRecord where checkdate >= (case when ITEM13 ='晚班' then dateadd(day,1,ITEM18) else ITEM18 END)
 AND CHECKDATE<=(case when ITEM13 ='晚班' then dateadd(day,1,ITEM19) else ITEM19 END) AND CHECKCODE='0'+RIGHT('20373',4)) as item15 from (
select insid,ITEM1, ITEM2, ITEM3,ITEM9,case when ITEM18<='{1}' then '{1}' else ITEM18  end as ITEM18 ,case when  ITEM19>='{0}' then '{0}' else ITEM19  end as ITEM19,ITEM11,ITEM13,ITEM21,ITEM20
 from [dbo].ART00431513689487644ITEM2 ins where InsID not in(
select InsID from [dbo].ART00431513689487644_Ins where (item19<'{1}' or item18>'{0}'))) t) m
where 1=1  ", playear.Replace('-','/'),Year.Replace('-','/'));
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and ITEM1 like '%{0}%'", keywords);
            }

            return DataFactory.Database("eFlow_SqlServer").FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
