using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("Base_SCJGD[Base_SCJGD]")]
    [PrimaryKey("id")]
    public  class Base_SCJGD : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
       
        /// <summary>
        /// S_SO
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SO")]
        public string S_SO { get; set; }
        
        /// <summary>
        /// 产品件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_CPJM")]
        public string S_CPJM { get; set; }
        /// <summary>
        /// 交货数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_JHSL")]
        public string S_JHSL { get; set; }
        /// <summary>
        /// 绿灯
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_LD")]
        public string S_LD { get; set; }
        /// <summary>
        /// 加工单
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_JGD")]
        public string S_JGD { get; set; }
        /// <summary>
        /// 工序描述 
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_GXMS")]
        public string S_GXMS { get; set; }
        /// <summary>
        /// 工序
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_GX")]
        public Int32 S_GX { get; set; }
        /// <summary>
        /// 设备 
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SB")]
        public string S_SB { get; set; }
        /// <summary>
        /// 计划数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_JISL")]
        public string S_JISL { get; set; }
      
        /// <summary>
        /// 已完成数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_YWCSL")]
        public string S_YWCSL { get; set; }
        /// <summary>
        /// 剩余加工数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SYJGSL")]
        public string S_SYJGSL { get; set; }
        /// <summary>
        /// 计划生产日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_JHSCRQ")]
        public string S_JHSCRQ { get; set; }
        /// <summary>
        /// 每日排产量
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_MRPCL")]
        public string S_MRPCL { get; set; }
        
        /// <summary>
        /// 每日班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_MRBC")]
        public string S_MRBC { get; set; }
        /// 机台
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_JT")]
        public string S_JT { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_StateTime")]
        public string S_StateTime { get; set; }
        /// <summary>
        /// 实时数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SSSL")]
        public string S_SSSL { get; set; }
        /// <summary>
        /// 定时操作
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_dscz")]
        public int S_dscz { get; set; }
        /// <summary>
        /// 开灯ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("开灯ID")]
        public string S_KDID { get; set; }
    }
}
