using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
    public class HistogramModel 
    {
          [DataMember]
        public chartModel chartInfo { get; set; }
       /// <summary>
        /// 设置图表标题
       /// </summary>
       [DataMember]
       public string title {get;set;}
       /// <summary>
       /// 设置图表副标题
       /// </summary>
       [DataMember]
       public string subtitle { get; set; }
       /// <summary>
       /// 
       /// </summary>
        [DataMember]
       public xAxis xAxisInfo { get; set; }
       /// <summary>
       /// 
       /// </summary>
        [DataMember]
        public yAxis yAxisInfo { get; set; }
       /// <summary>
       /// 
       /// </summary>
       [DataMember]
       public string tooltip { get; set; }

         [DataMember]
       public plotOptionsModel plotOptions { get; set; }
       /// <summary>
       /// 数据

          [DataMember]
       public List<Series> SeriesList { get; set; }

          public void SetHistogramDataInfo(string yAxisTitleName, string xAxisName, string xAxisValueName, string SerieName,string ControlName, chartType type, DataSet DataSource)
          {
              if (chartInfo == null) chartInfo = new chartModel();
              if (type == chartType.d2column)
              {
                  chartInfo.type = "column";
                  chartInfo.options3d = null;
                  chartInfo.renderTo = ControlName;
                  plotOptions = new plotOptionsModel();
                  plotOptions.column = new plotOptionsColumn();
                  plotOptions.pie = null;
              }
              if (type == chartType.d3column)
              {
                  chartInfo.type = "column";
                  chartInfo.margin = 75;

                  chartInfo.options3d = new options3dModel();
                  chartInfo.options3d.enabled = true;
                  chartInfo.options3d.alpha = 15;
                  chartInfo.options3d.beta = 15;
                  chartInfo.options3d.depth = 50;
                  chartInfo.options3d.viewDistance = 25;
                  chartInfo.renderTo = ControlName;
                  chartInfo.plotShadow = true;
                  plotOptions = new plotOptionsModel();
                  plotOptions.column = new plotOptionsColumn();
                  plotOptions.pie = null;
              }
              if (type == chartType.d2pie)
              {
                  chartInfo.type = "pie";
                  chartInfo.renderTo = ControlName;
                  chartInfo.plotBackgroundColor = null;
                  chartInfo.plotBorderWidth = null;
                  chartInfo.plotShadow = false;
                  plotOptions = new plotOptionsModel();
                  plotOptions.column = null;
                  plotOptions.pie = new pieModel();
              }
              if (type == chartType.d3pie)
              {
                  chartInfo.type = "pie";
                  chartInfo.options3d = new options3dModel();
                  chartInfo.options3d.enabled = true;
                  chartInfo.options3d.alpha = 45;
                  chartInfo.options3d.beta = 0;
                  chartInfo.renderTo = ControlName;
                  plotOptions = new plotOptionsModel();
                  plotOptions.column = null;
                  plotOptions.pie = new pieModel();
                  
              }
              //赋值x轴信息
              if (xAxisInfo==null)
              xAxisInfo = new xAxis();
              List<string> txCategories = new List<string>();
              foreach (DataRow dr in DataSource.Tables[0].Rows)
              {
                  txCategories.Add(dr[xAxisName].ToString());
              }
              xAxisInfo.categories = txCategories;
            //赋值y轴信息


              if (yAxisInfo == null)
                  yAxisInfo = new yAxis();
            
              yAxisInfo.Title = yAxisTitleName;
              //x轴数据
              Series tSeries = new Series();
              if (SeriesList == null)
                  SeriesList = new List<Series>();
              SeriesList.Clear();
              List<object> DataInfo = new List<object>();
              //foreach (DataRow dr in DataSource.Tables[0].Rows)
              //{
              //    DataInfo.Add(dr[xAxisValueName]);
              //}
              tSeries.name = SerieName;
              if (type == chartType.d2pie || type == chartType.d3pie)
              {
                  tSeries.type = "pie";
                  foreach (DataRow dr in DataSource.Tables[0].Rows)
                  {
                      List<object> tpievalue = new List<object>();
                      tpievalue.Add(dr[xAxisName].ToString());
                      tpievalue.Add(dr[xAxisValueName]);
                      DataInfo.Add(tpievalue);
                  }
              }
              else
              {
                  foreach (DataRow dr in DataSource.Tables[0].Rows)
                  {
                      DataInfo.Add(dr[xAxisValueName]);
                  }
              }
              tSeries.data = DataInfo;
              SeriesList.Add(tSeries);
             
              
          }
       
         
    }
}
