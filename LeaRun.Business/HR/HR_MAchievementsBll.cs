//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;


namespace LeaRun.Business
{
    /// <summary>
    /// HR_MAchievements[HR_MAchievements]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.06 16:25</date>
    /// </author>
    /// </summary>
    public class HR_MAchievementsBll : RepositoryFactory<HR_MAchievements>
    {
        public DataTable GableMAchievements(string keywords, ref JqGridParam jqgridparam) {

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from  HR_MAchievements  where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or Position like '%{0}%' or Code like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
      

    }
} 
}