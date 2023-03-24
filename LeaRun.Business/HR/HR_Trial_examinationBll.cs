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
    /// HR_Trial_examination[HR_Trial_examination]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.12 16:44</date>
    /// </author>
    /// </summary>
    public class HR_Trial_examinationBll : RepositoryFactory<HR_Trial_examination>
    {
        public DataTable GableTrial(string keywords, ref JqGridParam jqgridparam) 
        {
            string Iscode = ManageProvider.Provider.Current().Code;
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            if (Iscode == "admin")
            {
                sb.Append(@"select * from  HR_Trial_examination  where 1=1  ");
            }
            else
            {
                sb.Append(@"select * from  HR_Trial_examination  where 1=1 ");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or EIDNo like '%{0}%' or Department like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}