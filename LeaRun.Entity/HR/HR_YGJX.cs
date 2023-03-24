//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// HR_YGJX[员工绩效]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 08:45</date>
    /// </author>
    /// </summary>
    [Description("HR_YGJX[员工绩效]")]
    [PrimaryKey("id")]
    public class HR_YGJX : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 员工编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工编码")]
        public string userid { get; set; }
        /// <summary>
        /// 员工姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工姓名")]
        public string username { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("年份")]
        public int? year { get; set; }
        /// <summary>
        /// 月份
        /// </summary>
        /// <returns></returns>
        [DisplayName("月份")]
        public int? month { get; set; }
        /// <summary>
        /// 加分
        /// </summary>
        /// <returns></returns>
        [DisplayName("加分")]
        public decimal? addf { get; set; }
        /// <summary>
        /// 加分原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("加分原因")]
        public string addyy { get; set; }
        /// <summary>
        /// 减分
        /// </summary>
        /// <returns></returns>
        [DisplayName("减分")]
        public decimal? offf { get; set; }
        /// <summary>
        /// 减分原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("减分原因")]
        public string offyy { get; set; }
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