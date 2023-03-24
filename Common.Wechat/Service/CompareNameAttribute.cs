using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Service
{
    /// <summary>
    /// 特性 用于自定义类型不同类型之间的比交
    /// </summary>
    public class CompareNameAttribute:Attribute
    {
        public string Name { get; set; }
        
        public CompareNameAttribute(string name)
        {
            this.Name = name;
        }
    }
}
