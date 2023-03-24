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
    /// HR_Tax[税前后增减项]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.05 13:59</date>
    /// </author>
    /// </summary>
    public class HR_TaxBll : RepositoryFactory<HR_Tax>
    {
        public System.Data.DataTable OfficeOrdData(string year, string month, string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT id,Year,Month,Realname,Code,Date,DataType,Explain FROM HR_Tax  where 1=1 ");
            if (!string.IsNullOrEmpty(year))
            {
                sb.Append(@" and year='"+ year + "'");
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