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
using System.Text;
namespace LeaRun.Business
{
    /// <summary>
    /// OA_BGSG[行政申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    public class OA_GDZCBll : RepositoryFactory<OA_GDZC>
    {
        public DataTable GetPageList(string keywords,string useyear, string computertype, string isbf, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_GDZC where 1=1  ");
           
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (assetnumber like '%" + keywords + "%' or pcname like '%" + keywords + "%' or quickservice like '%" + keywords + "%' or finaluser like '%" + keywords + "%' or version like '%" + keywords + "%' or servicenumber like '%" + keywords + "%')"); 
            }
            if(useyear=="0-3年")
            {
                strSql.Append(@" AND tobuytime <='"+ System.DateTime.Now.Year.ToString() + "-12-31' AND tobuytime >='"+ System.DateTime.Now.AddYears(-3).Year.ToString()+ "-01-01'");
            }
            else if(useyear == "3-5年")
            {
                strSql.Append(@" AND tobuytime <='" + System.DateTime.Now.AddYears(-4).Year.ToString() + "-12-31' AND tobuytime >='" + System.DateTime.Now.AddYears(-5).Year.ToString() + "-01-01'");
            }
            else if (useyear == "5年以上")
            {
                strSql.Append(@" AND tobuytime <='" + System.DateTime.Now.AddYears(-6).Year.ToString() + "-12-31'");
            }
            if(isbf=="是")
            {
                strSql.Append(@" AND isBf ='1'");
            }
            else if(isbf == "否")
            {
                strSql.Append(@" AND (isBf ='0' or isBf=null )");
            }
            if (computertype != ""&& computertype!=null)
            {
                strSql.Append(@" AND computertype ='"+ computertype + "'");
            }
            //strSql.Append(@" order by tobuytime");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPagePersonList( ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from oa_gdzc  
where isBf='0' and userdepartment='智能战略后勤部'  ");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


    }
}