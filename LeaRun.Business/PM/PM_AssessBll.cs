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
    /// PM_Assess
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.29 14:53</date>
    /// </author>
    /// </summary>
    public class PM_AssessBll : RepositoryFactory<PM_Assess>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    (SELECT u.autoid,u.ciid,u.year,u.pfz,u.score,u.addtime,d.ciname as htname FROM PM_Assess u
												LEFT JOIN PM_ContractInformation d ON d.ciid = u.ciid) T WHERE 1=1");
            strSql.Append(@" AND ciid in(select ciid from PM_ContractInformation where ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" ))");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetProjectList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select * from PM_AssessTemplate");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetTemplateList(string atid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM PM_AssessTemplateDetail WHERE atid = @atid order by tcnumber asc");
            parameter.Add(DbFactory.CreateDbParameter("@atid", atid));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        public DataTable GetContractAssessList(string aid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM PM_ContractAssess WHERE aid = @aid order by tcnumber asc");
            parameter.Add(DbFactory.CreateDbParameter("@aid", aid));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}