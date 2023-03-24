//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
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
    /// OA_projectplan[OA_projectplan]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.27 10:47</date>
    /// </author>
    /// </summary>
    public class OA_ProjectPlanBll : RepositoryFactory<OA_ProjectPlan>
    {
        public List<OA_ProjectPlan> GetList()
        {
            StringBuilder WhereSql = new StringBuilder();
            WhereSql.Append(@" ORDER BY Plannumber ASC");
            return Repository().FindList(WhereSql.ToString());
        }

        public DataTable GetTable(string type, string fl)
        {
            string sql = "select * from OA_projectplan where stype=" + type + " ";
            if (!string.IsNullOrEmpty(fl))
            {
                sql += " and parentid='" + fl + "'";
            }
            sql += "ORDER BY sort ASC";
            return Repository().FindTableBySql(sql.ToString());
        }

        #region HighCharts
        
        public List<HighChartsSeries> GetSeriesList()
        {
            DataTable dt = new DataTable();
            dt = DataFactory.Database().FindTableBySql("select * from OA_projectplan");
            
            List<HighChartsSeries> seriesListNew = new List<HighChartsSeries>();
            TreeList("0", dt,ref seriesListNew);
            return seriesListNew;
            //DataTable parentDt = DataFactory.Database().FindTableBySql("select * from OA_projectplan where Plannumber ='1'");
            
            
            //List<HighChartsSeries> seriesList = new List<HighChartsSeries>();

            //HighChartsSeries series = new HighChartsSeries();
            ////series.name = parentDt.Rows[i]["planname"].ToString();
            //series.borderColor = "#ff0000";
            //series.pointWidth = "10";
            //series.name = "一级";
            //series.dataLabels = "";
            //List<SeriesData> dataList = new List<SeriesData>();
            //for (int i = 0; i< parentDt.Rows.Count; i++)
            //{
            //    SeriesData data = new SeriesData();
            //    data.x = ConvertDateTimeToLong(Convert.ToDateTime( parentDt.Rows[i]["planstarttime"].ToString()));
            //    data.x2 = ConvertDateTimeToLong(Convert.ToDateTime( parentDt.Rows[i]["planendtime"].ToString()));
            //    data.y = i;
            //    data.color = "gray";
            //    data.partialFill = 1;
            //    dataList.Add(data);
            //}
            //series.data = dataList;
            //seriesList.Add(series);
            //return seriesList;
        }

        /// 将c# DateTime时间格式转换为Unix时间戳格式 
        /// </summary> 
        /// <param name="time">时间</param> 
        /// <returns>long</returns> 
        public static long ConvertDateTimeToLong(System.DateTime time)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0));
            long t = (time.Ticks - startTime.Ticks) / 10000;   //除10000调整为13位     
            return t;
        }

        public List<HighChartsSeries> TreeList(string ParentId,DataTable Dt,ref List<HighChartsSeries> seriesList)
        {
            //List<HighChartsSeries> seriesList = new List<HighChartsSeries>();
            HighChartsSeries series = new HighChartsSeries();
            if (Dt != null)
            {
                DataRow[] rows = Dt.Select(string.Format("parentid='{0}'", ParentId));
                
                series.borderColor = "#ff0000";
                series.pointWidth = "10";
                series.name = "一级";
                series.dataLabels = "";
                List<SeriesData> dataList = new List<SeriesData>();
                for (int i = 0; i < rows.Length; i++)
                {
                    SeriesData data = new SeriesData();
                    data.x = ConvertDateTimeToLong(Convert.ToDateTime(Dt.Rows[i]["planstarttime"].ToString()));
                    data.x2 = ConvertDateTimeToLong(Convert.ToDateTime(Dt.Rows[i]["planendtime"].ToString()));
                    data.y = i;
                    data.color = "gray";
                    data.partialFill = 1;
                    dataList.Add(data);
                    DataRow[] childRows = Dt.Select(string.Format("parentid='{0}'", rows[i]["id"].ToString()));
                    DataTable dtChild = ToDataTable(childRows);
                    TreeList(rows[i]["id"].ToString(), Dt, ref seriesList);
                }
                if (rows.Length > 0)
                {
                    series.data = dataList;
                    seriesList.Add(series);
                }
                
            }
            
            //series.name = rows[0].
            return seriesList;
        }

        private DataTable ToDataTable(DataRow[] rows)
        {
            if (rows == null || rows.Length == 0) return null;
            DataTable tmp = rows[0].Table.Clone(); // 复制DataRow的表结构
            foreach (DataRow row in rows)
            {
                tmp.ImportRow(row); // 将DataRow添加到DataTable中
            }
            return tmp;
        }
        
        public class HighChartsSeries
        {
            public string name;
            public string borderColor;
            public string pointWidth;
            public string dataLabels;
            public List<SeriesData> data;
        }

        public class SeriesData
        {
            public long x;   //
            public long x2;
            public int y;
            public string color;
            public int partialFill; //进度
        }


        #endregion
    }
}