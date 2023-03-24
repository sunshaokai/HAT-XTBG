//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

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
    /// OA_SWJB[事务交办]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.27 10:28</date>
    /// </author>
    /// </summary>
    public class OA_SWJBBll : RepositoryFactory<OA_SWJB>
    {
        public DataTable GetPageList(string startTime, string endTime, string title, string state, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from (select *,isyq=(case 
when(state = '事务结束') then '事务结束'
when( getdate()<=jssj)    then '事务交办中'
                                    when(getdate()>jssj )   then '已逾期'    
                                    else   '任务未开始'  end) from oa_swjb) as a where 1=1 ");
            if (!string.IsNullOrEmpty(startTime) && startTime != "")
            {
                strSql.Append(@" AND jssj >= '" + startTime + "'");
            }
            if (!string.IsNullOrEmpty(endTime) && endTime != " 23:59:59")
            {
                strSql.Append(@" AND jssj <= '" + endTime + "'");
            }
            if (!string.IsNullOrEmpty(title))
            {
                strSql.Append(@" AND  title like '%" + title + "%'");
            }
            if (!string.IsNullOrEmpty(state))
            {
                if(state != "undefined")
                {
                    strSql.Append(@" AND  isyq = '" + state + "'");
                }
            }

            //判断是否是领导角色，如果是领导角色的话可以查看所有数据，如果不是，之有交办人和处理人可以查看数据
            int ldjsCount = 0;
            if (ManageProvider.Provider.Current().ObjectId != null)
            {
                string[] objectid = ManageProvider.Provider.Current().ObjectId.Split(',');

                for (int i = 0; i < objectid.Length; i++)
                {
                    DataTable dt = Repository().FindTableBySql("select b.Category,b.FullName from [dbo].[Base_ObjectUserRelation] a left join base_roles b on a.objectid = b.roleid where objectid = '" + objectid[i] + "'");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["FullName"].ToString() == "领导角色")
                        {
                            ldjsCount++;
                        }
                    }
                }
            }

            if (ldjsCount == 0)
            {
                if (userId=="admin")
                {

                }
                else
                {
                    strSql.Append(@" and jbrid = '" + userId + "'");
                }
              
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public DataTable GetPageListReport(string personId,string Code, ref JqGridParam jqgridparam)
        {
            //string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,isyq=(case 
when(a.state = '事务结束') then '已结束'
when(getdate()<=jssj)    then '正在处理中'
                                    when(getdate()>jssj )   then '已逾期'    
                                    else   '任务未开始'  end),wcsj=(select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc),
yqtime='',sjtime='',dgrwxl='',
isas=(case when ((select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc) > DATEADD(hour,1, jssj)) then '未按时' else '按时' end)
from oa_swjb a 
left join Base_User u on left(a.userid,36)=u.userid
left join Base_Department d on u.DepartmentId=d.DepartmentId where u.State <> '已离职' and u.Code <> 'admin' and u.IsHeader = 0");
          

            //判断是否是领导角色，如果是领导角色的话可以查看所有数据，如果不是，之有交办人和处理人可以查看数据
            int ldjsCount = 0;
            //if (ManageProvider.Provider.Current().ObjectId != null)
            //{
            //    string[] objectid = ManageProvider.Provider.Current().ObjectId.Split(',');

            //    for (int i = 0; i < objectid.Length; i++)
            //    {
            //        DataTable dt = Repository().FindTableBySql("select b.Category,b.FullName from [dbo].[Base_ObjectUserRelation] a left join base_roles b on a.objectid = b.roleid where objectid = '" + objectid[i] + "'");
            //        if (dt != null && dt.Rows.Count > 0)
            //        {
            //            if (dt.Rows[0]["FullName"].ToString() == "领导角色")
            //            {
            //                ldjsCount++;
            //            }
            //        }
            //    }
            //}

            if (!string.IsNullOrEmpty(personId))
            {
                strSql.Append(@" and a.userid like '"+personId+"%'");
            }

            if (ldjsCount == 0 && !ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(@" and d.Code = '"+ Code + "'");//部门成本中心
            }
            strSql.Append(@" order by a.userid asc,a.jssj desc");
            DataTable ListData = Repository().FindTableBySql(strSql.ToString());
            #region 对数据进行效率分析
            foreach (DataRow item in ListData.Rows)
            {
                if (item["jssj"].ToString() != "")
                {
                    
                    if (item["wcsj"].ToString() != "")
                    {
                        DateTime sjwcTime = Convert.ToDateTime(item["wcsj"]);

                        TimeSpan tsStar1 = new TimeSpan(8, 30, 0);
                        TimeSpan tsEnd1 = new TimeSpan(12, 0, 0);

                        TimeSpan tsStar2 = new TimeSpan(12, 30, 0);
                        TimeSpan tsEnd2 = new TimeSpan(17, 0, 0);
                        //if (ConfigHelper.AppSettings("isXlz").Contains(startTime.Month.ToString()))
                        //{
                        //    tsStar2 = new TimeSpan(13, 0, 0);
                        //    tsEnd2 = new TimeSpan(17, 30, 0);
                        //}
                        string strSqlDetail = "select * from OA_SWFK where swid='"+ item["id"].ToString() + "' and isjxz=0";
                        DataTable dt = DataFactory.Database().FindTableBySql(strSqlDetail);
                        decimal yqtime = 0, sjtime = 0;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DateTime startTime = Convert.ToDateTime(dt.Rows[i]["swkssj"]);
                            DateTime endTime = Convert.ToDateTime(dt.Rows[i]["swfksj"]);
                            //sjtime += (endTime - startTime).TotalMinutes;
                            sjtime += Convert.ToDecimal(DateTimeHelper.GetDateTimeSpan(startTime, endTime, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalMinutes);
                        }
                        
                        yqtime = Convert.ToDecimal(item["yqsj"].ToString());

                        ListData.Rows[ListData.Rows.IndexOf(item)]["sjtime"] = sjtime.ToString("0.00");
                        //工作效率=工作量（预期时间）÷工作时间 
                        if(sjtime == 0)
                        {
                            ListData.Rows[ListData.Rows.IndexOf(item)]["dgrwxl"] = "100.00";
                        }
                        else
                        {
                            ListData.Rows[ListData.Rows.IndexOf(item)]["dgrwxl"] = (yqtime / sjtime * 100).ToString("0.00");
                        }
                        
                       
                    }
                }
            }
           
            #endregion

            return ListData;
        }

        public DataTable GetPageListFK(string startTime, string endTime, string title, string state, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select *,isyq=(case 
when(state = '事务结束') then '已结束'
when(getdate()<=jssj)    then '正在处理中'
                                    when(getdate()>jssj )   then '已逾期'    
                                    else   '任务未开始'  end),isjxz=(select top 1 isjxz from oa_swfk b where b.swid=a.id order by swkssj desc) from oa_swjb a where 1=1 ");
            if (!string.IsNullOrEmpty(startTime) && startTime != "")
            {
                strSql.Append(@" AND jssj >= '" + startTime + "'");
            }
            if (!string.IsNullOrEmpty(endTime) && endTime != " 23:59:59")
            {
                strSql.Append(@" AND jssj <= '" + endTime + "'");
            }
            if (!string.IsNullOrEmpty(title))
            {
                strSql.Append(@" AND  title like '%" + title + "%'");
            }
            if (!string.IsNullOrEmpty(state))
            {
                strSql.Append(@" AND  state = '" + state + "'");
            }

            //判断是否是领导角色，如果是领导角色的话可以查看所有数据，如果不是，只有交办人和处理人可以查看数据
            int ldjsCount = 0;
            if (ManageProvider.Provider.Current().ObjectId != null)
            {
                string[] objectid = ManageProvider.Provider.Current().ObjectId.Split(',');

                for (int i = 0; i < objectid.Length; i++)
                {
                    DataTable dt = Repository().FindTableBySql("select b.Category,b.FullName from [dbo].[Base_ObjectUserRelation] a left join base_roles b on a.objectid = b.roleid where objectid = '" + objectid[i] + "'");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["FullName"].ToString() == "领导角色")
                        {
                            ldjsCount++;
                        }
                    }
                }
            }

            if (ldjsCount == 0)
            {
                strSql.Append(@" and (userid like '%" + userId + "%' )");
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
        public DataTable SetSWFKNR(string swjbid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from oa_swfk where 1=1 and swid='" + swjbid + "' order by swfksj");
           
            DataTable ListData = Repository().FindTableBySql(strSql.ToString());
            return ListData;
        }

        /// <summary>
        /// 得到所有与id相关的进行中的任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataTable GetTasksInfo(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                string sql = string.Format(@"select * from (select *,isyq=(case 
                        when(state = '事务结束') then '事务结束'
                        when(getdate() <= jssj)    then '事务交办中'
                        when(getdate() > jssj)   then '已逾期'    
                        else   '任务未开始'  end) from oa_swjb) as a where 1 = 1  AND (a.isyq = '事务交办中' or a.isyq = '已逾期' or a.isyq = '任务未开始')  and(a.userid like '%{0}%' or a.jbrid = '{0}' or a.xqruserid = '{0}')", id);
                return Repository().FindTableBySql(sql);
            }
            else
            {
                return null;
            }

        }

    }
}