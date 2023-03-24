//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// DE_Drawing[DE_Drawing]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.10.17 13:48</date>
    /// </author>
    /// </summary>
    public class DE_DrawingBll : RepositoryFactory<DE_Drawing>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"
 select a.*,b.FileName,b.FilePath,c.FileName as qzName,c.FilePath as qzPath from DE_Drawing a
                                  left join Base_CommonAccessory b on a.id=b.CommonId
left join Base_CommonAccessory c on (a.id+'-1')=c.CommonId
                                  where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and name like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}