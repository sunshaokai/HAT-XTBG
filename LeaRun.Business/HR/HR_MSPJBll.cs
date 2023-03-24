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
    /// HR_MSPJ[HR_MSPJ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.01 13:45</date>
    /// </author>
    /// </summary>
    public class HR_MSPJBll : RepositoryFactory<HR_MSPJ>
    {
        public DataTable GetMsPjData(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from HR_MSPJ where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or ApDepartment like '%{0}%' or Source like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}