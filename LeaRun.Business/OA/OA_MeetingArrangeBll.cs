//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// 会议安排
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.14 14:36</date>
    /// </author>
    /// </summary>
    public class OA_MeetingArrangeBll : RepositoryFactory<OA_MeetingArrange>
    {
        public DataTable GetPageList(string keyword, string FlowID,string StartTime,string EndTime, string SelType, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
          
            strSql.Append(@"SELECT u.* ,b.RealName as  ReleasePersonName,f.wfsta,f.flowendnode,f.wfstate,f.oid,
k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc),
c.FullName as hostdepartmentname  FROM OA_MeetingArrange u
left join Base_Department c on  u.HostDepartmentId=c.DepartmentId
 left join Base_User as b on b.UserId=u.ReleasePersonId
 LEFT JOIN ND" + FlowID + @"Rpt f  ON u.hyid = f.keyvalue
 left join WF_GenerWorkFlow k on f.oid = k.workid
 WHERE 1=1 and ReleasePersonId='" + ManageProvider.Provider.Current().UserId + "'");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND StartTime>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND StartTime<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( u.MeetingName like '%" + keyword + "%' or u.ConferenceRoom like '%" + keyword + "%' or  u.ConferenceType like '%" + keyword + "%') ");
            }
           
            if (SelType == "2")//我的会议
            {
                strSql.Append(@" AND( u.HostId = '" + UserId + "' or u.InformPeopleId like '%" + UserId + ",%' ) and f.wfsta='1' and u.StartTime>='" + DateTime.Now.ToString("yyyy-MM-dd") + "'");
            }
             
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetMyMeetingList(string keyword, string FlowID, ref JqGridParam jqgridparam)
        {
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@" select u.*,a.RealName as HostNameTemp,b.RealName as  ReleasePersonName,f.wfsta,f.oid,c.FullName as hostdepartmentname from OA_MeetingArrange u
left join Base_Department c on  u.HostDepartmentId=c.DepartmentId
 left join Base_User as b on b.UserId=u.ReleasePersonId
    left join Base_User as a on a.UserId=u.HostId
    LEFT JOIN ND" + FlowID + "Rpt f  ON u.hyid = f.keyvalue WHERE 1=1 AND (InformPeopleName like '%" + UserName + "%' or a.RealName like '%" + UserName + "%') and EndTime>'" + DateTime.Now.ToShortDateString() + "' and f.WFSta='1'");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( u.MeetingName like '%" + keyword + "%' or u.ConferenceRoom like '%" + keyword + "%' or  u.ConferenceType like '%" + keyword + "%') ");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable GetListAll(string DataDictionaryId)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT * FROM Base_DataDictionaryDetail where DataDictionaryId='" + DataDictionaryId + "'");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetListMeetArrange(string startTime, string code)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select Code,FullName, cast(datediff(SS,StartTime,EndTime)/3600.00 as decimal(9,2)) as xss,StartTime,EndTime from Base_DataDictionaryDetail a
left join [dbo].[OA_MeetingArrange] b
left join ND166Rpt c on b.hyid = c.keyvalue
on a.Code=b.ConferenceRoom
where DataDictionaryId='3c4a20fc-1d6a-4510-b86c-31d5fd08a04a' and b.StartTime>'" + startTime + "' and c.wfsta = 1 and Code='"+code+"' order by a.Code,b.StartTime");
            DataTable dt = Repository().FindTableBySql(strSql.ToString());
            DataTable dtTemp = new DataTable();
            dtTemp.Columns.Add("code", typeof(string));
            dtTemp.Columns.Add("xs", typeof(string));
            dtTemp.Columns.Add("xh", typeof(string));
            dtTemp.Columns.Add("state", typeof(string));
            DateTime stTime = Convert.ToDateTime(startTime);//当天开始时间
            int k = 1;
            DateTime edTempDate = new DateTime();
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DateTime stDate = Convert.ToDateTime(dt.Rows[i]["StartTime"].ToString());//起始时间
                    DateTime edDate = Convert.ToDateTime(dt.Rows[i]["EndTime"].ToString());//结束时间
                   
                    if (stDate == stTime)
                    {
                        DataRow dr = dtTemp.NewRow();
                        dr["code"] = dt.Rows[i]["Code"].ToString();
                        dr["xs"] = dt.Rows[i]["xss"].ToString();
                        dr["xh"] = k.ToString();
                        dr["state"] = "空闲【从" + stDate + "到" +edDate + "】";
                        dtTemp.Rows.Add(dr);
                        k++;
                    }
                    else if (stDate > stTime)
                    {
                        if (k == 1)
                        {
                            /***增加第一条数据开始***/
                            TimeSpan ts = stDate - stTime;
                            DataRow dr = dtTemp.NewRow();
                            dr["code"] = dt.Rows[i]["Code"].ToString();
                            dr["xs"] = ts.TotalHours.ToString("0.00");
                            dr["xh"] = k.ToString();
                            dr["state"] = "空闲【从" + stTime + "到" + stDate + "】";
                            k++;
                            dtTemp.Rows.Add(dr);
                            /***增加第一条数据结束***/

                            /***增加原始数据中的第一条数据开始***/
                            DataRow drOld = dtTemp.NewRow();
                            drOld["code"] = dt.Rows[i]["Code"].ToString();
                            drOld["xs"] = dt.Rows[i]["xss"].ToString();
                            drOld["xh"] = k.ToString();
                            drOld["state"] = "占用【从" + stDate + "到" + edDate + "】";
                            k++;
                            dtTemp.Rows.Add(drOld);
                            /***增加原始数据中的第一条数据结束***/
                        }
                        else
                        {
                            /***增加第N条数据开始***/
                            TimeSpan ts = stDate - edTempDate;
                            DataRow dr = dtTemp.NewRow();
                            dr["code"] = dt.Rows[i]["Code"].ToString();
                            dr["xs"] = ts.TotalHours.ToString("0.00");
                            dr["xh"] = k.ToString();
                            dr["state"] = "空闲【从" + edTempDate + "到" + stDate + "】";
                            k++;
                            dtTemp.Rows.Add(dr);
                            /***增加第N条数据结束***/

                            /***增加原始数据中的第N条数据开始***/
                            DataRow drOld = dtTemp.NewRow();
                            drOld["code"] = dt.Rows[i]["Code"].ToString();
                            drOld["xs"] = dt.Rows[i]["xss"].ToString();
                            drOld["xh"] = k.ToString();
                            drOld["state"] = "占用【从" + stDate + "到" + edDate + "】";
                            k++;
                            dtTemp.Rows.Add(drOld);
                            /***增加原始数据中的第N条数据结束***/
                        }
                    }
                    edTempDate = edDate;
                }
            }
            if (dtTemp.Rows.Count == 0)
            {
                DataRow dr = dtTemp.NewRow();
                dr["code"] = code;
                dr["xs"] = "24";
                dr["xh"] = (1000).ToString();
                dr["state"] = "空闲【从0点到24点】";
                dtTemp.Rows.Add(dr);
            }
            else
            {
                DataRow dr = dtTemp.NewRow();
                /***增加最后一条数据开始***/
                TimeSpan ts = stTime.AddDays(1) - edTempDate;
                dr["code"] = dt.Rows[0]["Code"].ToString();
                dr["xs"] = ts.TotalHours.ToString("0.00");
                dr["xh"] = k.ToString();
                dr["state"] = "空闲【从" + edTempDate + "到24点】";
                k++;
                dtTemp.Rows.Add(dr);
                /***增加最后一条数据结束***/
            }
            return dtTemp;
        }

        public DataTable GetListMeetParlorArrange(string startTime, string code)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select Code,FullName, cast(datediff(SS,StartTime,EndTime)/3600.00 as decimal(9,2)) as xss,StartTime,EndTime from Base_DataDictionaryDetail a
left join [dbo].[OA_MeetingArrange] b
left join ND166Rpt c on b.hyid = c.keyvalue
on a.Code=b.Parlor
where DataDictionaryId='88517a4f-4704-4ef6-a615-aab790472802' and b.StartTime>'" + startTime + "' and c.wfsta = 1 and Code='" + code + "' order by a.Code,b.StartTime");
            DataTable dt = Repository().FindTableBySql(strSql.ToString());
            DataTable dtTemp = new DataTable();
            dtTemp.Columns.Add("code", typeof(string));
            dtTemp.Columns.Add("xs", typeof(string));
            dtTemp.Columns.Add("xh", typeof(string));
            dtTemp.Columns.Add("state", typeof(string));
            DateTime stTime = Convert.ToDateTime(startTime);//当天开始时间
            int k = 1;
            DateTime edTempDate = new DateTime();
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DateTime stDate = Convert.ToDateTime(dt.Rows[i]["StartTime"].ToString());//起始时间
                    DateTime edDate = Convert.ToDateTime(dt.Rows[i]["EndTime"].ToString());//结束时间

                    if (stDate == stTime)
                    {
                        DataRow dr = dtTemp.NewRow();
                        dr["code"] = dt.Rows[i]["Code"].ToString();
                        dr["xs"] = dt.Rows[i]["xss"].ToString();
                        dr["xh"] = k.ToString();
                        dr["state"] = "空闲【从" + stDate + "到" + edDate + "】";
                        dtTemp.Rows.Add(dr);
                        k++;
                    }
                    else if (stDate > stTime)
                    {
                        if (k == 1)
                        {
                            /***增加第一条数据开始***/
                            TimeSpan ts = stDate - stTime;
                            DataRow dr = dtTemp.NewRow();
                            dr["code"] = dt.Rows[i]["Code"].ToString();
                            dr["xs"] = ts.TotalHours.ToString("0.00");
                            dr["xh"] = k.ToString();
                            dr["state"] = "空闲【从" + stTime + "到" + stDate + "】";
                            k++;
                            dtTemp.Rows.Add(dr);
                            /***增加第一条数据结束***/

                            /***增加原始数据中的第一条数据开始***/
                            DataRow drOld = dtTemp.NewRow();
                            drOld["code"] = dt.Rows[i]["Code"].ToString();
                            drOld["xs"] = dt.Rows[i]["xss"].ToString();
                            drOld["xh"] = k.ToString();
                            drOld["state"] = "占用【从" + stDate + "到" + edDate + "】";
                            k++;
                            dtTemp.Rows.Add(drOld);
                            /***增加原始数据中的第一条数据结束***/
                        }
                        else
                        {
                            /***增加第N条数据开始***/
                            TimeSpan ts = stDate - edTempDate;
                            DataRow dr = dtTemp.NewRow();
                            dr["code"] = dt.Rows[i]["Code"].ToString();
                            dr["xs"] = ts.TotalHours.ToString("0.00");
                            dr["xh"] = k.ToString();
                            dr["state"] = "空闲【从" + edTempDate + "到" + stDate + "】";
                            k++;
                            dtTemp.Rows.Add(dr);
                            /***增加第N条数据结束***/

                            /***增加原始数据中的第N条数据开始***/
                            DataRow drOld = dtTemp.NewRow();
                            drOld["code"] = dt.Rows[i]["Code"].ToString();
                            drOld["xs"] = dt.Rows[i]["xss"].ToString();
                            drOld["xh"] = k.ToString();
                            drOld["state"] = "占用【从" + stDate + "到" + edDate + "】";
                            k++;
                            dtTemp.Rows.Add(drOld);
                            /***增加原始数据中的第N条数据结束***/
                        }
                    }
                    edTempDate = edDate;
                }
            }
            if (dtTemp.Rows.Count == 0)
            {
                DataRow dr = dtTemp.NewRow();
                dr["code"] = code;
                dr["xs"] = "24";
                dr["xh"] = (1000).ToString();
                dr["state"] = "空闲【从0点到24点】";
                dtTemp.Rows.Add(dr);
            }
            else
            {
                DataRow dr = dtTemp.NewRow();
                /***增加最后一条数据开始***/
                TimeSpan ts = stTime.AddDays(1) - edTempDate;
                dr["code"] = dt.Rows[0]["Code"].ToString();
                dr["xs"] = ts.TotalHours.ToString("0.00");
                dr["xh"] = k.ToString();
                dr["state"] = "空闲【从" + edTempDate + "到24点】";
                k++;
                dtTemp.Rows.Add(dr);
                /***增加最后一条数据结束***/
            }
            return dtTemp;
        }
    }
}