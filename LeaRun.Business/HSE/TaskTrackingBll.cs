using LeaRun.Entity.HSE;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.HSE
{
    public class TaskTrackingBll : RepositoryFactory<TaskTracking>
    {
        public System.Data.DataTable OfficeOrdData(string keywords, string Year,string playear, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select id,X_Name,X_Time,X_Date,X_XMFZR,X_FZRSH,X_CEOSH,createusername from TaskTracking where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and X_XMFZR like '%{0}%'", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
