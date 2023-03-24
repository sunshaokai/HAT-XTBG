//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.Entity;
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

namespace LeaRun.Business
{
    /// <summary>
    /// MFG_JBMKSub[MFG_JBMKSub]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.13 16:21</date>
    /// </author>
    /// </summary>
    public class MFG_JBMKSubBll : RepositoryFactory<MFG_JBMKSub>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            Type type = typeof(MFG_JBMKSub);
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
            sb.Append(" FROM MFG_JBMKSub WHERE 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND mainid = '{0}'", keywords);
            }
            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }
    }
}