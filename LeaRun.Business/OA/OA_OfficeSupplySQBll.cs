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
    /// OA_OfficeSupply[办公用品申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.01 11:13</date>
    /// </author>
    /// </summary>
    public class OA_OfficeSupplySQBll : RepositoryFactory<OA_OfficeSupplySQ>
    {
        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string FlowID, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            
            strSql.Append(@"select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from OA_OfficeSupplySQ a" +
                            " LEFT JOIN ND" + FlowID + "Rpt f  ON a.osid = f.keyvalue  left join WF_GenerWorkFlow k on f.oid = k.workid where 1=1 ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND OSDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND OSDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (OSDate LIKE @keyword
                                    OR OSHh LIKE @keyword
                                    OR OSCode LIKE @keyword
                                    OR Commodity LIKE @keyword
                                    OR Unit LIKE @keyword
                                    OR Amount LIKE @keyword
                                    OR UnitPrice LIKE @keyword
                                    OR Money LIKE @keyword
                                    OR Remark LIKE @keyword
                                    OR CreateUserId LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}