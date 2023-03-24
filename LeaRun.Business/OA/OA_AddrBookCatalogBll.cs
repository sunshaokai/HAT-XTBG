//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_AddrBookCatalog[OA_AddrBookCatalog]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.22 14:31</date>
    /// </author>
    /// </summary>
    public class OA_AddrBookCatalogBll : RepositoryFactory<OA_AddrBookCatalog>
    {
        public DataTable GetPageList(string AbcCatalog, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from [dbo].[OA_AddrBookCatalog] where AbcCatalog='" + AbcCatalog + "' and CreateUserId='"+ UserId +"'");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetAddrBookInfoByCatalog(string AbcCatalog, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from [dbo].[OA_AddrBookCatalog] where AbcCatalog='" + AbcCatalog + "'");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
