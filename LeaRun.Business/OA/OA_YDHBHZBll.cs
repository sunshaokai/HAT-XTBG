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
using System.Net;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_YDHBHZ[OA_YDHBHZ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.22 10:06</date>
    /// </author>
    /// </summary>
    public class OA_YDHBHZBll : RepositoryFactory<OA_YDHBHZ>
    {
        public DataTable GetPageList(string FlowID,string hbyf, string title, string hbnr, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string userid = ManageProvider.Provider.Current().UserId;
            string username = ManageProvider.Provider.Current().UserName;
           
            strSql.Append(@"if not exists (select * from OA_YDHBHZ where hbyf='" + hbyf + @"')
        begin
			declare @newid varchar(36)
			set @newid = newid()
			insert into OA_YDHBHZ (id, userid, username,hbyf, title, hbnr)
			values(@newid,'" + userid + @"','" + username + @"','" + hbyf + @"','"+title+ @"','" + hbnr + @"')
		end
");
            int success = Repository().ExecuteBySql(strSql);
            string sql = "select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate, k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from OA_YDHBHZ a left join ND" + FlowID + "Rpt f  ON a.id = f.keyvalue left join WF_GenerWorkFlow k on f.oid = k.workid";
            DataTable ListData = Repository().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public DataTable GetPageListTwo(string FlowID, string hbyf, string title, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string userid = ManageProvider.Provider.Current().UserId;
            string username = ManageProvider.Provider.Current().UserName;
           
            string sql = "select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate, k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID from OA_YDHBHZ a left join ND" + FlowID + "Rpt f  ON a.id = f.keyvalue left join WF_GenerWorkFlow k on f.oid = k.workid";
            DataTable ListData = Repository().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        //public DataTable GetTopTenData()
        //{
        //    string userId = ManageProvider.Provider.Current().UserId;
        //    StringBuilder strSql = new StringBuilder();
           
        //    string sql = "select Top 10 a.* from OA_YDHBHZ a left join ND201Rpt f  ON a.id = f.keyvalue where f.wfsta = 1 order by kssj desc";
        //    DataTable ListData = Repository().FindTableBySql(sql.ToString());
        //    return ListData;
        //}
    }
}