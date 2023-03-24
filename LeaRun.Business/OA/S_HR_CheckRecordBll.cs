//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// S_HR_CheckRecord[人事考勤表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.12 08:20</date>
    /// </author>
    /// </summary>
    public class S_HR_CheckRecordBll : RepositoryFactory<S_HR_CheckRecord>
    {
        public DataTable GetPageList( string realname, string starttime,string endtime, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,c.FullName as departmentname,'' html,'' htmls from S_HR_CheckRecord a
left join base_user b on a.code=b.code
left join Base_Department c on b.DepartmentId=c.DepartmentId where 1 = 1 and b.state in ('试用期','正式') and a.bc is not null ");
           
            if (!string.IsNullOrEmpty(realname))
            {
                strSql.Append(@" and a.realname like '%" + realname + "%'");
            }
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.checkdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != "")
            {
                strSql.Append(@" AND a.checkdate <= '" + endtime + "'");
            }

            strSql.Append(@"union 
select a.*,c.FullName as departmentname,'','' from S_HR_CheckRecord a
left join base_user b on a.code=b.code
left join Base_Department c on b.DepartmentId=c.DepartmentId where 1 = 1 and b.state in ('已离职') and TurnoverTime >= '"+starttime+ "'  and a.bc is not null");

            if (!string.IsNullOrEmpty(realname))
            {
                strSql.Append(@" and a.realname like '%" + realname + "%'");
            }
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.checkdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != "")
            {
                strSql.Append(@" AND a.checkdate <= '" + endtime + "'");
            }
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}