using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LeaRun.Business.MFG
{
    public class T_Crib_CellBll : RepositoryFactory<T_Crib_Cell>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            Type type = typeof(T_Crib_Cell);
            PropertyInfo[] props = type.GetProperties();

            sb.Append(@"SELECT ");
            for (int i = 0; i < props.Length; i++)
            {
                sb.Append(props[i].Name);
                if (i < props.Length - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append(" FROM [10.2.50.27].[MYOA].[dbo].[T_Crib_Cell] WHERE 1=1");
            sb.Append(" AND StoreId = '3' AND Marks = '1'");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND CellCode = '{0}'", keywords);
            }
            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }
    }
}
