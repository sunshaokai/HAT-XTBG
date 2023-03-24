using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Business.QA
{
    public class 工装汇总Bll : RepositoryFactory<工装汇总>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT * FROM 工装汇总 WHERE 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND 日期 = '{0}'", keywords);
            }
            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
            return List;
        }
        public DataTable ZXGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT * FROM QA_尺寸要求表 WHERE 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND 件码 like '%{0}%'", keywords);
            }
            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
            return List;
        }
    }
}
