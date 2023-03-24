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
    /// 工程日志表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.20 09:27</date>
    /// </author>
    /// </summary>
    public class PM_gcrzBll : RepositoryFactory<PM_gcrz>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@" SELECT a.*,b.pname,c.realname , '' as brguanlirenName ,e.realname as  xmfuzherenName
                             FROM  PM_gcrz a
                             left join PM_ProjecInfo b on a.ptid =b.ptid 
                             left join base_user c on a.CreateUserId=c.UserId
                            
                             left join base_user e on a.xmfuzheren=e.UserId
                             WHERE 1=1 ");

            // left join base_user d on a.brguanlirenid=d.UserId

            //PM_ProjecInfoBll prjfill = new PM_ProjecInfoBll();
            //prjfill.getProjectSqlFilter(ref strSql, ref parameter);
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(@" and a.CreateUserId = '" + ManageProvider.Provider.Current().UserId + "'");
            }
               
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR jlgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR zlgl_wenti LIKE @keyword
                                    OR zlgl_xietiao LIKE @keyword
                                    OR zlgl_jieguo LIKE @keyword
                                    OR aqgl_wenti LIKE @keyword
                                    OR aqgl_xietiao LIKE @keyword
                                    OR aqgl_jieguo LIKE @keyword
                                    OR b.pname LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }     
            DataTable PM_gcrzDT=Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            //查询 本日现场管理人员

            foreach (DataRow dr in PM_gcrzDT.Rows)
            {
                string brguanlirenName = "";
                string brguanlirenid = dr["brguanlirenid"]!=null?dr["brguanlirenid"].ToString():"";
                if (!string.IsNullOrEmpty(brguanlirenid))
                {
                    foreach (string varbrguanlirenid in  brguanlirenid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varbrguanlirenid))
                        {
                            Base_User brguanlirenNameuser = DataFactory.Database().FindEntity<Base_User>(varbrguanlirenid);
                            brguanlirenName += brguanlirenNameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(brguanlirenName))
                    {
                        brguanlirenName = brguanlirenName.Substring(0, brguanlirenName.Length - 1);
                    }
                    dr["brguanlirenName"] = brguanlirenName;
                }
            }
            return PM_gcrzDT;
        }


        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable QueryGetPageList(string keywords,string ptid,string createuser,string riqi1,string riqi2,string company ,ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@" SELECT a.*,b.pname,c.realname, '' as brguanlirenName ,e.realname as  xmfuzherenName 
                             FROM  PM_gcrz a
                             left join PM_ProjecInfo b on a.ptid =b.ptid 
                             left join base_user c on a.CreateUserId=c.UserId 
                             left join base_user e on a.xmfuzheren=e.UserId 

                            WHERE 1=1 ");


            //PM_ProjecInfoBll prjfill = new PM_ProjecInfoBll();
            //prjfill.getProjectSqlFilter(ref strSql, ref parameter);
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                //Base_CompanyBll combll = new Base_CompanyBll();
                //string whereCompanyId = combll.GetChildrenList(ManageProvider.Provider.Current().CompanyId);
                //strSql.Append(@" and c.CompanyId in( " + whereCompanyId + " )");    
                Base_UserBll userbll = new Base_UserBll();
                DataTable dt = userbll.GetAllSubordinate(ManageProvider.Provider.Current().UserId);

                string rs = "";
                foreach (DataRow row in dt.Rows)
                {
                    if (rs == "")
                    {
                        rs = "'" + row["userid"].ToString() + "'";
                    }
                    else
                    {
                        rs += ",'" + row["userid"].ToString() + "'";
                    }

                }
                strSql.Append(@" and a.createuserid in( " + rs + " )");  
                
            }

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR jlgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR xmglgzqk LIKE @keyword
                                    OR zlgl_wenti LIKE @keyword
                                    OR zlgl_xietiao LIKE @keyword
                                    OR zlgl_jieguo LIKE @keyword
                                    OR aqgl_wenti LIKE @keyword
                                    OR aqgl_xietiao LIKE @keyword
                                    OR aqgl_jieguo LIKE @keyword
                                    OR b.pname LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            }
            if (!string.IsNullOrEmpty(ptid))
            {

                strSql.Append(@" and a.ptid=@ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));

            }
            if (!string.IsNullOrEmpty(createuser))
            {

                strSql.Append(@" and c.realname like @createuser");
                parameter.Add(DbFactory.CreateDbParameter("@createuser", '%' + createuser + '%'));

            }
            if (!string.IsNullOrEmpty(riqi1))
            {

                strSql.Append(@" and a.riqi>=@riqi1");
                parameter.Add(DbFactory.CreateDbParameter("@riqi1", riqi1));

            }
            if (!string.IsNullOrEmpty(riqi2))
            {

                strSql.Append(@" and a.riqi<=@riqi2");
                parameter.Add(DbFactory.CreateDbParameter("@riqi2", riqi2));

            }
            //if (!string.IsNullOrEmpty(company))
            //{

            //    strSql.Append(@" and c.company like @riqi2");
            //    parameter.Add(DbFactory.CreateDbParameter("@riqi2", riqi2));

            //}
            //return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);

            DataTable PM_gcrzDT = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            //查询 本日现场管理人员

            foreach (DataRow dr in PM_gcrzDT.Rows)
            {
                string brguanlirenName = "";
                string brguanlirenid = dr["brguanlirenid"] != null ? dr["brguanlirenid"].ToString() : "";
                if (!string.IsNullOrEmpty(brguanlirenid))
                {
                    foreach (string varbrguanlirenid in brguanlirenid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varbrguanlirenid))
                        {
                            Base_User brguanlirenNameuser = DataFactory.Database().FindEntity<Base_User>(varbrguanlirenid);
                            brguanlirenName += brguanlirenNameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(brguanlirenName))
                    {
                        brguanlirenName = brguanlirenName.Substring(0, brguanlirenName.Length - 1);
                    }
                    dr["brguanlirenName"] = brguanlirenName;
                }
            }
            return PM_gcrzDT;
        }
    }
}