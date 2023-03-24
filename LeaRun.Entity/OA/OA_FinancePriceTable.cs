//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// OA_FinancePriceTable[价目表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.05.18 15:50</date>
    /// </author>
    /// </summary>
    [Description("OA_FinancePriceTable[价目表]")]
    [PrimaryKey("id")]
    public class OA_FinancePriceTable : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// QAD代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("QAD代码")]
        public string qadcode { get; set; }
        /// <summary>
        /// 客户名
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户名")]
        public string khm { get; set; }
        /// <summary>
        /// 客户简称
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户简称")]
        public string khjc { get; set; }
        /// <summary>
        /// 客户件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户件码")]
        public string khjm { get; set; }
        /// <summary>
        /// 规格型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("规格型号")]
        public string ggxh { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品名称")]
        public string cpmc { get; set; }
        /// <summary>
        /// 报价范围
        /// </summary>
        /// <returns></returns>
        [DisplayName("报价范围")]
        public string bjfw { get; set; }
        /// <summary>
        /// 币种
        /// </summary>
        /// <returns></returns>
        [DisplayName("币种")]
        public string bz { get; set; }
        /// <summary>
        /// 审定价格
        /// </summary>
        /// <returns></returns>
        [DisplayName("审定价格")]
        public string sdjg { get; set; }
        /// <summary>
        /// 是否含税
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否含税")]
        public string sfhs { get; set; }
        /// <summary>
        /// 开始日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始日期")]
        public DateTime? ksrq { get; set; }
        /// <summary>
        /// 结束日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束日期")]
        public DateTime? jsrq { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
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
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}