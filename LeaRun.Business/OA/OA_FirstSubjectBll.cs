//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_FirstSubject[OA_FirstSubject]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 13:35</date>
    /// </author>
    /// </summary>
    public class OA_FirstSubjectBll : RepositoryFactory<OA_FirstSubject>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from OA_FirstSubject where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and FirstSubjects like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}