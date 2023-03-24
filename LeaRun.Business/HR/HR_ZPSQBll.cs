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
    /// HR_ZPSQ[’–∆∏…Í«Î]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.14 14:18</date>
    /// </author>
    /// </summary>
    public class HR_ZPSQBll : RepositoryFactory<HR_ZPSQ>
    {
        public DataTable GetPageList(string departid, string zwmc, string FlowID, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName,f.wfsta,f.oid from HR_ZPSQ a left join Base_Department b on a.departid=b.DepartmentId 
 LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
"where 1=1 ");
            if (!string.IsNullOrEmpty(departid))
            {
                strSql.Append(@" AND departid = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(zwmc))
            {
                strSql.Append(@" AND zwmc like '%" + zwmc + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}