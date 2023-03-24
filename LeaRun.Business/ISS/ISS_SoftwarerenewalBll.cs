//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// ISS_Softwarerenewal[ISS_Softwarerenewal]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.04 12:09</date>
    /// </author>
    /// </summary>
    public class ISS_SoftwarerenewalBll : RepositoryFactory<ISS_Softwarerenewal>
    {
        public System.Data.DataTable GetPageList( string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select  *,dateadd(m,cycle,LastRenewal)  as Duedate from ISS_Softwarerenewal where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and Realname like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListByYear()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select id,Project,Number,convert(varchar(10),LastRenewal,20) as LastRenewal,Cycle,Maintenancecompany,Name,NowRenewal,Phone,  DATEADD(MONTH,Cycle,convert(varchar(10),LastRenewal,20)) as Content, ghldw='¡÷'    from ISS_Softwarerenewal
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