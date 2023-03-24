using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HR
{
    [Description("HR_YCSYQ[HR_YCSYQ]")]
    [PrimaryKey("id")]
    public class HR_YCSYQ: BaseEntity
    {
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string UserName { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("内容")]
        public string Context { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("时间")]
        public string Times { get; set; }
        /// <summary>
        /// TYan
        /// </summary>
        /// <returns></returns>
        [DisplayName("TYan")]
        public string TYan { get; set; }
        /// <summary>
        /// 当前时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("当前时间")]
        public string DqTime { get; set; }
    }
}
