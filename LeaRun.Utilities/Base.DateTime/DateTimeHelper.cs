//=====================================================================================
// All Rights Reserved , Copyright © Learun 2013
//=====================================================================================
using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Web.Services;
using LeaRun.DataAccess;
using System.Data;
using HAWebMvc.DaoNAdo;

namespace LeaRun.Utilities
{
    /// <summary>
    /// 日期帮助类
    /// </summary>
    public class DateTimeHelper
    {
        public static DateTime Now
        {
            get
            {
                return DateTime.Now;
            }
        }

        /// <summary>
        /// 获取当前日期短整型转化为日期格式
        /// </summary>
        /// <returns></returns>
        public static DateTime GetTodayShortDateTime()
        {
            return Convert.ToDateTime(DateTime.Now.ToShortDateString());
        }
        private static int GetWeekOfYearByDate(DateTime dtime)
        {
            //一.找到第一周的最后一天（先获取1月1日是星期几，从而得知第一周周末是几）
            int firstWeekend = 7 - Convert.ToInt32(DateTime.Parse(dtime.Year + "-1-1").DayOfWeek);

            //二.获取今天是一年当中的第几天
            int currentDay = dtime.DayOfYear;
            //三.（今天 减去 第一周周末）/7 等于 距第一周有多少周 再加上第一周的1 就是今天是今年的第几周了
            // 刚好考虑了惟一的特殊情况就是，今天刚好在第一周内，那么距第一周就是0 再加上第一周的1 最后还是1
            return Convert.ToInt32(Math.Ceiling((currentDay - firstWeekend) / 7.0)) + 1;
        }
        /// <summary> 
        /// 取指定日期是一年中的第几周 
        /// </summary> 
        /// <param name="dtime">给定的日期</param> 
        /// <returns>数字 一年中的第几周</returns> 
        public static int weekofyear(DateTime dtime)
        {
            int weeknum = 0;
            DateTime tmpdate = DateTime.Parse(dtime.Year.ToString() + "-1" + "-1");
            DayOfWeek firstweek = tmpdate.DayOfWeek;
            //if(firstweek) 
            for (int i = (int)firstweek + 1; i <= dtime.DayOfYear; i = i + 7)
            {
                weeknum = weeknum + 1;
            }
            return weeknum;
        }
        /// <summary>
        /// 短日期格式(yyyy/MM/dd)
        /// </summary>
        public static string ShortDate
        {
            get
            {
                return Now.ToString("yyyy/MM/dd");
            }
        }
        /// <summary>
        /// 长日期格式(yyyy月MM日dd日)
        /// </summary>
        public static string LongDate
        {
            get
            {
                return Now.ToString("yyyy月MM日dd日");
            }
        }
        /// <summary>
        /// 日期时间(yyyy/MM/dd HH:mm)
        /// </summary>
        public static string ShortDateTime
        {
            get
            {
                return Now.ToString("yyyy/MM/dd HH:mm");
            }
        }
        /// <summary>
        /// 日期时间(yyyy年MM月dd日 HH时mm分)
        /// </summary>
        public static string LongDateTime
        {
            get
            {
                return Now.ToString("yyyy年MM月dd日 HH时mm分");
            }
        }
        /// <summary>
        /// 日期时间(yyyy年MM月dd日 )
        /// </summary>
        public static string ShortToDateTime
        {
            get
            {
                return Now.ToString("yyyy年MM月dd日");
            }
        }
        /// <summary>
        /// 日期时间(yyyy年MM月dd日 HH时mm分)
        /// </summary>
        public static string LongTime
        {
            get
            {
                return Now.ToString("HH时mm分");
            }
        }

        /// <summary>
        /// 日期时间(yyyy年MM月dd日 HH时mm分)
        /// </summary>
        public static string ShortTime
        {
            get
            {
                return Now.ToString("HH:mm");
            }
        }
        /// <summary>
        /// 当前日期
        /// </summary>
        /// <returns></returns>
        public static string GetToday()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }
        public static string GetDateYr(int i)
        {
            return DateTime.Now.AddDays(i).ToString("MM月dd日");
        }
        /// <summary>
        /// 当前日期时分秒
        /// </summary>
        /// <returns></returns>
        public static string GetTodaymss()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        /// <summary>
        /// 当前日期自定义格式
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string GetToday(string format)
        {
            return DateTime.Now.ToString(format);
        }
        /// <summary>
        /// 当前日期 加添加，减天数 -1、1
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static string GetDate(int i)
        {
            DateTime dt = DateTime.Now;
            dt = dt.AddDays(i);
            return dt.ToString("yyyy-MM-dd");
        }
        /// <summary>
        /// 当前日期 加添加，减天数 -1、1
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static string GetDateByAddMonth(int i)
        {
            DateTime dt = DateTime.Now;
            dt = dt.AddMonths(i);
            return dt.ToString("yyyy-MM-dd");
        }
        public static string GetFirstDate()
        {
            DateTime now = DateTime.Now;
            DateTime d1 = new DateTime(now.Year, now.Month, 1);
            return d1.ToString("yyyy-MM-dd");
        }

        public static string GetLastDate()
        {
            DateTime now = DateTime.Now;
            DateTime d1 = new DateTime(now.Year, now.Month, 1);
            DateTime d2 = d1.AddMonths(1).AddDays(-1);
            return d2.ToString("yyyy-MM-dd");
        }
        public static DateTime GetFirstDate(DateTime dt)
        {
            DateTime now = dt;
            DateTime d1 = new DateTime(now.Year, now.Month, 1);
            return d1;
        }

        public static DateTime GetLastDate(DateTime dt)
        {
            DateTime now = dt;
            DateTime d1 = new DateTime(now.Year, now.Month, 1);
            DateTime d2 = Convert.ToDateTime(d1.AddMonths(1).AddDays(-1).ToShortDateString()+" 23:59:59");
            return d2;
        }



        public static string GetNumberWeekDay(DateTime dt)
        {
            int y = dt.Year;
            int m = dt.Month;
            int d = dt.Day;
            if (m < 3)
            {
                m += 12;
                y--;
            }
            if (y % 400 == 0 || y % 100 != 0 && y % 4 == 0)
                d--;
            else
                d += 1;
            int val = (d + 2 * m + 3 * (m + 1) / 5 + y + y / 4 - y / 100 + y / 400) % 7;
            return val.ToString();
        }

        public string GetChineseWeekDay(int y, int m, int d)
        {
            string[] weekstr = { "日", "一", "二", "三", "四", "五", "六" };
            if (m < 3)
            {
                m += 12;
                y--;
            }
            if (y % 400 == 0 || y % 100 != 0 && y % 4 == 0)
                d--;
            else
                d += 1;
            return "星期" + weekstr[(d + 2 * m + 3 * (m + 1) / 5 + y + y / 4 - y / 100 + y / 400) % 7];
        }

        #region 返回本年有多少天

        /// <summary>返回本年有多少天</summary>
        /// <param name="iYear">年份</param>
        /// <returns>本年的天数</returns>
        public static int GetDaysOfYear(int iYear)
        {
            return IsRuYear(iYear) ? 366 : 365;
        }

        /// <summary>本年有多少天</summary>
        /// <param name="dt">日期</param>
        /// <returns>本天在当年的天数</returns>
        public static int GetDaysOfYear(DateTime dt)
        {
            return IsRuYear(dt.Year) ? 366 : 365;
        }

        #endregion

        #region 返回本月有多少天
        /// <summary>本月有多少天</summary>
        /// <param name="iYear">年</param>
        /// <param name="Month">月</param>
        /// <returns>天数</returns>
        public static int GetDaysOfMonth(int iYear, int Month)
        {
            var days = 0;
            switch (Month)
            {
                case 1:
                    days = 31;
                    break;
                case 2:
                    days = IsRuYear(iYear) ? 29 : 28;
                    break;
                case 3:
                    days = 31;
                    break;
                case 4:
                    days = 30;
                    break;
                case 5:
                    days = 31;
                    break;
                case 6:
                    days = 30;
                    break;
                case 7:
                    days = 31;
                    break;
                case 8:
                    days = 31;
                    break;
                case 9:
                    days = 30;
                    break;
                case 10:
                    days = 31;
                    break;
                case 11:
                    days = 30;
                    break;
                case 12:
                    days = 31;
                    break;
            }

            return days;
        }


        /// <summary>本月有多少天</summary>
        /// <param name="dt">日期</param>
        /// <returns>天数</returns>
        public static int GetDaysOfMonth(DateTime dt)
        {
            //--------------------------------//
            //--从dt中取得当前的年，月信息  --//
            //--------------------------------//
            int days = 0;
            int year = dt.Year;
            int month = dt.Month;

            //--利用年月信息，得到当前月的天数信息。
            switch (month)
            {
                case 1:
                    days = 31;
                    break;
                case 2:
                    days = IsRuYear(year) ? 29 : 28;
                    break;
                case 3:
                    days = 31;
                    break;
                case 4:
                    days = 30;
                    break;
                case 5:
                    days = 31;
                    break;
                case 6:
                    days = 30;
                    break;
                case 7:
                    days = 31;
                    break;
                case 8:
                    days = 31;
                    break;
                case 9:
                    days = 30;
                    break;
                case 10:
                    days = 31;
                    break;
                case 11:
                    days = 30;
                    break;
                case 12:
                    days = 31;
                    break;
            }
            return days;
        }
        #endregion

        #region 返回当前日期的 （星期名称or星期编号）
        /// <summary>返回当前日期的星期名称</summary>
        /// <param name="dt">日期</param>
        /// <returns>星期名称</returns>
        public static string GetWeekNameOfDay(DateTime dt)
        {
            string week = string.Empty;
            switch (dt.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    week = "星期一";
                    break;
                case DayOfWeek.Tuesday:
                    week = "星期二";
                    break;
                case DayOfWeek.Wednesday:
                    week = "星期三";
                    break;
                case DayOfWeek.Thursday:
                    week = "星期四";
                    break;
                case DayOfWeek.Friday:
                    week = "星期五";
                    break;
                case DayOfWeek.Saturday:
                    week = "星期六";
                    break;
                case DayOfWeek.Sunday:
                    week = "星期日";
                    break;
            }
            return week;
        }


        /// <summary>返回当前日期的星期编号</summary>
        /// <param name="dt">日期</param>
        /// <returns>星期数字编号</returns>
        public static int GetWeekNumberOfDay(DateTime dt)
        {
            int week = 0;
            switch (dt.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    week = 1;
                    break;
                case DayOfWeek.Tuesday:
                    week = 2;
                    break;
                case DayOfWeek.Wednesday:
                    week = 3;
                    break;
                case DayOfWeek.Thursday:
                    week = 4;
                    break;
                case DayOfWeek.Friday:
                    week = 5;
                    break;
                case DayOfWeek.Saturday:
                    week = 6;
                    break;
                case DayOfWeek.Sunday:
                    week = 7;
                    break;
            }
            return week;
        }
        #endregion
        public static string GetWeek()
        {
            DateTime dtime = DateTime.Now;
            string strReturn = dtime.Year.ToString() + "年" + GetWeekOfYearByDate(dtime).ToString().PadLeft(2, '0') + "周";
            return strReturn;
        }

        public static string GetMonthFirstDay(DateTime dateTime)
        {
            DateTime d1 = new DateTime(dateTime.Year, dateTime.Month, 1);
            return d1.ToString("yyyy-MM-dd");
        }
        public static string GetMonthLastDay(DateTime dateTime)
        {
            //获取某年某月有多少天
            int monthDay = DateTime.DaysInMonth(dateTime.Year, dateTime.Month);
            DateTime d2 = new DateTime(dateTime.Year, dateTime.Month, monthDay);
            return d2.ToString("yyyy-MM-dd");
        }
        public static string GetFirstAndLastTime(DateTime dateTime)
        {
            //获取某年某月有多少天
            int monthDay = DateTime.DaysInMonth(dateTime.Year, dateTime.Month);

            DateTime d1 = new DateTime(dateTime.Year, dateTime.Month, 1);
            DateTime d2 = new DateTime(dateTime.Year, dateTime.Month, monthDay);
            return d1.ToString("yyyy-MM-dd") + " - " + d2.ToString("yyyy-MM-dd");
        }

        public static string GetWeekNumInMonth()
        {
            DateTime daytime =DateTime.Now;
           
            int dayInMonth = daytime.Day;
            //本月第一天
            DateTime firstDay = daytime.AddDays(1 - daytime.Day);
            //本月第一天是周几
            int weekday = (int)firstDay.DayOfWeek == 0 ? 7 : (int)firstDay.DayOfWeek;
            //本月第一周有几天
            int firstWeekEndDay = 7 - (weekday - 1);
            //当前日期和第一周之差
            int diffday = dayInMonth - firstWeekEndDay;
            diffday = diffday > 0 ? diffday : 1;
            //当前是第几周,如果整除7就减一天
            //int WeekNumInMonth = ((diffday % 7) == 0
            // ? (diffday / 7 - 1)
            // : (diffday / 7)) + 1 + (dayInMonth > firstWeekEndDay ? 1 : 0);
            int WeekNumInMonth = 0;
            if (diffday < 7)
            {
                WeekNumInMonth = 1;
            }
            else
            {
                WeekNumInMonth = ((diffday % 7) == 0
            ? (diffday / 7 - 1)
            : (diffday / 7)) + (dayInMonth > firstWeekEndDay ? 1 : 0);
            }
            WeekNumInMonth = (dayInMonth % 7) == 0 ? dayInMonth / 7 : dayInMonth / 7+1;
            string strReturn = daytime.Year.ToString() + "年" + daytime.Month.ToString()+"月第"+ WeekNumInMonth.ToString() + "周";
            return strReturn;
        }

        #region 获取某一年有多少周
        /// <summary>
        /// 获取某一年有多少周
        /// </summary>
        /// <param name="year">年份</param>
        /// <returns>该年周数</returns>
        public static int GetWeekAmount(int year)
        {
            var end = new DateTime(year, 12, 31); //该年最后一天
            var gc = new GregorianCalendar();
            return gc.GetWeekOfYear(end, CalendarWeekRule.FirstDay, DayOfWeek.Monday); //该年星期数
        }
        #endregion

        #region 获取某一日期是该年中的第几周
        /// <summary>
        /// 获取某一日期是该年中的第几周
        /// </summary>
        /// <param name="dt">日期</param>
        /// <returns>该日期在该年中的周数</returns>
        public static int GetWeekOfYear(DateTime dt)
        {
            var gc = new GregorianCalendar();
            return gc.GetWeekOfYear(dt, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
        }
        #endregion

        #region 根据某年的第几周获取这周的起止日期
        /// <summary>
        /// 根据某年的第几周获取这周的起止日期
        /// </summary>
        /// <param name="year"></param>
        /// <param name="weekOrder"></param>
        /// <param name="firstDate"></param>
        /// <param name="lastDate"></param>
        [WebMethod]
        public static void WeekRange(int year, int weekOrder, ref DateTime firstDate, ref DateTime lastDate)
        {
            //当年的第一天
            var firstDay = new DateTime(year, 1, 1);

            //当年的第一天是星期几
            int firstOfWeek = Convert.ToInt32(firstDay.DayOfWeek);

            //计算当年第一周的起止日期，可能跨年
            int dayDiff = (-1) * firstOfWeek + 1;
            int dayAdd = 7 - firstOfWeek;

            firstDate = firstDay.AddDays(dayDiff).Date;
            lastDate = firstDay.AddDays(dayAdd).Date;

            //如果不是要求计算第一周
            if (weekOrder != 1)
            {
                int addDays = (weekOrder - 1) * 7;
                firstDate = firstDate.AddDays(addDays);
                lastDate = lastDate.AddDays(addDays);
            }
        }
        #endregion

        #region 返回两个日期之间相差的天数
        /// <summary>
        /// 返回两个日期之间相差的天数
        /// </summary>
        /// <param name="dtfrm">两个日期参数</param>
        /// <param name="dtto">两个日期参数</param>
        /// <returns>天数</returns>
        public static int DiffDays(DateTime dtfrm, DateTime dtto)
        {
            TimeSpan tsDiffer = dtto.Date - dtfrm.Date;
            return tsDiffer.Days;
        }
        #endregion

        #region 判断当前年份是否是闰年
        /// <summary>判断当前年份是否是闰年，私有函数</summary>
        /// <param name="iYear">年份</param>
        /// <returns>是闰年：True ，不是闰年：False</returns>
        private static bool IsRuYear(int iYear)
        {
            //形式参数为年份
            //例如：2003
            int n = iYear;
            return (n % 400 == 0) || (n % 4 == 0 && n % 100 != 0);
        }
        #endregion

        #region 将输入的字符串转化为日期。如果字符串的格式非法，则返回当前日期
        /// <summary>
        /// 将输入的字符串转化为日期。如果字符串的格式非法，则返回当前日期。
        /// </summary>
        /// <param name="strInput">输入字符串</param>
        /// <returns>日期对象</returns>
        public static DateTime ToDate(string strInput)
        {
            DateTime oDateTime;

            try
            {
                oDateTime = DateTime.Parse(strInput);
            }
            catch (Exception)
            {
                oDateTime = DateTime.Today;
            }

            return oDateTime;
        }
        #endregion

        #region 将日期对象转化为格式字符串
        /// <summary>
        /// 将日期对象转化为格式字符串
        /// </summary>
        /// <param name="oDateTime">日期对象</param>
        /// <param name="strFormat">
        /// 格式：
        ///		"SHORTDATE"===短日期
        ///		"LONGDATE"==长日期
        ///		其它====自定义格式
        /// </param>
        /// <returns>日期字符串</returns>
        public static string ToString(DateTime oDateTime, string strFormat)
        {
            string strDate;

            try
            {
                switch (strFormat.ToUpper())
                {
                    case "SHORTDATE":
                        strDate = oDateTime.ToShortDateString();
                        break;
                    case "LONGDATE":
                        strDate = oDateTime.ToLongDateString();
                        break;
                    default:
                        strDate = oDateTime.ToString(strFormat);
                        break;
                }
            }
            catch (Exception)
            {
                strDate = oDateTime.ToShortDateString();
            }

            return strDate;
        }
        #endregion

        #region 判定指定日期范围是否在某个日期范围内
        public static TimeSpan GetDateTimeSpan(DateTime dtStart, DateTime dtEnd, TimeSpan time_start, TimeSpan time_end, TimeSpan time_start2, TimeSpan time_end2)
        {
            if (dtStart.Date == dtEnd.Date) //如果是同一天
            {
                if (IsWorkDay(dtStart))
                    return GetTimeSpan(dtStart.TimeOfDay, dtEnd.TimeOfDay, time_start, time_end, time_start2, time_end2);
                else
                    return new TimeSpan(0);
            }
            //如果不是同一天 计算天数减去1 乘以标准时长 加上分别计算开始开数和结束天数
            double days = dtEnd.Date.Subtract(dtStart.Date).TotalDays - 1;

            TimeSpan startTimeSpan;
            if (IsWorkDay(dtStart))
                startTimeSpan = GetTimeSpan(dtStart.TimeOfDay, new TimeSpan(23, 59, 60), time_start, time_end, time_start2, time_end2);//开始天
            else
                startTimeSpan = new TimeSpan(0);

            TimeSpan endTimeSpan;
            if (IsWorkDay(dtEnd))
                endTimeSpan = GetTimeSpan(new TimeSpan(0, 0, 0), dtEnd.TimeOfDay, time_start, time_end, time_start2, time_end2);//结束天
            else
                endTimeSpan = new TimeSpan(0);

            TimeSpan totalTimeSpan = startTimeSpan + endTimeSpan; //总值

            TimeSpan preTimeSpan = GetTimeSpan(new TimeSpan(0, 0, 0), new TimeSpan(23, 59, 60), time_start, time_end, time_start2, time_end2);//开始天
            for (int i = 1; i <= days; i++)
            {
                if (IsWorkDay(dtStart.AddDays(i)))
                    totalTimeSpan += preTimeSpan; //添加间隔天
            }

            return totalTimeSpan;
        }
        private const string MyOaConnStr = "server=.;database=MYOA;uid=sa;pwd=123qwe!";
        /// <summary>
        /// 判断是否为工作日
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static bool IsWorkDay(DateTime dt)
        {
            //先从日期表中，查找不是上班时间，如果不是直接返回 false ，如果是，直接返回 true。
            //如果在日期表中，找不到，则查找定义的日历，依据日历定义的周末时间来定义是否为工作日。
            //获取日历中不上班的标准周末时间,判断是不是上班时间

            DataAccessManager dam = DataAccessFactory.Create(DBType.DBSqlServer, MyOaConnStr);
            DataTable dtSystem = dam.ExecuteQueryTable("select * from S_System_Configuration where id='201810101105010033'");
            string kqxqrpz = "";
            if (dtSystem!=null && dtSystem.Rows.Count > 0)
            {
                kqxqrpz = dtSystem.Rows[0]["ConfigurationValue"].ToString();
            }
            if ((dt.DayOfWeek == DayOfWeek.Sunday || dt.DayOfWeek == DayOfWeek.Saturday) && !kqxqrpz.Contains((dt.Month.ToString().Length == 1?"0"+ dt.Month.ToString(): dt.Month.ToString()) + "/"+ (dt.Day.ToString().Length == 1 ? "0" + dt.Day.ToString() : dt.Day.ToString())))
                return false;
            else
                return true;
        }

        //同一天获取
        public static TimeSpan GetTimeSpan(TimeSpan tsStart, TimeSpan tsEnd, TimeSpan time_start, TimeSpan time_end, TimeSpan time_start2, TimeSpan time_end2)
        {

            //判断 开始时间
            if (tsStart < time_start)
            {
                //标准开始时间不变
                //start1 不变
                //start2 不变
            }
            else if (tsStart >= time_start && tsStart <= time_end)
            {
                //标准开始= dtStart
                time_start = tsStart;
                //start1 变
                //start2 不变
            }
            else if (tsStart > time_end && tsStart < time_start2)
            {
                time_start = time_end;
                //start1 变
                //start2 不变
            }
            else if (tsStart >= time_start2 && tsStart <= time_end2)
            {
                time_start = time_end;
                time_start2 = tsStart;
                //start1 变
                //start2 变
            }
            else if (tsStart > time_end2)
            {
                time_start = time_end;
                time_start2 = time_end2;
                //start1 变
                //start2 变
            }

            //判断 结束时间
            if (tsEnd < time_start)
            {
                //标准开始时间不变
                time_end = time_start;
                time_end2 = time_start2;
                //time_end 变
                //time_end2变
            }
            else if (tsEnd >= time_start && tsEnd <= time_end)
            {
                time_end = tsEnd;
                time_end2 = time_start2;
                //time_end 变
                //time_end2变
            }
            else if (tsEnd > time_end && tsEnd < time_start2)
            {
                time_end2 = time_start2;
                //time_end2 不变
                //time_end1变
            }
            else if (tsEnd >= time_start2 && tsEnd <= time_end2)
            {
                time_end2 = tsEnd;
                //time_end 不变
                //time_end2变
            }
            else if (tsEnd > time_end2)
            {
                //time_end 不变
                //time_end2不变
            }

            return (time_end - time_start) + (time_end2 - time_start2);
        }

        #endregion

        public static string GetDayOfWeekCnStr(DateTime dt)
        {
            string text = dt.DayOfWeek.ToString();
            string result = string.Empty;
            string text2 = text;
            switch (text2)
            {
                case "Monday":
                    result = "星期一";
                    break;
                case "Tuesday":
                    result = "星期二";
                    break;
                case "Wednesday":
                    result = "星期三";
                    break;
                case "Thursday":
                    result = "星期四";
                    break;
                case "Friday":
                    result = "星期五";
                    break;
                case "Saturday":
                    result = "星期六";
                    break;
                case "Sunday":
                    result = "星期日";
                    break;
            }
            return result;
        }
        public static string ReTime(string data, int str)
        {
            DateTime dt = DateTime.Parse(data);
            int year = dt.Year;
            int month = dt.Month;
            int day = dt.Day;
            int n = DateTime.DaysInMonth(year, month);
            int k = day + str;
            if (k > n)
            {
                day = str - (n - day);
                month = month + 1;
                if (month > 12)
                {
                    month = 1;
                    year = year + 1;
                }
            }
            else
            {
                day = day + str;
            }
            string c = year + "-" + month + "-" + day;
            return c;
        }


        #region 固定考勤计算周期
        /// <summary>
        /// 获取上月26和本月25
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static string GetUpMonthDay(string year, string month, int i)
        {
            DateTime dtTemp;
            if ((string.IsNullOrEmpty(year) || year == null) || ( string.IsNullOrEmpty(month) || month == null))
            {
                dtTemp = DateTime.Now;
            }
            else
            {
                dtTemp = Convert.ToDateTime(year + "-" + month + "-1");
            }
            DateTime dtCurrent = dtTemp.AddMonths(i);
            DateTime dt = new DateTime();

            if (i == -1)
            {
                dt = Convert.ToDateTime(dtCurrent.Year + "-" + dtCurrent.Month + "-26");
            }
            else if (i == 0)
            {
                dt = Convert.ToDateTime(dtCurrent.Year + "-" + dtCurrent.Month + "-25");
            }
           
            return dt.ToString("yyyy-MM-dd");
        }

        #endregion


        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStamp(System.DateTime time)
        {
            long ts = ConvertDateTimeToInt(time);
            return ts.ToString();
        }
        /// <summary>  
        /// 将c# DateTime时间格式转换为Unix时间戳格式  
        /// </summary>  
        /// <param name="time">时间</param>  
        /// <returns>long</returns>  
        public static long ConvertDateTimeToInt(System.DateTime time)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0));
            long t = (time.Ticks - startTime.Ticks) / 10000000;   //除10000调整为13位      
            return t;
        }


        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStamp2(System.DateTime time)
        {
            long ts = ConvertDateTimeToInt2(time);
            return ts.ToString();
        }
        /// <summary>  
        /// 将c# DateTime时间格式转换为Unix时间戳格式  
        /// </summary>  
        /// <param name="time">时间</param>  
        /// <returns>long</returns>  
        public static long ConvertDateTimeToInt2(System.DateTime time)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0));
            long t = (time.Ticks - startTime.Ticks) / 10000;   //除10000调整为13位      
            return t;
        }

        /// <summary>
        /// 13位时间戳转 日期格式   1652338858000 -> 2022-05-12 03:00:58
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static DateTime GetDateTimeMilliseconds(long timestamp)
        {
            long begtime = timestamp * 10000;
            DateTime dt_1970 = new DateTime(1970, 1, 1, 8, 0, 0);
            long tricks_1970 = dt_1970.Ticks;//1970年1月1日刻度
            long time_tricks = tricks_1970 + begtime;//日志日期刻度
            DateTime dt = new DateTime(time_tricks);//转化为DateTime
            return dt;
        }
    }
}
