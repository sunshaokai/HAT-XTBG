//=====================================================================================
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
    /// XFJL[下发记录监控表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.15 08:46</date>
    /// </author>
    /// </summary>
    [Description("XFJL[下发记录监控表]")]
    [PrimaryKey("id")]
    public class XFJL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 表名
        /// </summary>
        /// <returns></returns>
        [DisplayName("表名")]
        public string tablename { get; set; }
        /// <summary>
        /// 记录ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("记录ID")]
        public string sqlid { get; set; }
        /// <summary>
        /// 唯一标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("唯一标志")]
        public string jobnumber { get; set; }
        /// <summary>
        /// 操作
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作")]
        public string operation { get; set; }
        /// <summary>
        /// 操作字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作字段")]
        public string operationfield { get; set; }
        /// <summary>
        /// 操作字段值
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作字段值")]
        public string operationfieldvalue { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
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