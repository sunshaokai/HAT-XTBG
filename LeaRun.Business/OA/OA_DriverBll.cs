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
using LeaRun.DataAccess;
using System;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_Driver[OA_Driver]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.05 11:12</date>
    /// </author>
    /// </summary>
    public class OA_DriverBll : RepositoryFactory<OA_Driver>
    {
        public DataTable GetPageList(string startdate, string enddate, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from [dbo].[OA_SendCarOrder] a
left join [dbo].[OA_ApplicationCar] b on a.AcId = b.AcId
left join [dbo].[OA_Driver] c on a.DriverUserId = c.DriverId
left join [dbo].[OA_AutomobileArchives] d on a.AmaId = d.AmaId where 1=1 ");
            if (!string.IsNullOrEmpty(startdate) && startdate != "")
            {
                strSql.Append(@" AND b.ApplicationStartDate>= '" + startdate + "'");
            }
            if (!string.IsNullOrEmpty(enddate) && enddate != " 23:59:59")
            {
                strSql.Append(@" AND b.ApplicationStartDate<= '" + enddate + "'");
            }
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        /// <summary>
        /// 获取所有车辆
        /// </summary>
        /// <param name="startdate"></param>
        /// <param name="enddate"></param>
        /// <param name="ParameterJson"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageListCar()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select LicensePlateNum from [dbo].[OA_AutomobileArchives] order by LicensePlateNum");
            DataTable ListData = Repository().FindDataSetBySql(strSql.ToString()).Tables[0]; 
            return ListData;
        }

        /// <summary>
        /// 获取所有驾驶员
        /// </summary>
        /// <param name="startdate"></param>
        /// <param name="enddate"></param>
        /// <param name="ParameterJson"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageListDriver()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select DriverName from [dbo].[OA_Driver]");
            DataTable ListData = Repository().FindDataSetBySql(strSql.ToString()).Tables[0]; 
            return ListData;
        }


        public DataTable GetPageListDriver2(string startdate, string enddate)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
          
            strSql.Append(@"select a.DriverName,t.LicensePlateNum,t.ApplicationStartDate,t.ApplicationEndDate, datepart(hour,t.ApplicationStartDate) as startdate, datepart(hour,t.ApplicationEndDate) as enddate from [dbo].[OA_Driver] a
left join (select c.DriverId, b.ApplicationStartDate, b.ApplicationEndDate, d.LicensePlateNum from [dbo].[OA_SendCarOrder] a
left join [dbo].[OA_ApplicationCar] b on a.AcId = b.AcId
left join [dbo].[OA_Driver] c on a.DriverUserId = c.DriverId
left join [dbo].[OA_AutomobileArchives] d on a.AmaId = d.AmaId
where 1=1 and ((b.ApplicationStartDate>= '" + startdate + @"' AND b.ApplicationStartDate<= '" + enddate + @"') or (b.ApplicationEndDate>= '" + startdate + @"' AND b.ApplicationEndDate<= '" + enddate + @"') or (b.ApplicationStartDate>= '" + startdate + @"' AND b.ApplicationEndDate<= '" + enddate + @"')
or (b.ApplicationStartDate<= '" + startdate + @"' AND b.ApplicationEndDate>= '" + enddate + @"')
)");
            //if (!string.IsNullOrEmpty(startdate))
            //{
            //    strSql.Append(@" AND (b.ApplicationStartDate>= '" + startdate + "'");
            //}
            //if (!string.IsNullOrEmpty(enddate))
            //{
            //    strSql.Append(@" AND b.ApplicationStartDate<= '" + enddate + "')");
            //}
            //if (!string.IsNullOrEmpty(startdate))
            //{
            //    strSql.Append(@" or (b.ApplicationEndDate>= '" + startdate + "'");
            //}
            //if (!string.IsNullOrEmpty(enddate))
            //{
            //    strSql.Append(@" AND b.ApplicationEndDate<= '" + enddate + "')");
            //}
            strSql.Append(@" ) t on a.DriverId = t.DriverId order by DriverName,LicensePlateNum");
           
            DataTable ListData = Repository().FindDataSetBySql(strSql.ToString()).Tables[0];

            //循环更改时间数据
            if (ListData != null && ListData.Rows.Count > 0)
            {
                DateTime dateTime = Convert.ToDateTime(startdate);
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    if (ListData.Rows[i]["ApplicationStartDate"].ToString() != "" && ListData.Rows[i]["ApplicationEndDate"].ToString() != "")
                    {
                        DateTime startTime = Convert.ToDateTime(ListData.Rows[i]["ApplicationStartDate"].ToString());
                        DateTime endTime = Convert.ToDateTime(ListData.Rows[i]["ApplicationEndDate"].ToString());
                        if ((startTime.Year < dateTime.Year) || (startTime.Month<dateTime.Month) || (startTime.Day < dateTime.Day))
                        {
                            ListData.Rows[i]["startdate"] = "0";
                        }
                        if ((endTime.Year > dateTime.Year) || (endTime.Month > dateTime.Month) || (endTime.Day > dateTime.Day))
                        {
                            ListData.Rows[i]["enddate"] = "24";
                        }
                    }
                   
                }
            }
            
            return ListData;
        }
    }
}