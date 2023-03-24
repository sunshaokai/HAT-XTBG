//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_FirstSubject[OA_FirstSubject]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 13:35</date>
    /// </author>
    /// </summary>
    public class MFG_刀具登记Bll : RepositoryFactory<MFG_刀具登记>
    {
        public System.Data.DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"   select * from MFG_刀具登记 where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and sbm like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public System.Data.DataTable JJGetPageList(string keywords,string kewus, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"  	  	 select id,库位编码,料号,工具名称,在库状态,(case when 在库状态='已借出' then ( select top 1 partCode from [10.2.50.27].myoa.dbo.T_Crib_Tool_Borrow where t.ID= ToolId) else '' end ) 加工单,(case when 在库状态='已借出' then ( select top 1 sbbh from [10.2.50.27].myoa.dbo.T_Crib_Tool_Borrow where t.ID= ToolId) else '' end ) 设备,(case when 在库状态='已借出' then (select UserName from S_User where ID=( select top 1 BorrowUser from [10.2.50.27].myoa.dbo.T_Crib_Tool_Borrow where t.ID= ToolId)) else '' end ) 借出人 from (
	 select a.ID,CellCode 库位编码,ToolCode 料号,CellName 工具名称,case when InState ='1' then '在库' when InState='2' then '已借出' else '' end 在库状态 from [10.2.50.27].myoa.dbo.T_Crib_Tool a
	 left join [10.2.50.27].myoa.dbo.T_Crib_Cell b on a.CellId=b.ID
	-- left join T_Crib_Tool_Borrow c on a.ID=c.ToolId
	  WHERE a.Marks=1  and a.CellId IN(SELECT ID FROM [10.2.50.27].myoa.dbo.T_Crib_Cell WHERE Marks=1 AND StoreId='{0}') and ScrapState ='1' and ToolCode <>'' 
	  ) t where 在库状态='已借出' ",keywords);
            if (!string.IsNullOrEmpty(kewus))
            {
                sb.Append(@" and ( 料号 like '%" + kewus + "%' or 工具名称 like '%" + kewus + "%' )");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"    		  	select *,(select top 1 PersonApply from PR_ApplyMaster l where PRNumber=prh) sqr from (
select (case when yjwcrq>CONVERT(varchar(10),GETDATE(),120) then '15' else '' end )  sd,*,(	select top 1 boolstate from PR_ApplyMaster a
	    left join PR_ApplyItem b on a.ID=b.ParentID where PRNumber=prh) ja from (
	    select ( select ShortName from Base_Department where FullName=sqbm) bm,( select top 1 Po from PR_ApplyMaster where PRNumber=prh) apos,
		(select top 1 purord from [10.2.50.27].myoa.[dbo].T_PO_PurOrdMaster where eprnum=prh) tpo ,* from Base_przt where 1=1 
		and ( prcon = '否' or prcon is null or  prcon ='==请选择=='  or prcon='' )
	    ) t
	
) g where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and prh like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public System.Data.DataTable GetPageListTos(string keywords,string PR,string clpr, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
         
            sb.Append(@"   select *,( select top 1 Po from PR_ApplyMaster where PRNumber=prh) apos from Base_przt where 1=1 and ( prcon = '否' or prcon is null or  prcon ='==请选择==' ) and mqzt<>'完' ");
            if (!string.IsNullOrEmpty(PR)|| !string.IsNullOrEmpty(clpr))
            {
                sb.Append(@" and prh in ('"+PR+"','"+clpr+"')");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}