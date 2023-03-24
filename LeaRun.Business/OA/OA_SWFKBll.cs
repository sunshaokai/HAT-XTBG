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
    /// OA_SWFK[事务反馈]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.27 10:28</date>
    /// </author>
    /// </summary>
    public class OA_SWFKBll : RepositoryFactory<OA_SWFK>
    {
        public DataTable GetPageList(ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select b.id,a.state as isjs,swjbid=a.id,a.title,a.jbnr,b.swfknr,b.swfksj,b.state  from oa_swjb a left join oa_swfk b on a.id=b.swid where 1=1 ");
            //判断是否是领导角色，如果是领导角色的话可以查看所有数据，如果不是，之有交办人和处理人可以查看数据
            int ldjsCount = 0;
            if (ManageProvider.Provider.Current().ObjectId != null)
            {
                string[] objectid = ManageProvider.Provider.Current().ObjectId.Split(',');
                for (int i = 0; i < objectid.Length; i++)
                {
                    DataTable dt = Repository().FindTableBySql("select b.Category from [dbo].[Base_ObjectUserRelation] a left join base_roles b on a.objectid = b.roleid where objectid = '" + objectid[i] + "'");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["Category"].ToString() == "领导角色")
                        {
                            ldjsCount++;
                        }
                    }
                }
            }
           
            if (ldjsCount == 0)
            {
                strSql.Append(@" and (a.userid like '%" + userId + "%' or a.jbrid like '%" + userId + "%')");
            }
            
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}