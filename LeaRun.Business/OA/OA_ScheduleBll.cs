//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using System;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_Schedule[OA_Schedule]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.08 16:26</date>
    /// </author>
    /// </summary>
    public class OA_ScheduleBll : RepositoryFactory<OA_Schedule>
    {
        public DataTable GetPageList(string isDepart)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string departId = ManageProvider.Provider.Current().DepartmentId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            //个人日程
            if (isDepart == "0")
            {
                strSql.Append(@"select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b
on a.CreateUserId = b.UserId where IsDepart=" + isDepart + " and a.CreateUserId='" + UserId + "'");
            }
            //部门日程有问题的
            else if (isDepart == "1")
            {
                strSql.Append(@" declare @departid varchar(36)
 set @departid = (select departmentid from Base_User where userid='" + UserId + @"')
select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b on a.CreateUserId = b.UserId where IsDepart=" + isDepart + "  and b.DepartmentId=@departid");
            }
            else if (isDepart == "3")
            {
                strSql.Append(@"select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b
on a.CreateUserId = b.UserId where a.CreateUserId='" + UserId + "' or a.DepartmentId='" + departId + "'");
            }
            //单位活动
            else if (isDepart == "4")
            {
                strSql.Append(@"select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b on a.CreateUserId = b.UserId where IsDepart=" + isDepart);
            }
            return Repository().FindDataSetBySql(strSql.ToString()).Tables[0];
        }

        public int UpdateSchedule(string starttime, string endtime, string jbnr, string title)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"update OA_Schedule set Evtstart='"+ starttime + "',Evtend='"+endtime+ "',Description='"+ jbnr + "' where title='"+ title + "'");
            return Repository().ExecuteBySql(strSql);
        }
    }
}