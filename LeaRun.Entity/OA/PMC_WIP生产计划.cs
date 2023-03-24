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
    /// PMC_WIP进出登记记录[生产计划]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 14:23</date>
    /// </author>
    /// </summary>
    [Description("PMC_WIP生产计划")]
    [PrimaryKey("生产计划ID")]
    public class PMC_WIP生产计划 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 登记记录ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("生产计划ID")]
        public string 生产计划ID { get; set; }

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
        /// 每盘数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("每盘数量")]
        public int? 每盘数量 { get; set; }
        /// <summary>
        /// 耗损率
        /// </summary>
        /// <returns></returns>
        [DisplayName("耗损率")]
        public string 耗损率 { get; set; }
        /// <summary>
        /// 切割棒料
        /// </summary>
        /// <returns></returns>
        [DisplayName("切割棒料")]
        public string 切割棒料 { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        /// <returns></returns>
        [DisplayName("批次号")]
        public string pch { get; set; }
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
        [DisplayName("备注")]
        public string 备注 { get; set; }
        /// <summary>
        /// WIP旧库存
        /// </summary>
        /// <returns></returns>
        [DisplayName("WIP旧库存")]
        public string 旧库存 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("关闭备注")]
        public string 关闭备注 { get; set; }


        /// <summary>
        /// 是否关闭
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否关闭")]
        public string 是否关闭 { get; set; }
        /// <summary>
        /// 关闭时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("关闭时间")]
        public DateTime? 关闭时间 { get; set; }

        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.生产计划ID = CommonHelper.GetGuid;
            this.计划日期 = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.生产计划ID = KeyValue;
            if (this.是否关闭=="否")
            {
                this.关闭备注 = "";

                this.关闭时间 = null;
            }
            this.关闭时间 = DateTime.Now;


        }
        #endregion
    }
}
