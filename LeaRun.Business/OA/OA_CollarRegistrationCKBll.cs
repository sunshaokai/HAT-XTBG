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
    /// OA_CollarRegistration[领用登记]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.01 11:16</date>
    /// </author>
    /// </summary>
    public class OA_CollarRegistrationCKBll : RepositoryFactory<OA_CollarRegistrationCK>
    {
        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.* from OA_CollarRegistrationCK a where 1=1 ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND CRDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND CRDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (CRDate LIKE @keyword
                                    OR OSCode LIKE @keyword
                                    OR CRAmount LIKE @keyword
                                    OR ApprovalPeople LIKE @keyword
                                    OR CRPeople LIKE @keyword
                                    OR Remark LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

//        public DataTable GetPageList(string FlowId, ref JqGridParam jqgridparam)
//        {
//            StringBuilder strSql = new StringBuilder();
//            List<DbParameter> parameter = new List<DbParameter>();
//            strSql.Append(@"select OSCode as 编号,Commodity as 商品名称,SUM(Amount) as 入库数量,
//(select isnull(sum(CRAmount),0) from OA_CollarRegistrationCK where a.OSCode=OSCode) AS 出库数量,
//(SUM(Amount)-(select isnull(sum(CRAmount),0) from OA_CollarRegistrationCK where a.OSCode=OSCode)) as 剩余数量
// from [dbo].[OA_OfficeSupplySQ] a
//group by Commodity ,OSCode");
//            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
//        }
        public DataTable GetPageList(string FlowId, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT a.MaterialName as 编号,
b.FACName as 商品名称,
SUM(isnull(a.MaterialCount,0)) as 入库数量,
(select isnull(sum(CRAmount),0) from OA_CollarRegistrationCK where a.MaterialName=OSCode) AS 出库数量,
(SUM(isnull(a.MaterialCount,0)) - (select isnull(sum(CRAmount),0) from OA_CollarRegistrationCK where a.MaterialName=OSCode)) as 剩余数量
 FROM OA_FixedAssetConfirm a
 left join OA_FixedAssetCatalog b on a.MaterialName = b.Id
 where a.MaterialName is not null
 group by a.MaterialName,b.FACName");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}