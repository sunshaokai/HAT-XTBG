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
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_JKSJ[OA_JKSJ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.12 13:34</date>
    /// </author>
    /// </summary>
    public class OA_JKSJBll : RepositoryFactory<OA_JKSJ>
    {
        public DataTable JKSJF(string keywords, string fwqjkType, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            if (fwqjkType == null)
            {
                sb.Append(@"select * from OA_JKSJ where 1=1");
            }
            else if (fwqjkType == "")
            {
                sb.Append(@"select * from OA_JKSJ where 1=1");
            }
            else
                sb.Append(string.Format(@"select * from OA_JKSJ where fwqjkType ='{0}'", fwqjkType));

            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (ptname like '%{0}%' or ptip like '%{0}%' or starttime like '%{0}%' or endtinme like '%{0}%' or timeconsuming like '%{0}%' or state like '%{0}%')", keywords);
            }
            return DataFactory.Database().FindTableBySql(sb.ToString());
        }
    }
}