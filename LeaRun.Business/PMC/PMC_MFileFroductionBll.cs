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
    /// PMC_MFileFroduction[PMC_MFileFroduction]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.09.11 11:11</date>
    /// </author>
    /// </summary>
    public class PMC_MFileFroductionBll : RepositoryFactory<PMC_MFileFroduction>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from PMC_MFileFroduction  where 1=1");
            //if (!string.IsNullOrEmpty(keywords))
            //{
            //    sb.AppendFormat(@" and X_XMFZR like '%{0}%'", keywords);
            //}
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
