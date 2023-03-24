using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaRun.WindowsIot
{
    /// <summary>
    /// 功能介绍:SubpackageResponse 
    /// 作    者:lzhu
    /// 创建日期:2021/3/1 19:59:42 
    /// </summary>
    [ProtoContract]
    public class SubpackageResponse
    {
        [ProtoMember(1)]
        public long Id { get; set; }
        [ProtoMember(2)]
        public bool IsSuccess { get; set; }
    }
}
