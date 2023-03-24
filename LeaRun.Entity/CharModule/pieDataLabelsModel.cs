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
    public  class pieDataLabelsModel
    {
         [DataMember]
        public bool enabled =true;
         [DataMember]
        public string  connectorColor ="#000000";
         [DataMember]
        public string  format ="<b>{point.name}</b>: {point.percentage:.1f} %";

    }
}
