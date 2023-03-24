using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
  /// <summary>
  /// 数据源 
  /// </summary>
    public class Series
    {
         [DataMember]
        public string name { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember]
        public List<object> data = new List<object>();

         [DataMember]
        public string type { get; set; }
    }
}
