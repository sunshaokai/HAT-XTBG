using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.OA
{
    public class 问卷_答卷Bll: RepositoryFactory<问卷_答卷>
    {
        public DataTable GetJsonList(ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select dj.*,t.问卷名称 from 问卷_问卷 t
inner join 问卷_答卷 dj on dj.问卷ID = t.问卷ID");
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
