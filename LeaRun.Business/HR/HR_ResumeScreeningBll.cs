//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// HR_ResumeScreening[HR_ResumeScreening]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.05.31 13:10</date>
    /// </author>
    /// </summary>
    public class HR_ResumeScreeningBll : RepositoryFactory<HR_ResumeScreening>
    {
        public System.Data.DataTable OfficeOrdData(ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"    SELECT id, PostName,Leader,Code,Email ,CostCenter, DepartmentName FROM HR_ResumeScreening where 1=1 ");
        
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}