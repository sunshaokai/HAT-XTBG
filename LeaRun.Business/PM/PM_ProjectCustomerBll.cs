//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// 项目参建方
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.10.12 15:48</date>
    /// </author>
    /// </summary>
    public class PM_ProjectCustomerBll : RepositoryFactory<PM_ProjectCustomer>
    {
        public DataTable GetPageList(string ptid, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@" SELECT a.*,b.remark,b.pcid    
                             FROM  PM_CustomerInfo a, PM_ProjectCustomer b
                             WHERE a.cid = b.cid 
                                   and b.ptid = @ptid ");

            parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}