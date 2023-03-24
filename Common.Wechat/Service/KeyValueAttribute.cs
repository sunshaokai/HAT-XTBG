using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Service
{
    public class KeyValueAttribute:Attribute
    {
        public bool IsKeyValue { get; set; }

        public KeyValueAttribute(bool isKeyValue)
        {
            this.IsKeyValue = isKeyValue;
        }
    }
}
