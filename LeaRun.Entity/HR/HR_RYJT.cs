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
    /// <summary>
    /// HR_RYJT[人员借调费用]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.10 18:21</date>
    /// </author>
    /// </summary>
    [Description("HR_RYJT[人员借调费用]")]
    [PrimaryKey("Id")]
    public class HR_RYJT : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string Id { get; set; }
        /// <summary>
        /// 统计年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("统计年份")]
        public int? Year { get; set; }
        /// <summary>
        /// 统计月份
        /// </summary>
        /// <returns></returns>
        [DisplayName("统计月份")]
        public int? Month { get; set; }
        /// <summary>
        /// 被借调成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("被借调成本中心")]
        public string Code { get; set; }
        /// <summary>
        /// 借调成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("借调成本中心")]
        public string BorrowCode { get; set; }
        /// <summary>
        /// 被借调人
        /// </summary>
        /// <returns></returns>
        [DisplayName("被借调人")]
        public string RealName { get; set; }
        /// <summary>
        /// 工作天数
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作天数")]
        public decimal? WorkingDays { get; set; }
        /// <summary>
        /// 借调天数
        /// </summary>
        /// <returns></returns>
        [DisplayName("借调天数")]
        public decimal? SecondmentDays { get; set; }
        /// <summary>
        /// 应税工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("应税工资")]
        public decimal? TaxableWages { get; set; }
        /// <summary>
        /// 社保(单位)
        /// </summary>
        /// <returns></returns>
        [DisplayName("社保(单位)")]
        public decimal? SocialSecurity { get; set; }
        /// <summary>
        /// 公积金(单位)
        /// </summary>
        /// <returns></returns>
        [DisplayName("公积金(单位)")]
        public decimal? AccumulationFund { get; set; }
        /// <summary>
        /// 总额
        /// </summary>
        /// <returns></returns>
        [DisplayName("总额")]
        public decimal? Total { get; set; }
        /// <summary>
        /// 借调发生费用
        /// </summary>
        /// <returns></returns>
        [DisplayName("借调发生费用")]
        public decimal? LoanFee { get; set; }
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
            this.Id = CommonHelper.GetGuid;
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
            this.Id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}