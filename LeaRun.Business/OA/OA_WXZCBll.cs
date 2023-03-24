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
    /// OA_WXZC[OA_WXZC]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.21 15:46</date>
    /// </author>
    /// </summary>
    public class OA_WXZCBll : RepositoryFactory<OA_WXZC>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_WXZC where 1=1  ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (softname like '%" + keywords + "%' or softcomment like '%" + keywords + "%' or keeper like '%" + keywords + "%')");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}