//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// 参建方信息
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 09:54</date>
    /// </author>
    /// </summary>
    public class PM_CustomerInfoBll : RepositoryFactory<PM_CustomerInfo>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();          
            strSql.Append(@" SELECT *   
                                      FROM      PM_CustomerInfo  WHERE 1=1 ");


          
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (cname LIKE @keyword
                                    OR ccode LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}