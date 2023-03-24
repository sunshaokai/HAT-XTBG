//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// HR_AFPIP[HR_AFPIP]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.30 09:27</date>
    /// </author>
    /// </summary>
    public class HR_AFPIPBll : RepositoryFactory<HR_AFPIP>
    {
        public DataTable GetRyzbData(string keywords, ref JqGridParam jqgridparam)
        {
            jqgridparam.sidx = "tdate";
            jqgridparam.sord = "asc";
            string userId = ManageProvider.Provider.Current().UserId;
            string Name = ManageProvider.Provider.Current().UserName;
            string DepartmentName = ManageProvider.Provider.Current().DepartmentName;
            string sql = @"select DepartmentName from Base_User where UserId='" + userId + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            string strsql = " and zgxm ='" + Name + "' or FSG='"+Name+"' ";
            if (DepartmentName == "人事部" || DepartmentName== "智能战略后勤部")
            {
                strsql = " ";
                //string ssql = @"select RealName from Base_User where UserId='" + userId + "'";
                //strsql = " and UserId ='"+userId+"'";
            }
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select *,mspjid=(select top 1 id from hr_mspj where mainid=a.id) from HR_AFPIP a where 1=1 "+strsql);
            
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or sex like '%{0}%' or Position like '%{0}%' or Nation like '%{0}%') ", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public HR_AFPIP GetInfoById(string keyword)
        {
            return Repository().FindEntity(keyword);
        }


    }
}