//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_ZWDJ[职位等级]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.27 11:20</date>
    /// </author>
    /// </summary>
    public class OA_ZWDJBll : RepositoryFactory<OA_ZWDJ>
    {
        public DataTable GetPageList(string keywords,string type, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,b.FullName as typename from OA_ZWDJ a 
left join Base_DataDictionaryDetail b on a.type=b.Code
left join Base_DataDictionary c on b.DataDictionaryId = c.DataDictionaryId where c.Code='PostCategory' ");

            if (!string.IsNullOrEmpty(type))
            {
                strSql.Append(@" and a.type='"+type+"' ");
            }

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  ( zw like '%" + keywords + "%' or  zj like '%" + keywords + "%' or  typeremark like '%" + keywords + "%' or  xctype like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}