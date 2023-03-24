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
    /// Flow_StepRule[Flow_StepRule]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.19 10:15</date>
    /// </author>
    /// </summary>
    public class Flow_StepRuleBll : RepositoryFactory<Flow_StepRule>
    {
        public DataTable GridPageListJson(string StepId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select *,attrname=(select title from Flow_FormAttr where id=a.AttrId),nextstepname=(select name from Flow_Step where id=a.NextStep) from Flow_StepRule a where 1=1 ");
            if (!string.IsNullOrEmpty(StepId))
            {
                strSql.Append(@" AND StepId = '" + StepId + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}