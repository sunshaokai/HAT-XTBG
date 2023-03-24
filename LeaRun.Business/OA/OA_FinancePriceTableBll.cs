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
    /// OA_FinancePriceTable[¼ÛÄ¿±í]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.05.18 15:50</date>
    /// </author>
    /// </summary>
    public class OA_FinancePriceTableBll : RepositoryFactory<OA_FinancePriceTable>
    {
        public DataTable GetFinBjData(string khjm)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select top 1 * from ART00331456126734295_Ins where ITEM79 = @khjm order by item45 desc");
           
            parameter.Add(DbFactory.CreateDbParameter("@khjm", khjm));
            return DataFactory.Database("eFlow_SqlServer").FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}