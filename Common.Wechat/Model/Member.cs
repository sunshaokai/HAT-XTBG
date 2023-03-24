using Common.Wechat.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Model
{
    /// <summary>
    /// 成员管理
    /// </summary>
    public class Member
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [KeyValue(true)]
        [CompareName("Account")]//指定与目标类中哪个属性比较
        public string userid { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [CompareName("RealName")]//指定与目标类中哪个属性比较
        public string name { get; set; }
        
        /// <summary>
        /// 职务
        /// </summary>
        [CompareName("Position")]//指定与目标类中哪个属性比较
        public string position { get; set; }

        /// <summary>
        /// 是否是部门领导
        /// </summary>
        [CompareName("IsHeader")]//指定与目标类中哪个属性比较
        public int? isleader { get; set; }

        /// <summary>
        /// 部门
        /// </summary>
        public int[] department { get; set; }//新增成员时必须字段

        /// <summary>
        /// 手机号码
        /// </summary>
        [CompareName("Mobile")]//指定与目标类中哪个属性比较
        public string mobile { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [CompareName("Gender")]//指定与目标类中哪个属性比较
        public string gender { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [CompareName("Email")]//指定与目标类中哪个属性比较
        public string email { get; set; }
        
    }
}
