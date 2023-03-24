//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// HR_YGPX[Ô±¹¤ÅàÑµ¼ÇÂ¼]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 10:50</date>
    /// </author>
    /// </summary>
    public class HR_YGPXBll : RepositoryFactory<HR_YGPX>
    {
        public DataTable GetPageList(string year, string month, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.* from HR_YGPX a where 1=1 ");
            
            if (!string.IsNullOrEmpty(year) && year != "null")
            {
                strSql.Append(@" AND year = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(month) && month != "null")
            {
                strSql.Append(@" AND month = '" + month + "'");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}