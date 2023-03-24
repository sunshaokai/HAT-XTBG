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
    /// PM_Cost[项目成本预算信息]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.12.07 13:22</date>
    /// </author>
    /// </summary>
    public class PM_CostBll : RepositoryFactory<PM_Cost>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.costid ,					
                                                u.ptid ,					
                                                u.status ,					
                                                u.version ,				
                                                u.versionremark,                    
                                                u.CurrentMark ,					
                                                u.CreateDate ,					
                                                u.CreateUserName,				
                                                c.pname AS pname,
                                                f.wfsta,
                                                f.oid                                                
                                                
                                      FROM      PM_cost u
                                                LEFT JOIN PM_ProjecInfo c ON c.ptid = u.ptid
                                                LEFT JOIN ND147Rpt f  ON u.costid = f.keyvalue and (f.WFState is null or f.WFState <>0)
                                    ) T WHERE 1=1 ");

            strSql.Append(@" AND (CurrentMark=1)");
            strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}