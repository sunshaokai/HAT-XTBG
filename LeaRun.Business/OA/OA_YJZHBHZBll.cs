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
    /// OA_YJZHBHZ[OA_YJZHBHZ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.22 10:06</date>
    /// </author>
    /// </summary>
    public class OA_YJZHBHZBll : RepositoryFactory<OA_YJZHBHZ>
    {
        public DataTable GetPageList(string FlowID,string strz, string StartTime, string EndTime,string title, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string userid = ManageProvider.Provider.Current().UserId;
            string username = ManageProvider.Provider.Current().UserName;
            strSql.Append(@"if not exists (select * from OA_YJZHBHZ where strz='" + strz + @"')

        begin
			declare @newid varchar(36)
			set @newid = newid()
			insert into OA_YJZHBHZ (id, userid, username, kssj, jssj, strz, title)
			values(@newid,'" + userid + @"','" + username + @"','"+StartTime+@"','"+EndTime+@"','" + strz + @"','"+title+@"')
			insert into OA_YJZHBHZSub (id, mainid, idx, rq, xq, dd, nr, cjldid, cjldname, phksid, phksname, ksphrid, ksphrname) 
			select b.id,@newid,b.idx,b.rq,b.xq,b.dd,b.nr,b.cjldid,b.cjldname,b.phksid,b.phksname,b.ksphrid,b.ksphrname from OA_YJZHB a left join OA_YJZHBSub b on	a.id=b.mainid
			left join ND199Rpt f  ON a.id = f.keyvalue
			where f.wfsta=1 and a.strz='" + strz + @"'
		end
		else
		begin
		declare @id varchar(36)
		set @id=(select id from OA_YJZHBHZ where strz='" + strz + @"' and userid='" + userid + @"')
			delete from OA_YJZHBHZSub where mainid=@id
			insert into OA_YJZHBHZSub (id, mainid, idx, rq, xq, dd, nr, cjldid, cjldname, phksid, phksname, ksphrid, ksphrname) 
			select b.id,@id,b.idx,b.rq,b.xq,b.dd,b.nr,b.cjldid,b.cjldname,b.phksid,b.phksname,b.ksphrid,b.ksphrname from OA_YJZHB a left join OA_YJZHBSub b on	a.id=b.mainid
			left join ND199Rpt f  ON a.id = f.keyvalue
			where f.wfsta=1 and a.strz='" + strz + @"'
		end

");
            int success = Repository().ExecuteBySql(strSql);
            string sql = "select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate, k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID from OA_YJZHBHZ a left join ND" + FlowID + "Rpt f  ON a.id = f.keyvalue left join WF_GenerWorkFlow k on f.oid = k.workid";
            DataTable ListData = Repository().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public DataTable GetPageListTwo(string FlowID, string strz, string StartTime, string EndTime, string title, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string userid = ManageProvider.Provider.Current().UserId;
            string username = ManageProvider.Provider.Current().UserName;
           
            string sql = "select a.*,f.wfsta,f.oid,f.flowendnode,f.wfstate, k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc) from OA_YJZHBHZ a left join ND" + FlowID + "Rpt f  ON a.id = f.keyvalue left join WF_GenerWorkFlow k on f.oid = k.workid";
            DataTable ListData = Repository().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public DataTable GetTopTenData()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
           
            string sql = "select Top 10 a.* from OA_YJZHBHZ a left join ND201Rpt f  ON a.id = f.keyvalue where f.wfsta = 1 order by kssj desc";
            DataTable ListData = Repository().FindTableBySql(sql.ToString());
            return ListData;
        }
    }
}