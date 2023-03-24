using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities
{
    public class SelectItem
    {
        public SelectItem(object varKey, string varValue)
        {
            Key = varKey;
            Value = varValue;
        }
        public object Key { get; set; }
        public string Value { get; set; }
    }
}
