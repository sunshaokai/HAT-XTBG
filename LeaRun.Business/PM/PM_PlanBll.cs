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
    /// 项目计划信息
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.02.07 09:34</date>
    /// </author>
    /// </summary>
    public class PM_PlanBll : RepositoryFactory<PM_Plan>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
           
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.planid ,					
                                                u.ptid ,					
                                                u.status ,					
                                                u.version ,				
                                                u.versionremark,                    
                                                u.CurrentMark ,					
                                                u.CreateDate ,					
                                                u.CreateUserName,				
                                                c.pname AS pname,
                                                u.WorkID,
                                                ( select count(*) from task where pid=u.planid ) as dlzt, 
                                                f.wfsta,
                                                f.oid
                                      FROM      PM_Plan u
                                                LEFT JOIN PM_ProjecInfo c ON c.ptid = u.ptid
                                                LEFT JOIN ND139Rpt f ON u.planid = f.planid and (f.WFState is null or f.WFState <>0)
                                    ) T WHERE 1=1");

            strSql.Append(@" AND (CurrentMark=1)");            
            strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetProjectList(string statusremark)
        {

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.planid ,					
                                                u.ptid ,					
                                                u.status ,					
                                                u.version ,				
                                                u.versionremark,                    
                                                u.CurrentMark ,					
                                                u.CreateDate ,					
                                                u.CreateUserName ,				
                                                c.pname AS pname,
                                                f.wfsta,
                                                f.oid                                                
                                      FROM      PM_Plan u
                                                LEFT JOIN PM_ProjecInfo c ON c.ptid = u.ptid
                                                LEFT JOIN ND139Rpt f ON u.planid = f.planid and (f.WFState is null or f.WFState <>0)
                                    ) T WHERE 1=1");

            strSql.Append(@" AND (CurrentMark=1)");
            strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");            
            if (statusremark == "1")
            {
                //strSql.Append(@"and status=1");
                strSql.Append(@"and wfsta=1");
            }
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }

        public DataTable GetMonthProjectList()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from PM_PlanMonth where ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@") and status=1");
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}