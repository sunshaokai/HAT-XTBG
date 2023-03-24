//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// AI_动平衡计算表[AI_动平衡计算表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.15 14:08</date>
    /// </author>
    /// </summary>
    [Description("AI_动平衡计算表[AI_动平衡计算表]")]
    [PrimaryKey("id")]
    public class AI_动平衡计算表 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 产品件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品件码")]
        public string 产品件码 { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("类型")]
        public string 类型 { get; set; }
        /// <summary>
        /// 不平衡量
        /// </summary>
        /// <returns></returns>
        [DisplayName("不平衡量")]
        public string 不平衡量 { get; set; }
        /// <summary>
        /// 切割深度
        /// </summary>
        /// <returns></returns>
        [DisplayName("切割深度")]
        public string 切割深度 { get; set; }
        /// <summary>
        /// 最大半径
        /// </summary>
        /// <returns></returns>
        [DisplayName("最大半径")]
        public string 最大半径 { get; set; }
        /// <summary>
        /// 最小半径
        /// </summary>
        /// <returns></returns>
        [DisplayName("最小半径")]
        public string 最小半径 { get; set; }
        /// <summary>
        /// 材料密度
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料密度")]
        public string 材料密度 { get; set; }
        /// <summary>
        /// 修正系数
        /// </summary>
        /// <returns></returns>
        [DisplayName("修正系数")]
        public string 修正系数 { get; set; }
        /// <summary>
        /// 最大切割角度
        /// </summary>
        /// <returns></returns>
        [DisplayName("最大切割角度")]
        public string 最大切割角度 { get; set; }

        #endregion


    }
}