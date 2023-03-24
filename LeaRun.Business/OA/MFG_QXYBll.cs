//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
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
    /// MFG_QXY[MFG-ÇÐÏ÷Òº¹ÜÀí]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.05.14 08:50</date>
    /// </author>
    /// </summary>
    public class MFG_QXYBll : RepositoryFactory<MFG_QXY>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from [dbo].[MFG_QXY] where 1=1 ");
            strSql.Append(@" AND (sbmc LIKE @keyword
                                    OR sbbh LIKE @keyword
                                    OR ghzq LIKE @keyword
                                    OR ghl LIKE @keyword)");
            parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListByYear()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"drop table qxyTemp
select *,DATEADD(MONTH,t.ghzq,t.scghsj) as Content,ghldw=(ghl+'(¡÷/Éý)') into qxyTemp from  MFG_QXY t where YEAR(DATEADD(MONTH,t.ghzq,t.scghsj)) = year(GETDATE())
delete from qxyTemp
declare @i int 
set @i  = 1
while(@i<=12)
begin
insert into qxyTemp
select *,DATEADD(MONTH,t.ghzq*@i,t.scghsj) as Content,ghldw=(ghl+'(¡÷/Éý)')  from MFG_QXY t where YEAR(DATEADD(MONTH,t.ghzq*@i,t.scghsj)) = YEAR(GETDATE())
set @i = @i + 1
end
select * from qxyTemp order by sbmc ASC

");
            DataTable dt = Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
            return dt;
        }
        public DataTable GetSbList(string indistinc)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.ID,TemplateName,MeCode,
(select top 1 Name from S_Code m where CodeGroup='2012' and a.menum=m.Code) as 'MeNum',
MeNumDesc,
(select top 1 DeviceDesc from [MYOA].[dbo].[T_Me_Device] k where a.Device = k.Device) as 'DeviceDesc',
(select top 1 Sbbh from [MYOA].[dbo].[T_Me_Device] k where a.Device = k.Device) as 'Sbbh',
(select top 1 Ggxh from [MYOA].[dbo].[T_Me_Device] k where a.Device = k.Device) as 'Ggxh',
b.ToolCode,b.Comments,
(select top 1 c.FormatSpecification from [MYOA].[dbo].[T_Crib_Cell] c where dbo.GetLhByMeToolDetail(b.ToolCode) =  c.CellFormat) as FormatSpecification,
(select top 1 c.CellFormat from T_Crib_Cell c where dbo.GetLhByMeToolDetail(b.ToolCode) =  c.CellFormat) as CellFormat
 from [MYOA].[dbo].[T_Me_ProcessingData] a 
left join [MYOA].[dbo].[T_Me_ProcessingDataDetail] b on a.id=b.MeToolId
where a.MeCode = '"+indistinc+"' order by MeNum");
            //DataTable dt = Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
            DataTable dt=DataFactory.Database("MYOA_SqlServer").FindTableBySql(strSql.ToString());
            return dt;
        }
    }
}