//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// 
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.10.23 09:25</date>
    /// </author>
    /// </summary>
    public class WX_CropTokenBll : RepositoryFactory<WX_CropToken>
    {
        public static readonly Dictionary<string, WX_CropToken> AccessTokenDic = new Dictionary<string, WX_CropToken>();
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from WX_CropToken where 1=1 ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  (CorpId like '%" + keywords + "%' or  CorpSecret like '%" + keywords + "%' or  AgentName like '%" + keywords + "%' or  AgentId like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public void SetAccessTokenDic()
        {
            List<WX_CropToken> liToken = Repository().FindList();
            foreach (WX_CropToken item in liToken)
            {
                //DateTime startTime = item.TokenStartTime;
                
            }
        }

    }
}