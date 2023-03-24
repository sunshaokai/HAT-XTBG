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
    /// MFG_JBMK[MFG_JBMK]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.13 16:19</date>
    /// </author>
    /// </summary>
    public class MFG_JBMKBll : RepositoryFactory<MFG_JBMK>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            Type type = typeof(MFG_JBMK);
            PropertyInfo[] props = type.GetProperties();
            string sql = string.Format(@"if not exists (select * from mfg_jbmk where jbrq='{0}')
begin
	insert into mfg_jbmk
	select newid(),'{0}','°×','','','','','','',''
	UNION
	select newid(),'{0}','ÖÐ','','','','','','',''
	UNION
	select newid(),'{0}','Ò¹','','','','','','',''
end
", DateTime.Now.ToShortDateString());
            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
            sb.Append(@"SELECT ");
            for (int i = 0; i < props.Length; i++)
            {
                sb.Append(props[i].Name);
                if (i < props.Length - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append(" FROM MFG_JBMK WHERE 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND jbrq = '{0}'", keywords);
            }
            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }
    }
}