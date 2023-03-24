//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_LCDJ[¿Ô≥Ãµ«º«]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.05 16:00</date>
    /// </author>
    /// </summary>
    public class OA_LCDJBll : RepositoryFactory<OA_LCDJ>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_LCDJ where 1=1 and createuserid='" + UserId + "' ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wcdbh like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}