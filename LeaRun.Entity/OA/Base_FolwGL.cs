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
    [Description("Base_FolwGL")]
    [PrimaryKey("id")]
    public class Base_FolwGL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("类别")]
        public string 类别 { get; set; }
        /// <summary>
        /// 客户
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户")]
        public string 客户 { get; set; }
        /// <summary>
        /// 销售订单
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售订单")]
        public string 销售订单 { get; set; }
        /// <summary>
        /// 客户PN
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户PN")]
        public string 客户PN { get; set; }
        /// <summary>
        /// 汉捷PC
        /// </summary>
        /// <returns></returns>
        [DisplayName("汉捷PC")]
        public string 汉捷PC { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public string 数量 { get; set; }
        /// <summary>
        /// 交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("交期")]
        public string 交期 { get; set; }
        /// <summary>
        /// 材料
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料")]
        public string 材料 { get; set; }
        /// <summary>
        /// 生产排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("生产排序")]
        public string 生产排序 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        /// <summary>
        /// 是否关闭
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否关闭")]
        public string 是否关闭 { get; set; }

        /// <summary>
        /// 预计交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计交期")]
        public string 预计交期 { get; set; }
        /// <summary>
        /// 上机日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("上机日期")]
        public string 上机日期 { get; set; }

        /// <summary>
        /// 实际交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际交期")]
        public string 实际交期 { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string 状态 { get; set; }

        /// <summary>
        /// 项目号
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目号")]
        public string 项目号 { get; set; }

        /// <summary>
        /// Ordertype
        /// </summary>
        /// <returns></returns>
        [DisplayName("Ordertype")]
        public string Ordertype { get; set; }
        /// <summary>
        /// 类别排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("类别排序")]
        public string 类别排序 { get; set; }
        /// <summary>
        /// 客户排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户排序")]
        public string 客户排序 { get; set; }
        /// <summary>
        /// MFG时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("MFG时间")]
        public string MFG时间 { get; set; }

        /// <summary>
        /// 自动关闭时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("自动关闭时间")]
        public string 自动关闭时间 { get; set; }
        #endregion

    }
}