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
    /// HR_KQDJ[¿¼ÇÚµÇ¼Ç]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 14:49</date>
    /// </author>
    /// </summary>
    public class HR_KQDJBll : RepositoryFactory<HR_KQDJ>
    {
        public DataTable GetPageList(string starttime, string endtime, string username, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.realname as username,c.FullName as departname from HR_KQDJ a left join base_user b on a.userid=b.userid 
left join Base_Department c on b.departmentid=c.DepartmentId where 1=1 ");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND qdrq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND qdrq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND  b.realname like '%" + username + "%'");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public HR_KQData GetHR_KQDataByDate(string account, string userid, string starttime, string endtime)
        {
            HR_KQData hr_kqdata = new HR_KQData();
            hr_kqdata.userid = userid;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select count(*) as kqts from hr_kqdj where 1=1");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND qdrq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND qdrq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(userid))
            {
                strSql.Append(@" AND  userid = '" + userid + "'");
            }
            DataTable dt = Repository().FindTableBySql(strSql.ToString());
            if (dt != null && dt.Rows.Count > 0)
            {
                hr_kqdata.kqts = dt.Rows[0]["kqts"].ToString();
            }
            //Çë¼ÙÌìÊý
            StringBuilder strSqls = new StringBuilder();
            strSqls.Append(@"select * from ND169Rpt where  wfsta=1");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSqls.Append(@" AND qdrq >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSqls.Append(@" AND qdrq <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(userid))
            {
                strSqls.Append(@" AND  FlowStarter = '" + account + "'");
            }
            DataTable dts = Repository().FindTableBySql(strSql.ToString());
            if (dts != null && dts.Rows.Count > 0)
            {
                hr_kqdata.kqts = dts.Rows[0]["kqts"].ToString();
            }
            if (hr_kqdata.kqts == null) hr_kqdata.kqts = "0";
            if (hr_kqdata.qjts == null) hr_kqdata.qjts = "0";
            if (hr_kqdata.qjxs == null) hr_kqdata.qjts = "0";
            return hr_kqdata;
        }


        public DataTable GetCQLData(int year, int month)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            //            strSql.Append(@"
            //select a.DepartmentId,a.FullName,
            //cql=(select count(*)/((select count(*) from Base_User k where k.DepartmentId=c.DepartmentId)*(day(getdate() - day(getdate())))) *100
            //from HR_KQDJ m left join Base_User b on m.userid=b.userid
            //left join Base_Department c on b.DepartmentId = c.DepartmentId where c.DepartmentId=a.DepartmentId and year(qdrq)='2016' and month(qdrq)='10'
            //group by c.DepartmentId
            //) 
            //from Base_Department a");
            strSql.Append(@"
select a.DepartmentId,a.FullName,
cql=(select count(*)
from HR_KQDJ m left join Base_User b on m.userid=b.userid
left join Base_Department c on b.DepartmentId = c.DepartmentId where c.DepartmentId=a.DepartmentId and year(qdrq)='"+year+ @"' and month(qdrq)='" + month +@"'
group by c.DepartmentId
) 
from Base_Department a");

            return Repository().FindTableBySql(strSql.ToString());
        }

    }
}