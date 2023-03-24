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
    /// HR_YGZS[员工证书管理]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.17 16:29</date>
    /// </author>
    /// </summary>
    [Description("HR_YGZS[员工证书管理]")]
    [PrimaryKey("id")]
    public class HR_YGZS : BaseEntity
    {
        #region 获取/设置 字段值
        
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// userid
        /// </summary>
        /// <returns></returns>
        [DisplayName("userid")]
        public string userid { get; set; }
        /// <summary>
        /// 员工姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工姓名")]
        public string username { get; set; }
        /// <summary>
        /// 职称名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("职称名称")]
        public string zcmc { get; set; }
        /// <summary>
        /// 职称证书号码
        /// </summary>
        /// <returns></returns>
        [DisplayName("职称证书号码")]
        public string zczshm { get; set; }
        /// <summary>
        /// 职称晋升时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("职称晋升时间")]
        public DateTime? zcjssj { get; set; }
        /// <summary>
        /// 职称类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("职称类别")]
        public string zclb { get; set; }
        /// <summary>
        /// 职称级别
        /// </summary>
        /// <returns></returns>
        [DisplayName("职称级别")]
        public string zcjb { get; set; }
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