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
    /// PM_PlanMonth
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.03.14 09:20</date>
    /// </author>
    /// </summary>
    public class PM_PlanMonthBll : RepositoryFactory<PM_PlanMonth>
    {
        

        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.planid ,
                                                u.planname,					
                                                u.ptid ,					
                                                u.status ,	                  
                                                u.DeleteMark ,					
                                                u.CreateDate ,					
                                                u.CreateUserName ,				
                                                c.pname AS pname                                                
                                      FROM      PM_PlanMonth u
                                                left JOIN PM_ProjecInfo c ON c.ptid = u.ptid ");

            strSql.Append(@"where u.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@") ");            
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}