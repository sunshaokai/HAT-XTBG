using ProtoBuf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaRun.WindowsIot
{
    /// <summary>
    /// 功能介绍:Subpackage 
    /// 作    者:lzhu
    /// 创建日期:2021/3/1 19:59:20 
    /// </summary>
    [ProtoContract]
    public class Subpackage
    {
        [ProtoMember(1)]
        public long Id { get; set; }
        [ProtoMember(2)]
        public int OffSet { get; set; }
        [ProtoMember(3)]
        public int Size { get; set; }
        [ProtoMember(4)]
        public int TotalSize { get; set; }
        [ProtoMember(5),DefaultValue(CheckType.NoCheck)]
        public CheckType CType { get; set; }
        [ProtoMember(6)]
        public string CheckValue { get; set; }
    }

    [ProtoContract]
    public enum CheckType
    {
        NoCheck = 0,
        Md5 = 1,
        CRC = 2,
    }
}
