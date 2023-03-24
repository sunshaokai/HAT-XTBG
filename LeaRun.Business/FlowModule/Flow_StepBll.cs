using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Text;
using System.Linq;

namespace LeaRun.Business
{
    public class Flow_StepBll : RepositoryFactory<Flow_Form>
    {
        public DataTable GetList(string FormId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select *,fzsl=(select count(*) from flow_steprule where stepid=a.id) from Flow_Step a where 1=1 ");
            if (!string.IsNullOrEmpty(FormId))
            {
                strSql.Append(@" AND FormId = '" + FormId + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
