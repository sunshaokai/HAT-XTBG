using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LeaRun.Entity
{
    [DataContract]
    [Serializable]
     public  class plotOptionsColumn
    {
           [DataMember]
         public int depth = 25;
    }
}
