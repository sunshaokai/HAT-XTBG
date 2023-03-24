//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;


namespace LeaRun.Business
{
    /// <summary>
    /// HR_Assessment[HR_Assessment]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.10 10:35</date>
    /// </author>
    /// </summary>
    public class HR_AssessmentBll : RepositoryFactory<HR_Assessment>
    {
        public DataTable GableMAchievements(string keywords, ref JqGridParam jqgridparam)
        {

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select [id], [Name], [Post], [Worknumber], [EntryDate], [Trialdepartment], [Reportsto], [AssessmentDate], [QGroups], [QIrregularities], [QEnthusiasm], [QAbility], [QReflection], [ZGroups], [ZIrregularities], [ZEnthusiasm], [ZAbility], [ZReflection], [RGroups], [RIrregularities], [REnthusiasm], [RAbility], [Rreflection], [Groupsva], [Irregularities], [Enthusiasm], [Ability], [Reflection], [GroupsvaB], [IrregularitiesB], [EnthusiasmB], [AbilityB], [ReflectionB], [QTotalscore], [Totalscore], [TotalscoreB], [ZGSign], [ZGSignDate], [RSign], [RSignDate], [CEOSign], [CEOSignDate], [CEOResult], a.[State], a.[CreateDate], a.[CreateUserId], a.[CreateUserName], a.[ModifyDate], a.[ModifyUserId], a.[ModifyUserName] from HR_Assessment a
					left join Base_User b on a.Name=b.RealName
					where b.State!='已离职' and b.State!='放弃入职' and b.State is not null and ( CEOSign !='Peter Tang' or CEOSign is null  )");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (Name like '%{0}%' or Post like '%{0}%' or Worknumber like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

         public DataTable CSZYST(string keywords, ref JqGridParam jqgridparam)
        {

            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from Sys_邮件通用审批  where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
              //  sb.AppendFormat(@" ", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}