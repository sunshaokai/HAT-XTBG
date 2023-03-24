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
    /// OA_GDZCFS[电脑周边资产]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.25 08:59</date>
    /// </author>
    /// </summary>
    public class OA_GDZCFSBll : RepositoryFactory<OA_GDZCFS>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_GDZCFS where 1=1  ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (sbmc like '%" + keywords + "%' or zcbh like '%" + keywords + "%' or bgrname like '%" + keywords + "%')");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}