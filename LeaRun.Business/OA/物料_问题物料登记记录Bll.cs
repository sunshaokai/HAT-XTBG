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
    public class 物料_问题物料登记记录Bll : RepositoryFactory<物料_问题物料登记记录>
    {

        public DataTable GetJsonList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from 物料_问题物料登记记录 where 生产计划ID='"+ keywords + "'");
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
