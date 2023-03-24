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
    /// WX_UserInfo[微信用户表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.10.23 09:25</date>
    /// </author>
    /// </summary>
    public class WX_UserInfoBll : RepositoryFactory<WX_UserInfo>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from WX_UserInfo where 1=1 ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  (mobile like '%" + keywords + "%' or  name like '%" + keywords + "%' or  userid like '%" + keywords + "%' or  email like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}