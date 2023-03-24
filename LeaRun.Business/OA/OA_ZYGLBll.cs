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
    /// OA_ZYGL[OA_ZYGL]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.03 11:44</date>
    /// </author>
    /// </summary>
    public class OA_ZYGLBll : RepositoryFactory<OA_ZYGL>
    {
        public DataTable GetPageList(string startTime, string endTime, string classification, ref JqGridParam jqgridparam)
        {
            jqgridparam.sidx = "date";
            jqgridparam.sord = "desc";
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from OA_ZYGL where 1=1   ");
            if (!string.IsNullOrEmpty(startTime) && startTime != "")
            {
                strSql.Append(@" AND date >= '" + startTime + "'");
            }
            if (!string.IsNullOrEmpty(endTime) && endTime != " 23:59:59")
            {
                strSql.Append(@" AND date <= '" + endTime + "'");
            }
            if (!string.IsNullOrEmpty(classification)) {
                strSql.Append(@" AND classification = '"+classification+"'");
            }
          
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}