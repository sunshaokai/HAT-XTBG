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
    /// OA_KeyWord[OA_KeyWord]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.03.20 17:00</date>
    /// </author>
    /// </summary>
    public class OA_KeyWordBll : RepositoryFactory<OA_KeyWord>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_KeyWord where 1=1  ");
           
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (username like '%" + keywords + "%' or keyword like '%" + keywords + "%' )");
            }
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(@" and createuserid='" + ManageProvider.Provider.Current().UserId + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}