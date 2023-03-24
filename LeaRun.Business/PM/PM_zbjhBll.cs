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
    /// ÕÐ±ê¼Æ»®BLL
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.16 09:23</date>
    /// </author>
    /// </summary>
    public class PM_zbjhBll : RepositoryFactory<PM_zbjh>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    (SELECT u.zid,u.ptid,u.piid,u.zb_time,u.jc_time,u.operateid,u.CreateDate,d.pname ,e.piname as kmname FROM PM_zbjh u
												LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                                                LEFT JOIN PM_CostItem e ON e.piid = u.piid) T WHERE 1=1");
            strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}