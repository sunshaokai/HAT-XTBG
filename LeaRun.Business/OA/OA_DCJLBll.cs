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
    /// OA_DCJL[µ÷²é¼ÇÂ¼]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.25 10:01</date>
    /// </author>
    /// </summary>
    public class OA_DCJLBll : RepositoryFactory<OA_DCJL>
    {
        public DataTable GetPageList(string state, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.id,a.title ,b.username, b.djsj,b.result,b.state  from oa_wjdc a left join oa_dcjl b on a.id=b.wjid where a.userid like '%" + userId + "%'");
            if (!string.IsNullOrEmpty(state))
            {
                strSql.Append(@" and a.state='"+ state +"'");
            }
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
        public DataTable GetPageList(string wjdcid, string state, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select a.*  from oa_wjdc a left join oa_dcjl b on a.id=b.wjid where a.userid like '%" + userId + "%'");
            if (!string.IsNullOrEmpty(state))
            {
                strSql.Append(@" and a.state='" + state + "'");
            }
            if (!string.IsNullOrEmpty(wjdcid))
            {
                strSql.Append(@" and a.id='" + wjdcid + "'");
            }
            DataTable ListData = Repository().FindTableBySql(strSql.ToString());
            return ListData;
        }
    }
}