//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess;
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
    /// OA_AddrBookInfo[OA_AddrBookInfo]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.22 14:36</date>
    /// </author>
    /// </summary>
    public class OA_AddrBookInfoBll : RepositoryFactory<OA_AddrBookInfo>
    {
        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string gongzuoxiangid, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId; 
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from [dbo].[OA_AddrBookInfo] where  CreateUserId='" + userId + "'");
            if (!string.IsNullOrEmpty(gongzuoxiangid))
            {
                string[] strFL = gongzuoxiangid.Split(',');
                string str = "";
                for (int i = 0; i < strFL.Length; i++)
                {
                    if (i == strFL.Length-1)
                    {
                        str += strFL[i];
                    }
                    else
                    {
                        str += strFL[i] + "','";
                    }
                }
                strSql.Append(@" AND AbcId in ('"+ str + "')");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (AbiName LIKE @keyword
                                    OR AbiSex LIKE @keyword
                                    OR AbiCompanyName LIKE @keyword
                                    OR AbiDuty LIKE @keyword
 OR AbiPhone LIKE @keyword
                                    OR AbiQq LIKE @keyword
                                    OR AbiAddr LIKE @keyword
                                    OR AbiCompanyPhone LIKE @keyword
                                    OR AbiHomeAddr LIKE @keyword
                                    OR AbiHomePhone LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
          
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

    }
}