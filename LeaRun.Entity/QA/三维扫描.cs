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
    /// "QA[三维扫描]"
    /// <author>
    ///		<name></name>
    ///		<date>2020.05.28</date>
    /// </author>
    /// </summary>
    [Description("QA[三维扫描]")]
    [PrimaryKey("三维扫描ID")]
    public class 三维扫描台账 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 三维扫描ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("三维扫描ID")]
        public string 三维扫描ID { get; set; }
        /// <summary>
        /// 报告编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("报告编号")]
        public string 报告编号 { get; set; }
        /// <summary>
        /// 检测项目
        /// </summary>
        /// <returns></returns>
        [DisplayName("检测项目")]
        public string 检测项目 { get; set; }
        /// <summary>
        /// 送检单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("送检单位")]
        public string 送检单位 { get; set; }
        /// <summary>
        /// 客户零件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户零件号")]
        public string 客户零件号 { get; set; }
        /// <summary>
        /// 客户
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户")]
        public string 客户 { get; set; }
        /// <summary>
        /// 销售订单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售订单号")]
        public string 销售订单号 { get; set; }
        /// <summary>
        /// 送检批号
        /// </summary>
        /// <returns></returns>
        [DisplayName("送检批号")]
        public string 送检批号 { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string 工单号 { get; set; }
        /// <summary>
        /// 零件名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件名称")]
        public string 零件名称 { get; set; }
        /// <summary>
        /// 零件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件号")]
        public string 零件号 { get; set; }
        /// <summary>
        /// 送检人
        /// </summary>
        /// <returns></returns>
        [DisplayName("送检人")]
        public string 送检人 { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }


        /// <summary>
        /// 检验结论
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验结论")]
        public string 检验结论 { get; set; }




        /// <summary>
        /// 检验员
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验员")]
        public string 检验员 { get; set; }




        /// <summary>
        /// 检验结论
        /// </summary>
        /// <returns></returns>
        [DisplayName("录入日期")]
        public DateTime? 录入日期 { get; set; }




        /// <summary>
        /// 检测日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("检测日期")]
        public DateTime? 检测日期 { get; set; }


        #endregion
        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.三维扫描ID = CommonHelper.GetGuid;
             this.录入日期 = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.三维扫描ID = KeyValue;
              this.录入日期 = DateTime.Now;
        }
        #endregion

    }

}