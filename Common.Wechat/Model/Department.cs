using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Model
{
    /// <summary>
    /// 部门
    /// </summary>
    public class Department
    {
        /// <summary>
        /// 部门ID    
        /// </summary>
        public int id { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 部门英文名
        /// </summary>
        public string name_en { get; set; }

        /// <summary>
        /// 父级部门ID
        /// </summary>
        public int parentid { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int order { get; set; }

    }
}
