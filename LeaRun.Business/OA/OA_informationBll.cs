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
    /// OA_information[OA_information]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.27 12:56</date>
    /// </author>
    /// </summary>
    public class Base_informationBll : RepositoryFactory<Base_information>
    {

        public DataTable GetxxbLiet(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from Base_information where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Systemnumber like '%{0}%' or Systemname like '%{0}%' or Systemnotes like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetxxbLietlabe(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from Base_information where 1=1");
            return Repository().FindTableBySql(sb.ToString());
        }
    }
}