using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.QA
{
    /// <summary>
    /// "QA[AI_智能检测核数系统对标]"
    /// <author>
    ///		<name></name>
    ///		<date>2020.05.28</date>
    /// </author>
    /// </summary>
    [Description("AI_智能检测核数系统对标")]
    [PrimaryKey("AI_智能检测核数系统对标")]
    public class AI_智能检测核数系统对标 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 料盘
        /// </summary>
        /// <returns></returns>
        [DisplayName("料盘")]
        public string 料盘 { get; set; }
        /// <summary>
        /// 对标一
        /// </summary>
        /// <returns></returns>
        [DisplayName("对标一")]
        public string 对标一 { get; set; }
        /// <summary>
        /// 对标二
        /// </summary>
        /// <returns></returns>
        [DisplayName("对标二")]
        public string 对标二 { get; set; }
        /// <summary>
        /// 对标三
        /// </summary>
        /// <returns></returns>
        [DisplayName("对标三")]
        public string 对标三 { get; set; }
      


        #endregion
        

    }

}