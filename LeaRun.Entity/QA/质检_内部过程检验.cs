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
    /// "QA[质检_内部过程检验]"
    /// <author>
    ///		<name>Jason Wei</name>
    ///		<date>2020.05.26</date>
    /// </author>
    /// </summary>
    [Description("QA[质检_内部过程检验]")]
    [PrimaryKey("质检_内部过程检验ID")]
    public class 质检_内部过程检验 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 质检_内部过程检验ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("质检_内部过程检验ID")]
        public string 质检_内部过程检验ID { get; set; }
        /// <summary>
        /// 检验日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验日期")]
        public string 检验日期 { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string 工单号 { get; set; }
        /// <summary>
        /// 订单数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("订单数量")]
        public int? 订单数量 { get; set; }
        /// <summary>
        /// 零件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件号")]
        public string 零件号 { get; set; }
        /// <summary>
        /// 零件名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件名称")]
        public string 零件名称 { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序名称")]
        public string 工序名称 { get; set; }
        /// <summary>
        /// 责任人
        /// </summary>
        /// <returns></returns>
        [DisplayName("责任人")]
        public string 责任人 { get; set; }
        /// <summary>
        /// 首检送检时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("首检送检时间")]
        public string 首检送检时间 { get; set; }
        /// <summary>
        /// 首检结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("首检结束时间")]
        public string 首检结束时间 { get; set; }
        /// <summary>
        /// 成品数
        /// </summary>
        /// <returns></returns>
        [DisplayName("成品数")]
        public int? 成品数 { get; set; }
        /// <summary>
        /// 报废数
        /// </summary>
        /// <returns></returns>
        [DisplayName("报废数")]
        public int? 报废数 { get; set; }
        /// <summary>
        /// 入库数
        /// </summary>
        /// <returns></returns>
        [DisplayName("入库数")]
        public int? 入库数 { get; set; }
        /// <summary>
        /// 检验结论
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验结论")]
        public string 检验结论 { get; set; }

        /// <summary>
        /// 缺陷类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("缺陷类型")]
        public string 缺陷类型 { get; set; }
        /// <summary>
        /// 不合格问题描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("不合格问题描述")]
        public string 不合格问题描述 { get; set; }
        /// <summary>
        /// 检验员
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验员")]
        public string 检验员 { get; set; }

        /// <summary>
        /// 处置结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("处置结果")]
        public string 处置结果 { get; set; }

        /// <summary>
        /// 是否有评审单
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否有评审单")]
        public int? 是否有评审单 { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("记录时间")]
        public DateTime? 记录时间 { get; set; }

        /// <summary>
        /// 最新修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("最新修改时间")]
        public DateTime? 最新修改时间 { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.质检_内部过程检验ID = CommonHelper.GetGuid;
            this.记录时间 = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.质检_内部过程检验ID = KeyValue;
            this.最新修改时间 = DateTime.Now;
        }
        #endregion
    }
}