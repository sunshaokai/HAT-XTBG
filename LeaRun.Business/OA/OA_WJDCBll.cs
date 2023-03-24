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

namespace LeaRun.Business
{
    /// <summary>
    /// OA_WJDC[问卷调查]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.25 08:53</date>
    /// </author>
    /// </summary>
    public class OA_WJDCBll : RepositoryFactory<OA_WJDC>
    {
        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string startTime, string endTime, string title, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from oa_wjdc where 1=1");
            if (!string.IsNullOrEmpty(startTime) && startTime != "")
            {
                strSql.Append(@" AND wjdcsj >= '" + startTime + "'");
            }
            if (!string.IsNullOrEmpty(endTime) && endTime != " 23:59:59")
            {
                strSql.Append(@" AND wjdcsj <= '" + endTime + "'");
            }
            if (!string.IsNullOrEmpty(title))
            {
                strSql.Append(@" AND  title like '%" + title + "%'");
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
        public DataTable GetPageList()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from oa_wjdc");

            DataTable ListData = Repository().FindTableBySql(strSql.ToString());
            return ListData;
        }
        public DataTable GetChartInfo(string wjid)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"
select xname='A',sl=(select count(*) from OA_DCJL b where b.wjid=a.id and b.result='A' )  from OA_WJDC a
 WHERE a.id= '"+ wjid + @"'
union
select xname='B',sl=(select count(*) from OA_DCJL b where b.wjid=a.id and b.result='B' )  from OA_WJDC a
 WHERE a.id= '" + wjid + @"'
union
select xname='C',sl=(select count(*) from OA_DCJL b where b.wjid=a.id and b.result='C' )  from OA_WJDC a
 WHERE a.id= '" + wjid + @"'
union
select xname='D',sl=(select count(*) from OA_DCJL b where b.wjid=a.id and b.result='D' )  from OA_WJDC a
 WHERE a.id= '" + wjid + @"'
");
           
            DataTable ListData = Repository().FindTableBySql(strSql.ToString());
            return ListData;
        }
    }
}