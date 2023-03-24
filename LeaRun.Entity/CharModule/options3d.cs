using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// 3D图像设置项。3D效果需要引入highcharts-3d.js，下载或者在线路径为code.highcharts.com/highcharts-3d.js.
    /// </summary>
    [DataContract]
    [Serializable]
   public  class options3dModel
    {
         [DataMember]
        public bool enabled { get; set; }
        /// <summary>
        /// 3D图旋转角度，此为α角，内旋角度 默认是： 0.
        /// </summary>
          [DataMember]
       public int alpha { get; set; }


          /// <summary>
          /// 3D图旋转角度，此为β角，外旋角度 默认是： 0.
          /// </summary>
          [DataMember]
          public int beta { get; set; }

          /// <summary>
          /// 图表的全深比，即为3D图X，Y轴的平面点固定，以图的Z轴原点为起始点上下旋转，值越大往外旋转幅度越大，值越小往内旋转越大，depth的默认值为100 默认是： 100..
          /// </summary>
          [DataMember]
          public int depth { get; set; }

          /// <summary>
          /// 它定义了观看者在图前看图的距离，它是非常重要的对于计算角度影响在柱图和散列图，此值不能用于3D的饼图，默认值为100 默认是： 100.
          /// </summary>
          [DataMember]
          public int viewDistance { get; set; }


    }
}
