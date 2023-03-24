//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// HR_YGJX[Ô±¹¤¼¨Ð§]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 08:45</date>
    /// </author>
    /// </summary>
    public class HR_YGJXBll : RepositoryFactory<HR_YGJX>
    {
        public DataTable GetPageList(string departid, string username,string year, string month, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.code from HR_YGJX a left join base_user b on a.userid=b.userid where 1=1 ");
            if (!string.IsNullOrEmpty(departid) && departid != "null")
            {
                strSql.Append(@" AND departmentID = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(year) && year != "null")
            {
                strSql.Append(@" AND year = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(month) && month != "null")
            {
                strSql.Append(@" AND month = '" + month + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND a.username like '%" + username + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetYGJXData(string userid, string year, string month)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select a.* from HR_YGJX a where userid='" + userid + "' and year=" + year + " and month =" + month);

            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetReportYgjxByYear(string year)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @year int="+ year + @"
select realname,fullname as departname,
Janjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='1'),
Janof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='1'),
Febjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='2'),
Febof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='2'),
Marjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='3'),
Marof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='3'),
Aprjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='4'),
Aprof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='4'),
Mayjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='5'),
Mayof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='5'),
Junjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='6'),
Junof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='6'),
Juljf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='7'),
Julof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='7'),
Augjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='8'),
Augof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='8'),
Sepjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='9'),
Sepof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='9'),
Octjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='10'),
Octof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='10'),
Novjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='11'),
Novof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='11'),
Decjf=(select addf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='12'),
Decof=(select offf from HR_YGJX c where a.userid=c.userid and c.year=@year and c.month='12')
 from Base_User a left join Base_Department b on a.DepartmentId=b.DepartmentId");

            return Repository().FindTableBySql(strSql.ToString());
        }
    }
}