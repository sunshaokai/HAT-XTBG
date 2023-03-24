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
    /// HR_PayHD[HR_PayHD]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.06 16:30</date>
    /// </author>
    /// </summary>
    public class HR_PayHDBll : RepositoryFactory<HR_PayHD>
    { 
        public DataTable GetgzhdData(string keywords, string offer ,ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (offer!="" && offer!=null)
            {
                sb.Append(@" select * from HR_PayHD where 1=1 and offer='" + offer + "'");
            }
            else
            {
                sb.Append(@" select * from HR_PayHD  where offer is null  and 1=1 ");
            } 
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or sex like '%{0}%' or Position like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}