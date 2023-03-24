//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// HR_RYJT[人员借调费用]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.10 18:21</date>
    /// </author>
    /// </summary>
    public class HR_RYJTBll : RepositoryFactory<HR_RYJT>
    {
        public System.Data.DataTable OfficeOrdData(string year, string month, string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT  Id,Year,Month,Code,BorrowCode,RealName,WorkingDays ,SecondmentDays,TaxableWages,SocialSecurity ,AccumulationFund ,Total ,LoanFee FROM HR_RYJT  where 1=1");
            if (!string.IsNullOrEmpty(year))
            {
                sb.Append(@" and year='" + year + "'");
            }
            if (!string.IsNullOrEmpty(month))
            {
                sb.Append(@" and month='" + month + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and Realname like '%" + keywords + "%'");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}