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
    /// OA_QJLC[请假流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.18 10:33</date>
    /// </author>
    /// </summary>
    [Description("OA_QJLC[请假流程]")]
    [PrimaryKey("id")]
    public class OA_QJLC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string id { get; set; }
        /// <summary>
        /// 申请单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请单号")]
        public string sqdh { get; set; }
        /// <summary>
        /// 申请人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人id")]
        public string sqruserid { get; set; }
        /// <summary>
        /// 申请人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人姓名")]
        public string sqrusername { get; set; }
        /// <summary>
        /// 申请人工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人工号")]
        public string sqrcode { get; set; }
        /// <summary>
        /// 填表人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人id")]
        public string tbruserid { get; set; }
        /// <summary>
        /// 填表人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人姓名")]
        public string tbrusername { get; set; }
        /// <summary>
        /// 填表人工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人工号")]
        public string tbrcode { get; set; }
        /// <summary>
        /// 假别
        /// </summary>
        /// <returns></returns>
        [DisplayName("假别")]
        public string jb { get; set; }
        /// <summary>
        /// 可休时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("可休时间")]
        public decimal? kxsj { get; set; }
        /// <summary>
        /// 代理部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理部门id")]
        public string dlbmdeptid { get; set; }
        /// <summary>
        /// 代理部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理部门名称")]
        public string dlbmdeptname { get; set; }
        /// <summary>
        /// 代理人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理人id")]
        public string dlruserid { get; set; }
        /// <summary>
        /// 代理人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理人姓名")]
        public string dlrusername { get; set; }
        /// <summary>
        /// 请假开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假开始时间")]
        public DateTime? qjkssj { get; set; }
        /// <summary>
        /// 请假结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假结束时间")]
        public DateTime? qjjssj { get; set; }
        /// <summary>
        /// 共计
        /// </summary>
        /// <returns></returns>
        [DisplayName("共计")]
        public decimal? gj { get; set; }
        /// <summary>
        /// 请假原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假原因")]
        public string qjyy { get; set; }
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