using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.OA
{
    public class OfficeSuppliesBll: RepositoryFactory<OfficeSupplies>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year,string playear, ref JqGridParam jqgridparam)
        {
            jqgridparam.sidx = "BGTime";
            jqgridparam.sord = "desc";
            string Iscode = ManageProvider.Provider.Current().DepartmentCode;
            string Isid = ManageProvider.Provider.Current().Code;
           
            string sqls = "";
            if (Isid== "20449" || Isid=="admin")
            {
                
            }
            else
            {
                if (Iscode != "")
                {
                    sqls = "and stu like '%" + Iscode + "%' ";
                }
            }
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select 
id,BGrequestNo,BGTime,BGName,BGdemand,BGCostcenter,BGMonthlybudget,ZGState from (
select  * from (
select a.Id,a.BGrequestNo,a.BGTime,a.BGName,a.BGdemand,a.BGCostcenter,a.BGMonthlybudget,a.ZGState,(select code+'|'  from Base_Department where Manager=(
select distinct top 1 Manager from Base_Department where Code=a.BGCostcenter
) For XML PATH('')) as stu  from OfficeSupplies a 
) t where 1=1  {0}  
) a  where 1=1 ", sqls);
            if (!string.IsNullOrEmpty(Year))
            {
                sb.AppendFormat(@" and BGTime>='{0}' ",Year);
            }
            if (!string.IsNullOrEmpty(playear))
            {
                sb.AppendFormat(@" and BGTime<='{0}'",playear);
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and BGName like '%{0}%'",keywords);
            }
            
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
