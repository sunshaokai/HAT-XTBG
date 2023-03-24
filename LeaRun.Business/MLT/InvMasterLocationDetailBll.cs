//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2022
// Software Developers @ kyle.sun 2022
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// InvMasterLocationDetail[InvMasterLocationDetail]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2022.03.27 14:05</date>
    /// </author>
    /// </summary>
    public class InvMasterLocationDetailBll : RepositoryFactory<InvMasterLocationDetail>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from InvMasterLocationDetail where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and itemnum like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable QAGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from AI_动平衡计算表 where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and 产品件码 like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable APGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from Base_APQP where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and itemno like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable APGetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from Base_APQPTO where 1=1 and bid='"+keywords+"'");
          
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}