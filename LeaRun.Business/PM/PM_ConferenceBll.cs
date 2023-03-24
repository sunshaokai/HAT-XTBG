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
    /// 会议纪要表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.07 13:21</date>
    /// </author>
    /// </summary>
    public class PM_ConferenceBll : RepositoryFactory<PM_Conference>
    {
        public DataTable GetPageList(string keywords, string ptid, string ctype, string riqi1, string riqi2, ref JqGridParam jqgridparam)
        {
            
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    (SELECT u.cid,u.cname ,u.ccode ,u.ctype ,u.ctime ,u.ptid,d.pname as pjname,u.CreateDate FROM PM_Conference u
												LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid    ) T WHERE 1=1");
            strSql.Append(@" AND ptid in(select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");
            jqgridparam.sidx = "CreateDate";
            jqgridparam.sord = "desc";
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (cname LIKE @keyword
                                  or  ccode like @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            }
            if (!string.IsNullOrEmpty(ptid))
            {

                strSql.Append(@" and ptid=@ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));

            }
            if (!string.IsNullOrEmpty(ctype))
            {

                strSql.Append(@" and ctype = @ctype");
                parameter.Add(DbFactory.CreateDbParameter("@ctype", ctype));

            }
            if (!string.IsNullOrEmpty(riqi1))
            {

                strSql.Append(@" and ctime>=@riqi1");
                parameter.Add(DbFactory.CreateDbParameter("@riqi1", riqi1));

            }
            if (!string.IsNullOrEmpty(riqi2))
            {

                strSql.Append(@" and ctime<=@riqi2");
                parameter.Add(DbFactory.CreateDbParameter("@riqi2", riqi2));

            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);         
            

        }
    }
}