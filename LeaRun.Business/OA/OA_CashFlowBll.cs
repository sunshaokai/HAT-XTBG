//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
namespace LeaRun.Business
{
    /// <summary>
    /// OA_CashFlow[OA_CashFlow]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.12.05 18:05</date>
    /// </author>
    /// </summary>
    public class OA_CashFlowBll : RepositoryFactory<OA_CashFlow>
    {
       
        public DataTable GetPageList(string year, string KeyValue, ref JqGridParam jqgridparam,string mouth,int taskState)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            sb.AppendFormat(@"select * from OA_CashFlow where 1=1 ");
            if (!string.IsNullOrEmpty(KeyValue))
            {
                sb.AppendFormat(@" and( Subclass like '%{0}%' or Budgetactual like '%{0}%'  or Largeclass like '%{0}%' or month like '%{0}%')", KeyValue);
            }
            if (!string.IsNullOrEmpty(year))
            {
                sb.AppendFormat(@" and year like  '%{0}%' ", year);
            }

           // mouth.Replace(, "");

          //  mouth.Replace
            ///6.4 加月份
            if (!string.IsNullOrEmpty(mouth)&& !string.IsNullOrEmpty(year))
            {
                sb.AppendFormat(@" and year like  '%{0}%'  and  month = {1}      ", year,mouth);
            }


            if (taskState != 0)
            {
                if (taskState == 1)
                {
                    sb.Append(" and Budgetactual= '预测'");
                }
                if (taskState == 2)
                {
                    sb.Append(" and Budgetactual= '实际'");
                }

            }




            //sb.Append("order by CAST(month as int) desc");
            DataTable list = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return list;
        }
    }
}