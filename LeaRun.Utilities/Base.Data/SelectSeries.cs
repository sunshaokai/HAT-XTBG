using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities.Base.Data
{
    public class SelectSeries
    {
        public SelectSeries(int varKey, string varValue)
        {
            Key = varKey;
            Value = varValue;
        }
        public int Key { get; set; }
        public string Value { get; set; }
    }
}
