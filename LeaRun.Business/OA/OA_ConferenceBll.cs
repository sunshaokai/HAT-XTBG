//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// OA_Conference[OA_Conference]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.12.01 09:16</date>
    /// </author>
    /// </summary>
    public class OA_ConferenceBll : RepositoryFactory<OA_Conference>
    {
        public DataTable GetPageList(string keywords, string ctype, string riqi1, string riqi2, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string userid = ManageProvider.Provider.Current().UserId;
            strSql.Append(@"SELECT  *
                            FROM    (SELECT u.* FROM OA_Conference u
												   ) T WHERE 1=1 and (cpersonid like '%"+userid+ "%' or operateid like '%" + userid + "%' or CreateUserId='"+userid+"' )");
         
            jqgridparam.sidx = "CreateDate";
            jqgridparam.sord = "desc";
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (cname LIKE @keyword
                                  or  ccode like @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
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