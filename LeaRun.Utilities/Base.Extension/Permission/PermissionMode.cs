using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities
{
    /// <summary>
    /// 权限认证模式
    /// </summary>
    public enum PermissionMode
    {
        /// <summary>执行</summary>
        Enforce,
        /// <summary>忽略</summary>
        Ignore,
        /// <summary>无需验证登录</summary>
        PassLogin,
        /// <summary>无需验证Function</summary>
        PassMethod
    }
}
