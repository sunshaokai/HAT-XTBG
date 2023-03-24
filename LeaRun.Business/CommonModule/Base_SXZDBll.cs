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
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Base_SXZD[Base_SXZD]
    /// </summary>
    public class Base_SXZDBll : RepositoryFactory<Base_SXZD>
    {
        public List<Base_SXZD> GetList(string type)
        {

            StringBuilder WhereSql = new StringBuilder();
            WhereSql.Append(@" and stype = '" + type + "' ORDER BY sort ASC");
            return Repository().FindList(WhereSql.ToString());
        }

        public DataTable GetTable(string type, string fl)
        {
            string sql = "select * from Base_SXZD where stype=" + type + " ";
            if (!string.IsNullOrEmpty(fl))
            {
                sql += " and parentid='" + fl + "'";
            }
            sql += "ORDER BY sort ASC";
            return Repository().FindTableBySql(sql.ToString());
        }
    }
}