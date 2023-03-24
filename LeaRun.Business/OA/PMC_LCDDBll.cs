//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;
using LeaRun.Entity.FileModule;

namespace LeaRun.Business
{
    /// <summary>
    /// FileModule_pxjh[FileModule_pxjh]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.01.08 09:31</date>
    /// </author>
    /// </summary>
    public class PMC_LCDDBll : RepositoryFactory<PMC_LCDDList>
    {
        public System.Data.DataTable GetPageList(string keywords,string yue, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select * from  PMC_LCDDList where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and ghd like '%" + keywords + "%'");
            }
            if (!string.IsNullOrEmpty(yue))
            {
                sb.Append(@" and time = '"+ yue + "'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
      
    }

}