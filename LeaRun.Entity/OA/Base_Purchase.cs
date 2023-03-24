using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity
{
    [Description("Purchase[采购订单生成]")]
    [PrimaryKey("ID")]
    public class Base_Purchase : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("name")]
        public string name { get; set; }        /// <summary>
                                                /// pr号
                                                /// </summary>
                                                /// <returns></returns>
        [DisplayName("PRCode")]
        public string PRCode { get; set; }        /// <summary>
                                                  /// 项目
                                                  /// <returns></returns>
        [DisplayName("xm")]
        public string xm { get; set; }               /// </summary>
                                                     ///供应商
                                                     /// <returns></returns>
        [DisplayName("gys")]
        public string gys { get; set; }        /// <summary>
                                               /// 数量
                                               /// </summary>
                                               /// <returns></returns>
        [DisplayName("sl")]
        public string sl { get; set; }        /// <summary>
                                              /// 单位
                                              /// </summary>
                                              /// <returns></returns>
        [DisplayName("dw")]
        public string dw { get; set; }        /// <summary>
                                              /// 货物描述
                                              /// </summary>
                                              /// <returns></returns>
        [DisplayName("hwms")]
        public string hwms { get; set; }        /// <summary>
                                                /// 要求分期
                                                /// </summary>
                                                /// <returns></returns>
        [DisplayName("yqfq")]
        public string yqfq { get; set; }        /// <summary>
                                                /// 科目号1
                                                /// </summary>
                                                /// <returns></returns>
        [DisplayName("kmh1")]
        public string kmh1 { get; set; }        /// <summary>
                                                /// 科目号2
                                                /// </summary>
                                                /// <returns></returns>
        [DisplayName("kmh2")]
        public string kmh2 { get; set; }        /// <summary>
                                                /// 成本中心
                                                /// </summary>
                                                /// <returns></returns>
        [DisplayName("cbzx")]
        public string cbzx { get; set; }        /// <summary>
                                                /// 项目号
                                                /// </summary>
                                                /// <returns></returns>
        [DisplayName("xmh")]
        public string xmh { get; set; }        /// <summary>
                                               /// 单价
                                               /// </summary>
                                               /// <returns></returns>
        [DisplayName("dj")]
        public string dj { get; set; }        /// <summary>
                                              /// 金额
                                              /// </summary>
                                              /// <returns></returns>
        [DisplayName("je")]
        public string je { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("year")]
        public string year { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("applyDate")]
        public string applyDate { get; set; }
        #endregion
    }
}
