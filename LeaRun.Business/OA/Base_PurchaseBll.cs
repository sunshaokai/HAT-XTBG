//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_JBLC[¼Ó°àÁ÷³Ì]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 10:52</date>
    /// </author>
    /// </summary>
    public class Base_PurchaseBll : RepositoryFactory<Base_Purchase>
    {
        public DataTable FindPurchaseData(string keywords, string year, string StartTime, string EndTime, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * from Base_Purchase where 1=1 ");
            if (!string.IsNullOrEmpty(year))
            {
                strSql.Append(@" AND year = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND applyDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND applyDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and (name like '%" + keywords + "%' or PRCode like '%" + keywords + "%' or xm like '%" + keywords + "%' or gys like '%" + keywords + "%' or sl like '%" + keywords + "%' or dw like '%" + keywords + "%' or hwms like '%" + keywords + "%' or yqfq like '%" + keywords + "%' or kmh1 like '%" + keywords + "%' or cbzx like '%" + keywords + "%' or xmh like '%" + keywords + "%' or dj like '%" + keywords + "%' or je like '%" + keywords + "%'  )");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListPurchase(string indistinct, string year, string StartTime, string EndTime) {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from Base_Purchase where 1=1");
            if (!string.IsNullOrEmpty(year))
            {
                sb.Append(@" AND year = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                sb.Append(@" AND applyDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                sb.Append(@" AND applyDate<= '" + EndTime + "'");
            }
            if (indistinct!=null&&!string.IsNullOrEmpty(indistinct.Trim()))
            {
                sb.AppendFormat(@" and (name like '%{0}%' or PRCode like '%{0}%' or gys like '%{0}%' or yqfq like '%{0}%' or dj like '%{0}%' or je like '%{0}%' or kmh1 like '%{0}%' or cbzx like '%{0}%')", indistinct);
            }
            return DataFactory.Database().FindTableBySql(sb.ToString());
        }
    }
}