//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.DataAccess;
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
    /// OA_ProjectReport[OA_ProjectReport]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.10.09 09:31</date>
    /// </author>
    /// </summary>
    public class OA_ALquotationBll : RepositoryFactory<Base_BackUpEntity>
    {
        public DataTable GetPageList(string KeyValue, ref JqGridParamDataAccess jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            //strSql.Append(@"select  InsID as id, ITEM2, ITEM62, ITEM56, ITEM52, ITEM51, ITEM45, ITEM26, ITEM24, ITEM23 from ART00521539224358188_Ins  where 1=1 ");
            strSql.Append(@"select distinct a.InsID, a.ITEM2, a.ITEM62, a.ITEM56, a.ITEM52, a.ITEM51, a.ITEM45, a.ITEM26, a.ITEM24, a.ITEM23 from ART00521539224358188_Ins a
inner join ART00521539224358188ITEM39 b on a.InsID=b.InsID where 1=1 ");
            //if (!string.IsNullOrEmpty(starttime) && starttime != "")
            //{
            //    strSql.Append(@" AND a.rq >= '" + starttime + "'");
            //}
            //if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            //{
            //    strSql.Append(@" AND a.rq <= '" + endtime + "'");
            //}
            if (!string.IsNullOrEmpty(KeyValue))
            {
                //strSql.AppendFormat(@" and (a.ITEM23 like '%{0}%' or a.ITEM26 like '%{0}%' or a.ITEM56 like '%{0}%' )", KeyValue);
                strSql.AppendFormat(@" and (a.ITEM23 like '%{0}%' or a.ITEM26 like '%{0}%' or a.ITEM56 like '%{0}%' or b.ITEM1 like '%{0}%' or b.ITEM2 like '%{0}%' or b.ITEM3 like '%{0}%'  )", KeyValue);
            }
            return DataFactory.Database("eFlow_SqlServer").FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListSon(string InsId, string KeyValue)
        {
                StringBuilder strSql = new StringBuilder();
                strSql.AppendFormat(@"select * from OA_GYSCPXX where Coolingstyle='{0}'and Fuel='{0}'", InsId, KeyValue);
                DataTable List = DataFactory.Database().FindTableBySql(strSql.ToString());
                if (DataHelper.IsExistRows(List))
                {
                    return List;
                }
                else
                {
                    StringBuilder strSql2 = new StringBuilder();
                    List<DbParameter> parameter = new List<DbParameter>();
                    strSql2.Append(@"select * from ART00521539224358188ITEM39 where insid='" + InsId + "'");
                    if (!string.IsNullOrEmpty(KeyValue))
                    {
                        strSql2.Append(@"and ITEM1='" + KeyValue + "'");
                    }
                    return DataFactory.Database("eFlow_SqlServer").FindTableBySql(strSql2.ToString());
                }
        }
    }
}