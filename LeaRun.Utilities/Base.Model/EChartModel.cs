using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities.Base.Model
{
    public class EChartModel
    {
        public string group { get; set; }
        /// <summary>
        /// 折线图还是柱状图，大小写区分
        /// </summary>
        public string type { get; set; }
        public string name { get; set; }
        public decimal value { get; set; }
        public string otherA { get; set; }
        public string otherB { get; set; }
        public string otherC { get; set; }
        public string otherD { get; set; }

        public markPoint markPoint { get; set; }
        public markLine markLine { get; set; }
    }
   

    public class markPoint {
        public List<data> data { get; set; }
    }
    public class markLine
    {
        public List<data> data { get; set; }
    }
    public class data {
        public string type { get; set; }
        public string name { get; set; }
    }
}
