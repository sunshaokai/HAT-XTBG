//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// OA_FirstSubject[OA_FirstSubject]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 13:35</date>
    /// </author>
    /// </summary>
    [Description("MFG_刀具管理[MFG_刀具管理]")]
    [PrimaryKey("id")]
    public class MFG_刀具管理 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// bid
        /// </summary>
        /// <returns></returns>
        [DisplayName("bid")]
        public string bid { get; set; }
        /// <summary>
        /// 刀具编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("刀具编号")]
        public string 刀具编号 { get; set; }
        /// <summary>
        /// 刀具名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("刀具名称")]
        public string 刀具名称 { get; set; }
        /// <summary>
        /// 登记日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记日期")]
        public string 登记日期 { get; set; }
        /// <summary>
        /// 登记人
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记人")]
        public string 登记人 { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string 状态 { get; set; }
        /// <summary>
        /// 类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("类别")]
        public string 类别 { get; set; }
        #endregion


    }
}