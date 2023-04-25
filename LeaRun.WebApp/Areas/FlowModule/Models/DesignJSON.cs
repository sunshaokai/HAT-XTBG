using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Areas.FlowModule.Models
{
    public class Position
    {
        /// <summary>
        /// 
        /// </summary>
        public int x { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int y { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int width { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int height { get; set; }
    }

    public class Behavior
    {
        /// <summary>
        /// 
        /// </summary>
        public string flowType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string runSelect { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string handlerType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string selectRange { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string handlerStep { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string valueField { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string defaultHandler { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hanlderModel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string backModel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string backStep { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string backType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string percentage { get; set; }
    }

   

    public class StepsItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 填写申请单
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Position position { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string opinionDisplay { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string expiredPrompt { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string signatureType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string workTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string limitTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string otherTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string archives { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string archivesParams { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string note { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Behavior behavior { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> forms { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> buttons { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> fieldStatus { get; set; }
     
    }

    public class LinesItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string from { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string to { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string customMethod { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string sql { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string noaccordMsg { get; set; }
    }

    public class DesignJSON
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<StepsItem> steps { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<LinesItem> lines { get; set; }
    }
}