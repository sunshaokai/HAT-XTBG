//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// OA_SQDKF[OA_SQDKF]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.04 11:20</date>
    /// </author>
    /// </summary>
    public class OA_SQDKFBll : RepositoryFactory<OA_SQDKF>
    {
        public DataTable GetPageList(string keywords, string AWtlx,string ISST, string useyear, string playear, ref JqGridParam jqgridparam)
        {
            string name = ManageProvider.Provider.Current().UserName;
            string code = ManageProvider.Provider.Current().DepartmentCode;
            if (code==null)
            {
                code = "2800";
            }
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string nas = "";
            if (code != "2800")
            {
                if (name != "" && name != null)
                {
                    nas = " and apt like '%" + name + "%'";
                }
            }
            if (keywords != "" && keywords != null)
            {
                nas += "and ACLR like '%" + keywords + "%'";
            }

            if (AWtlx != "" && AWtlx != null)
            {
                nas += "and AWtlx = '" + AWtlx + "'";
            }
            if (ISST != "" && ISST != null)
            {
                nas += "and state = '" + ISST + "'";
            }
            if (useyear != "" && useyear != null)
            {
                nas += "and apdate>= '" + useyear + "'";
            }
            if (playear != "" && playear != null)
            {
                nas += "and apdate<= '" + playear + "'";
            }
            jqgridparam.sidx = "Apdate";
            jqgridparam.sord = "desc";
            strSql.AppendFormat(@"select *,case when CLWCSJ is not NUll then DATEDIFF(hh,Apdate,CLWCSJ) else DATEDIFF(hh,Apdate,GETDATE()) end as sh,FormId=(select top 1 id from flow_form where ExternalURL like '%OA_SQDKF%') from OA_SQDKF where 1=1  {0}", nas);
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}