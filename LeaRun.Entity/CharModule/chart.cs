using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
   public  class chartModel
    {
      // public chartType typeInfo {get;set;}

        [DataMember]
        public string renderTo { get; set; }
        [DataMember]
        public string type { get; set; }
        [DataMember]
        public int margin { get; set; }
        [DataMember]
        /// <summary>
        /// 3d图形配置
        /// </summary>
        public options3dModel options3d = new options3dModel();
        [DataMember]
        public string plotBackgroundColor { get; set; }
        [DataMember]
        public string plotBorderWidth { get; set; }
        [DataMember]
        public bool plotShadow { get; set; }

          
      
       
     
     
    }
    /// <summary>
   /// d2column, d3column, d2pie , d3pie
    /// </summary>
  public enum chartType { d2column, d3column, d2pie, d3pie };
}
