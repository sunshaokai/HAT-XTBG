//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    [Description("")]
    public class HR_KQData
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 用户ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("用户ID")]
        public string userid { get; set; }
        /// <summary>
        /// 考勤天数
        /// </summary>
        /// <returns></returns>
        [DisplayName("考勤天数")]
        public string kqts { get; set; }
        /// <summary>
        /// 请假天数
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假天数")]
        public string qjts { get; set; }
        /// <summary>
        /// 请假小时
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假小时")]
        public string qjxs { get; set; }
        #endregion


    }
}