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
    /// Base_User_Pay[薪酬构成]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.11 11:16</date>
    /// </author>
    /// </summary>
    [Description("Base_User_Pay[薪酬构成]")]
    [PrimaryKey("id")]
    public class Base_User_Pay : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// 外键
        /// </summary>
        /// <returns></returns>
        [DisplayName("外键")]
        public string mainid { get; set; }
        /// <summary>
        /// 基本工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("基本工资")]
        public string BasePay { get; set; }
        /// <summary>
        /// 绩效工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("绩效工资")]
        public string MeritPay { get; set; }
        /// <summary>
        /// 职务津贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务津贴")]
        public string JobAllowance { get; set; }
        /// <summary>
        /// 各项补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("各项补贴")]
        public string Subsidies { get; set; }
        /// <summary>
        /// 兼任补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("兼任补贴")]
        public string ConcurrentSubsidies { get; set; }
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