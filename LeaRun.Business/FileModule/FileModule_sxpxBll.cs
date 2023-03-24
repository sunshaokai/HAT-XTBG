//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;
using System.Text;


namespace LeaRun.Business
{
    /// <summary>
    /// FileModule_sxpx[FileModule_sxpx]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.02.24 11:22</date>
    /// </author>
    /// </summary>
    public class FileModule_sxpxBll : RepositoryFactory<FileModule_sxpx>
    {

        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select  *  from FileModule_sxpx where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and name like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}