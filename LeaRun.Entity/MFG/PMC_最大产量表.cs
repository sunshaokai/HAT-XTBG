//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    [Description("PMC_最大产量表[PMC_最大产量表]")]
    [PrimaryKey("id")]
    public class PMC_最大产量表 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// 件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("件码")]
        public string pc { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public string rq { get; set; }
        /// <summary>
        /// 工序
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序")]
        public string gx { get; set; }
        /// <summary>
        /// 班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("班次")]
        public string bc { get; set; }
        /// <summary>
        /// 产量
        /// </summary>
        /// <returns></returns>
        [DisplayName("产量")]
        public string cl { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public string sb { get; set; }
        
        #endregion


    }
}