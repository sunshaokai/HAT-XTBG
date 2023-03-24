using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Service
{
    /// <summary>
    /// 返回结果
    /// </summary>
    public class ErrorCode
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public int? errcode { get; set; }

        /// <summary>
        /// 返回信息
        /// </summary>
        public string errmsg { get; set; }
    }
}
