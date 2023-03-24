using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
    public  class plotOptionsModel
    {
        /// <summary>
        /// 饼状图
        /// </summary>
          [DataMember]
        public pieModel pie { get; set; }
        [DataMember]
          public plotOptionsColumn column { get; set; }
    }
}
