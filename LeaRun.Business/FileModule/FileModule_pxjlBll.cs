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

namespace LeaRun.Business
{
    /// <summary>
    /// FileModule_pxjl[FileModule_pxjl]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.01.09 11:34</date>
    /// </author>
    /// </summary>
    public class FileModule_pxjlBll : RepositoryFactory<FileModule_pxjl>
    {

        public System.Data.DataTable GetPageList(string keywords,string versionmark, ref JqGridParam jqgridparam)
        {
            jqgridparam.sidx = "B_stattime";
            jqgridparam.sord = "desc";
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" 			select id,B_BM,B_SXRY,(select top 1 Code from Base_User where RealName=B_SXRY) Code,B_state,C_FS,(select top 1 p_pskc from FileModule_pxjhTo where mainid=bid ) p_pskc,
										(select top 1 p_pxkcmc from FileModule_pxjhTo where mainid=bid ) p_pxkcmc,
										(select top 1 P_ipdj from FileModule_pxjhTo where mainid=bid ) P_ipdj,B_stattime,B_endtime from FileModule_pxjhToo
										where 2=1+1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and B_SXRY like '%" + keywords + "%'");
            }
          
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}