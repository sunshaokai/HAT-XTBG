using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
     public   class yAxis
    {
          [DataMember]
        public string Title { get; set; }
        ///// <summary>
        ///// 相间的网格列颜色。当设置了此属性，网格中会隔列显示该颜色；
        ///// </summary>
        //[DataMember]

        //public Color AlternateGridColor { get; set; }
        ///// <summary>
        ///// x轴数据列表
        ///// </summary>
        //[DataMember]
        //public List<object> Categories = new List<object>();
    }
}
