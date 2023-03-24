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
    /// OA_BGSG[行政申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("FLow_报价明细")]
    [PrimaryKey("id")]
    public class FLow_报价明细 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// insid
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
        /// 报价产品名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("报价产品名称")]
        public string 报价产品名称 { get; set; }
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
        /// 大径
        /// </summary>
        /// <returns></returns>
        [DisplayName("大径")]
        public string 大径 { get; set; }
        /// <summary>
        /// 总高
        /// </summary>
        /// <returns></returns>
        [DisplayName("总高")]
        public string 总高 { get; set; }
        /// <summary>
        /// 中孔
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔")]
        public string 中孔 { get; set; }
        /// <summary>
        /// 材料
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料")]
        public string 材料 { get; set; }
        /// <summary>
        /// 客户提供信息
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户提供信息")]
        public string 客户提供信息 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }
        /// <summary>
        /// 报价主题
        /// </summary>
        /// <returns></returns>
        [DisplayName("报价主题")]
        public string 报价主题 { get; set; }

        /// <summary>
        /// 需购买工装刀具
        /// </summary>
        /// <returns></returns>
        [DisplayName("需购买工装刀具")]
        public string 需购买工装刀具 { get; set; }
        /// <summary>
        /// 订单状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("订单状况")]
        public string 订单状况 { get; set; }
        /// <summary>
        /// 是否关闭
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否关闭")]
        public string 是否关闭 { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public string 申请日期 { get; set; }

        /// <summary>
        /// 大叶片
        /// </summary>
        /// <returns></returns>
        [DisplayName("大叶片")]
        public string 大叶片 { get; set; }
        /// <summary>
        /// 小叶片
        /// </summary>
        /// <returns></returns>
        [DisplayName("小叶片")]
        public string 小叶片 { get; set; }
        /// <summary>
        /// 新增时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("createdate")]
        public string createdate { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("mofidydate")]
        public string mofidydate { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        /// <returns></returns>
        [DisplayName("来源")]
        public string 来源 { get; set; }
        #endregion

    }
}