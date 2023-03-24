//====//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// Base_FolwGL
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("Base_安全库存")]
    [PrimaryKey("id")]
    public class Base_安全库存 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("件号")]
        public string 件号 { get; set; }
        /// <summary>
        /// 安全库存
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全库存")]
        public string 安全库存 { get; set; }
        /// <summary>
        /// 新增时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("新增时间")]
        public string 新增时间 { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public string 修改时间 { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("类型")]
        public string 类型 { get; set; }

        /// <summary>
        /// 单根重量
        /// </summary>
        /// <returns></returns>
        [DisplayName("单根重量")]
        public string 单根重量 { get; set; }
           /// <summary>
        /// 预计到货日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计到货日期")]
        public string 预计到货日期 { get; set; }

              /// <summary>
        /// 第一次
        /// </summary>
        /// <returns></returns>
        [DisplayName("第一次")]
        public string 第一次 { get; set; }

        #endregion

    }
}