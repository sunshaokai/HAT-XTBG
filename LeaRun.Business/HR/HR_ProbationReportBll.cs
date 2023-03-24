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
    /// HR_ProbationReport[HR_ProbationReport]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.17 13:55</date>
    /// </author>
    /// </summary>
    public class HR_ProbationReportBll : RepositoryFactory<HR_ProbationReport>
    {
        public DataTable GableProbationReport(string keywords, ref JqGridParam jqgridparam)
        {

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            string Iscode = ManageProvider.Provider.Current().Code;
            string Cost = ManageProvider.Provider.Current().DepartmentCode;
            string Isid = ManageProvider.Provider.Current().UserId;
            if (Iscode == "admin"|| Iscode == "20472")
            {
                sb.Append(@"select * from  HR_ProbationReport  where 1=1  ");
            }
            else
            {
                sb.Append(@"
select  b.CostCenter,b.userid,a.*   from  HR_ProbationReport   a

left join Base_User b on a.Name=b.RealName   where  CostCenter='" + Cost + "' and  userid='"+ Isid + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or Code like '%{0}%' or Department like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}