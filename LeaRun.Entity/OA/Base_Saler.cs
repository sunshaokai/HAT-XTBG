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
    [Description("Saler[销售订单生成]")]
    [PrimaryKey("id")]
    public class Base_Saler : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 销售订单
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售订单")]
        public string SalesOrd { get; set; }
        /// <summary>
        /// 行号
        /// </summary>
        /// <returns></returns>
        [DisplayName("行号")]
        public string Line { get; set; }
        /// <summary>
        /// 推销员
        /// </summary>
        /// <returns></returns>
        [DisplayName("推销员")]
        public string Salesperson1 { get; set; }
        /// <summary>
        /// 购方名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("购方名称")]
        public string SoldTo { get; set; }
        /// <summary>
        /// 订货日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("订货日期")]
        public DateTime OrdDate { get; set; }
        /// <summary>
        /// 截止日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("截止日期")]
        public DateTime DueDate { get; set; }
        /// <summary>
        /// 货币类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("货币类型")]
        public string curr { get; set; }
        /// <summary>
        /// 产品件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品件码")]
        public string ItemNum { get; set; }
        /// <summary>
        /// 兑换前单价
        /// </summary>
        /// <returns></returns>
        [DisplayName("兑换前单价")]
        public decimal? ListPrice { get; set; }
        /// <summary>
        /// 兑换后单价
        /// </summary>
        /// <returns></returns>
        [DisplayName("兑换后单价")]
        public decimal? TotalPrices { get; set; }
        /// <summary>
        /// 订单数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("订单数量")]
        public string QtyOrded { get; set; }
        /// <summary>
        /// 订单总额
        /// </summary>
        /// <returns></returns>
        [DisplayName("订单总额")]
        public decimal? TotalPricesSum { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("类型")]
        public string type { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {

        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {

        }
        #endregion
    }
}