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
    /// "QA[工装汇总]"
    /// <author>
    ///		<name>Jason Wei</name>
    ///		<date>2020.05.29</date>
    /// </author>
    /// </summary>
    [Description("QA[工装汇总]")]
    [PrimaryKey("工装汇总ID")]
    public class 工装汇总 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 工装汇总ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("工装汇总ID")]
        public string 工装汇总ID { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public string 日期 { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        /// <returns></returns>
        [DisplayName("供应商")]
        public string 供应商 { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public int? 数量 { get; set; }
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
        /// 批次号
        /// </summary>
        /// <returns></returns>
        [DisplayName("批次号")]
        public string 批次号 { get; set; }

        /// <summary>
        /// 检测时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("检测时间")]
        public string 检测时间 { get; set; }
        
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
            this.工装汇总ID = CommonHelper.GetGuid;
            this.记录时间 = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.工装汇总ID = KeyValue;
            this.最新修改时间 = DateTime.Now;
        }
        #endregion
    }
}
