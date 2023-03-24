//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Flow_FormAttr[Flow_FormAttr]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 09:13</date>
    /// </author>
    /// </summary>
    public class Flow_FormAttrBll : RepositoryFactory<Flow_FormAttr>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from Flow_FormAttr where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND title like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
      

        public DataTable FindFormAttrByType(string TypeName)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from Flow_FormAttr where 1=1 ");
            if (!string.IsNullOrEmpty(TypeName))
            {
                strSql.Append(@" AND typeid = '" + TypeName + "'");
            }
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }

       
    }
}