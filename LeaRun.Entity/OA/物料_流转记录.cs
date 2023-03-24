using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    /// <summary>
    /// PMC_WIP进出登记记录[销假流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 14:23</date>
    /// </author>
    /// </summary>
    [Description("物料_流转记录")]
    [PrimaryKey("物料_流转记录ID")]
    public class 物料_流转记录 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 物料_每日流转ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("物料_流转记录ID")]
        public string 物料_流转记录ID { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品类型")]
        public string 产品类型 { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品型号")]
        public string 产品型号 { get; set; }

        /// <summary>
        /// 登记类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string 工单号 { get; set; }
        /// <summary>
        /// 进出数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序")]
        public int? 工序 { get; set; }

        /// <summary>
        /// 进出数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单总量")]
        public int? 工单总量 { get; set; }


        /// <summary>
        /// 登记时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划日期")]
        public DateTime? 计划日期 { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("结存")]
        public int? 结存 { get; set; }

        /// <summary>
        /// 登记时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结存日期")]
        public DateTime? 结存日期 { get; set; }

        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.物料_流转记录ID = CommonHelper.GetGuid;
        }
        #endregion
    }
}
