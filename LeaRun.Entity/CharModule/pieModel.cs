using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
    public class pieModel
    {
       [DataMember]
        public bool allowPointSelect = true;
         [DataMember]
        public string cursor = "pointer";
         [DataMember]
        public pieDataLabelsModel dataLabels = new pieDataLabelsModel();
    }
}
