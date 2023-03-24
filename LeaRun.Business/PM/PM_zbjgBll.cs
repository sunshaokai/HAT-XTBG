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
    /// 中标结果登记表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.20 09:56</date>
    /// </author>
    /// </summary>
    public class PM_zbjgBll : RepositoryFactory<PM_zbjg>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            //string departmentIdCookie = RequestHelper.UrlDecode(CookieHelper.GetCookie("DepartmentSelectId"));
            //string departmentId = departmentIdCookie.Substring(0, departmentIdCookie.LastIndexOf(',')).ToString();
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT   u.*, d.pname ,e.piname as kmname
                            FROM     PM_zbjg u
                            LEFT JOIN  PM_ProjecInfo d ON u.ptid = d.ptid 
                            LEFT JOIN PM_CostItem e ON e.piid = u.piid WHERE 1=1 ");
            strSql.Append(@" AND u.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}