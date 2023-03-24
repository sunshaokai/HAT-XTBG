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
    public class OA_FinancePaymentBll : RepositoryFactory<OA_FinancePayment>
    {
        public DataTable GetFinancePaymentData(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from OA_FinancePayment where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (supplierCode like '%{0}%' or supplierName like '%{0}%' or type like '%{0}%' or rank like '%{0}%')",keywords);
            }
           return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        /// <summary>
        /// 生成供应商维护数据
        /// </summary>
        /// <returns></returns>
        public void SetFinancingPayMentData()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select * from [QADProd].[dbo].[SuppMaster]");
            DataTable dt=DataFactory.DatabaseMore("MYOA_SqlServer").FindTableBySql(sb.ToString());
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string supp = dr["Supp"].ToString(); string sortname = dr["SortName"].ToString();
                    StringBuilder der = new StringBuilder();
                    der.AppendFormat(@"declare @row int set @row = (select count(*) from [OA_FinancePayment] where [supplierCode]='{0}' and [supplierName]='{1}') ",supp,sortname);
                    der.AppendFormat(@"if(@row>0) select top 1 * from [OA_FinancePayment] else insert into OA_FinancePayment(ID,supplierCode,supplierName) values (newid(),'{0}','{1}')", supp, sortname);
                    DataFactory.Database().ExecuteBySql(der);
                }
            }
        }

    }
}