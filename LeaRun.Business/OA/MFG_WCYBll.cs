//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// MFG_QXY[MFG-切削液管理]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.05.14 08:50</date>
    /// </author>
    /// </summary>
    public class MFG_WCYBll : RepositoryFactory<MFG_WCY>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from MFG_WCY where 1=1");
            strSql.Append(@" AND (S_SBMC LIKE @keyword
                                    OR S_SBXH LIKE @keyword
                                    OR S_SBBH LIKE @keyword)");
            parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable OAGetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from 协同_保养记录表 where 1=1 and bid='"+keywords+"'");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListByYear()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"drop table qxyTemp1
select *,DATEADD(MONTH,t.S_GHZQ,t.S_SCGHSJ) as Content,ghldw=(case when S_GHL='2' then '△3' when S_GHL='3' then '☆4' else '' end) into qxyTemp1 from  MFG_WCY t where YEAR(DATEADD(MONTH,t.S_GHZQ,t.S_SCGHSJ)) = year(GETDATE())
delete from qxyTemp1
declare @i int 
set @i  = 1
while(@i<=12)
begin
insert into qxyTemp1
select *,DATEADD(MONTH,t.S_GHZQ*@i,t.S_SCGHSJ) as Content,ghldw=(case when S_GHL='2' then '△3' when S_GHL='3' then '☆4' else '' end)  from MFG_WCY t where YEAR(DATEADD(MONTH,t.S_GHZQ*@i,t.S_SCGHSJ)) = YEAR(GETDATE())
set @i = @i + 1
end
select * from qxyTemp1 order by S_SBMC ASC
");
            DataTable dt = Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
            return dt;
        }
        public DataTable GetSbList(string indistinc)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.ID,TemplateName,MeCode,
(select Name from S_Code m where CodeGroup='2012' and a.menum=m.Code) as 'MeNum',
MeNumDesc,
(select DeviceDesc from [MYOA].[dbo].[T_Me_Device] k where a.Device = k.Device) as 'DeviceDesc',
(select Sbbh from [MYOA].[dbo].[T_Me_Device] k where a.Device = k.Device) as 'Sbbh',
(select Ggxh from [MYOA].[dbo].[T_Me_Device] k where a.Device = k.Device) as 'Ggxh',
b.ToolCode,b.Comments,
(select top 1 c.FormatSpecification from [MYOA].[dbo].[T_Crib_Cell] c where dbo.GetLhByMeToolDetail(b.ToolCode) =  c.CellFormat) as FormatSpecification,
(select top 1 c.CellFormat from T_Crib_Cell c where dbo.GetLhByMeToolDetail(b.ToolCode) =  c.CellFormat) as CellFormat
 from [MYOA].[dbo].[T_Me_ProcessingData] a 
left join [MYOA].[dbo].[T_Me_ProcessingDataDetail] b on a.id=b.MeToolId
where a.MeCode =  '" + indistinc + "' order by MeNum");
            //DataTable dt = Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
            DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(strSql.ToString());
            return dt;
        }
    }
}