//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// MFG_SCLH[MFG_SCLH]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.22 09:06</date>
    /// </author>
    /// </summary>
    public class MFG_SCLHBll : RepositoryFactory<MFG_SCLH>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            Type type = typeof(MFG_SCLH);
            PropertyInfo[] props = type.GetProperties();
           
            sb.Append(@"SELECT ");
            for (int i = 0; i < props.Length; i++)
            {
                sb.Append(props[i].Name);
                if (i < props.Length - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append(" FROM MFG_SCLH WHERE 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND nr = '{0}'", keywords);
            }
            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }

        public DataTable GetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            Type type = typeof(MFG_SCLH);
            PropertyInfo[] props = type.GetProperties();
            string html="";
            if (keywords!="")
            {
                html=" and shmc like'%"+keywords+"%'";
            }
            sb.Append(@" select *,CONVERT(varchar, sj, 120 )tis,
   (select top 1 pc from MFG_SCLHSub where scxap=(case when sbbh='DPH-03-034' then '¶¯Æ½ºâ£¨»ô·òÂü-2£©' when sbbh='DPH-01-016' then '¶¯Æ½ºâ£¨»ô·òÂü-1£©' else '' end)
  and jhpb like '%'+bc+'%' and convert(varchar(10),CreateDate ,120)=convert(varchar(10),sj ,120) ) pc ,
  (select top 1 wo from MFG_SCLHSub where scxap=(case when sbbh='DPH-03-034' then '¶¯Æ½ºâ£¨»ô·òÂü-2£©' when sbbh='DPH-01-016' then '¶¯Æ½ºâ£¨»ô·òÂü-1£©' else '' end)
  and jhpb like '%'+bc+'%' and convert(varchar(10),CreateDate ,120)=convert(varchar(10),sj ,120) ) jgd 
 from (

 select id,shmc,sbbh,s1,s2,s3,s4,x1,x2,x3,x4,sj,
 (case when sj>=convert(varchar(10),sj ,120)+'  08:30:00' and sj<convert(varchar(10),sj ,120)+' 17:00:00' then'°×'
 when sj>=convert(varchar(10),sj ,120)+'  17:00:00' and sj<convert(varchar(10),sj+1 ,120)+' 00:30:00' then'ÖÐ' 
  when sj>=convert(varchar(10),sj ,120)+'  00:30:00' and sj<convert(varchar(10),sj+1 ,120)+'  08:30:00' then'Ò¹' else '°×' end 
  ) bc from AIÖÇÄÜÖÊ¼ìÊý¾Ý  
  ) t where 1=1 "+html+" ");
            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }
    }
}