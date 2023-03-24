//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_FixedAssetCatalog[固定资产分类]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.29 10:46</date>
    /// </author>
    /// </summary>
    public class OA_FixedAssetCatalogBll : RepositoryFactory<OA_FixedAssetCatalog>
    {
        public DataTable GetPageList(string keyword, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_FixedAssetCatalog where 1=1");
           
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (FACName LIKE @keyword
                                    OR FACRemark LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}