using Common.Wechat.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Model
{
    public class BaseUser
    {
        /// <summary>
        /// 英文名称
        /// </summary>
        [KeyValue(true)]
        [CompareName("userid")]//指定与目标类中哪个属性比较
        public string Account { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        [CompareName("name")]
        public string RealName { get; set; }
        
        /// <summary>
        /// 职务
        /// </summary>
        [CompareName("position")]
        public string Position { get; set; }

        /// <summary>
        /// 是否是部门领导
        /// </summary>
        [CompareName("isleader")]
        public int? IsHeader { get; set; }

        /// <summary>
        /// 移动电话
        /// </summary>
        [CompareName("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [CompareName("gender")]
        public string Gender { get; set; }
        
        /// <summary>
        /// 内部邮箱地址
        /// </summary>
        [CompareName("email")]
        public string Email { get; set; }

    }
}
