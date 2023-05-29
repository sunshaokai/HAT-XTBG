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
    /// OA_DLRSD[流程代理人]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.18 10:33</date>
    /// </author>
    /// </summary>
    public class OA_DLRSDBll : RepositoryFactory<OA_DLRSD>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select *,dllcname=(select name from flow_form where id=dllc) from OA_DLRSD where 1=1 and createuserid='" + UserId+"' ");
         
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  username like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}