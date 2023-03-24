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
    /// OA_GYSCPXX[OA_check]
    /// <author>
    /// </author>
    /// </summary>
    [Description("OA_checkbll[进料检验清单]")]
    [PrimaryKey("进料检验ID")]

    public class 进料检验清单 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 进料检验ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("进料检验ID")]
        public string 进料检验ID { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("年")]
        public string 年 { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("月")]
        public string 月 { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("日")]
        public string 日 { get; set; }
        /// <summary>
        /// 供应商件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户")]
        public string 客户 { get; set; }
        /// <summary>
        /// 涡轮增压器P/N
        /// </summary>
        /// <returns></returns>
        [DisplayName("供应商名称")]
        public string 供应商名称 { get; set; }
        /// <summary>
        /// 涡轮增压器平台号
        /// </summary>
        /// <returns></returns>
        [DisplayName("采购订单号")]
        public string 采购订单号 { get; set; }
        /// <summary>
        /// 特点描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售订单_项目号")]
        public string 销售订单_项目号 { get; set; }
        /// <summary>
        /// 最小起订量
        /// </summary>
        /// <returns></returns>
        [DisplayName("批号")]
        public string 批号 { get; set; }
        /// <summary>
        /// 交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件名称")]
        public string 零件名称 { get; set; }
        /// <summary>
        /// 其他重要参数
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件型号")]
        public string 零件型号 { get; set; }
        /// <summary>
        /// 适用车型
        /// </summary>
        /// <returns></returns>
        [DisplayName("交检数量")]
        public decimal? 交检数量 { get; set; }
        /// <summary>
        /// 材质
        /// </summary>
        /// <returns></returns>
        [DisplayName("抽检数量")]
        public decimal? 抽检数量 { get; set; }
        /// <summary>
        /// 照片
        /// </summary>
        /// <returns></returns>
        [DisplayName("不合格数量")]
        public decimal? 不合格数量 { get; set; }
        /// <summary>
        /// CHRA号
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验结论")]
        public string 检验结论 { get; set; }
        /// <summary>
        /// 冷却方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("缺陷类型")]
        public string 缺陷类型 { get; set; }
        /// <summary>
        /// 发动机能源
        /// </summary>
        /// <returns></returns>
        [DisplayName("不合格问题描述")]
        public string 不合格问题描述 { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验员")]
        public string 检验员 { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验用时")]
        public Int16? 检验用时 { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("处置结果")]
        public string 处置结果 { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("评审人员")]
        public string 评审人员 { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("退货数量")]
        public decimal? 退货数量 { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("供方报告")]
        public string 供方报告 { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("录入日期")]
        public DateTime? 录入日期 { get; set; }





        #endregion

        #region 扩展操作

        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.进料检验ID = CommonHelper.GetGuid;
            this.录入日期 = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.进料检验ID = KeyValue;
        }


        #endregion
    }


}

