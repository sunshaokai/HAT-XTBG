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
/// 销售订单生成
/// </summary>
    [Description("Saler[销售订单生成]")]
    [PrimaryKey("id")]
    public class T_SaleData : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 销售类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售类型")]
        public string SaleType { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("年份")]
        public string SYear { get; set; }
        /// <summary>
        /// 月份
        /// </summary>
        /// <returns></returns>
        [DisplayName("月份")]
        public string SMonth { get; set; }
        /// <summary>
        /// 预计销售额
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计销售额")]
        public decimal ExpSale { get; set; }
        /// <summary>
        /// 实际销售额
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际销售额")]
        public decimal RealSale { get; set; }
        /// <summary>
        /// 差价
        /// </summary>
        /// <returns></returns>
        [DisplayName("差价")]
        public decimal pricedifference { get; set; }
        /// <summary>
        /// 预计累计达成率
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计累计达成率")]
        public decimal ExpReachRate { get; set; }
        /// <summary>
        /// 实际累计达成率
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际累计达成率")]
        public decimal RealReachRate { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序")]
        public int SortNum { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime CreateDate { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人ID")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人姓名")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime ModifyDate { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改人ID")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改人姓名")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ID = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}