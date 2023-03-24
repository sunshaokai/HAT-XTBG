//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// Sys_协同邮件公共表[Sys_协同邮件公共表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.02.17 11:20</date>
    /// </author>
    /// </summary>
    [Description("Sys_协同审批人员表[Sys_协同审批人员表]")]
    [PrimaryKey("id")]
    public class Sys_协同审批人员表 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
          /// <summary>
        /// bid
        /// </summary>
        /// <returns></returns>
        [DisplayName("bid")]
        public string bid { get; set; }
        /// <summary>
        /// 审批人
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批人")]
        public string 审批人 { get; set; }
        /// <summary>
        /// 审批级别
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批级别")]
        public string 审批级别 { get; set; }
        /// <summary>
        /// 审批日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批日期")]
        public string 审批日期 { get; set; }
        /// <summary>
        /// 审批状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批状态")]
        public string 审批状态 { get; set; }
      

        #endregion

        
    }
}