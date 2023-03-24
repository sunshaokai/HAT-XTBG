//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;

namespace LeaRun.Business
{
    /// <summary>
    /// Base_User_Pay[Ð½³ê¹¹³É]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.11 11:16</date>
    /// </author>
    /// </summary>
    public class Base_User_PayBll : RepositoryFactory<Base_User_Pay>
    {
        public System.Data.DataTable OfficeOrdData( ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT id,mainid,BasePay,MeritPay,JobAllowance,Subsidies,ConcurrentSubsidies FROM Base_User_Pay  where 1=1");
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}