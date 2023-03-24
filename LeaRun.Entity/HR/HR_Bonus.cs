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
    /// HR_Bonus[HR_奖金表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.05.21 09:38</date>
    /// </author>
    /// </summary>
    [Description("HR_Bonus[HR_奖金表]")]
    [PrimaryKey("ID")]
    public class HR_Bonus : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string ID { get; set; }
        /// <summary>
        /// 员工信息
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工信息")]
        public string RealName { get; set; }
        /// <summary>
        /// 员工工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工工号")]
        public string Code { get; set; }
        /// <summary>
        /// 奖金金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("奖金金额")]
        public decimal? Bonus { get; set; }
        /// <summary>
        /// 奖金日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("奖金日期")]
        public string Date { get; set; }
        /// <summary>
        /// 奖金项目
        /// </summary>
        /// <returns></returns>
        [DisplayName("奖金金额")]
        public string BonusProject { get; set; }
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