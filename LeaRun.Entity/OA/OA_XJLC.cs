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
    /// OA_XJLC[销假流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 14:23</date>
    /// </author>
    /// </summary>
    [Description("OA_XJLC[销假流程]")]
    [PrimaryKey("id")]
    public class OA_XJLC : BaseEntity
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
        /// 部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门id")]
        public string deptid { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门名称")]
        public string deptname { get; set; }
        /// <summary>
        /// 请假流程id
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假流程id")]
        public string qjlcid { get; set; }
        /// <summary>
        /// 请假流程单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("请假流程单号")]
        public string qjlcdh { get; set; }
        /// <summary>
        /// 销假开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("销假开始时间")]
        public DateTime? xjkssj { get; set; }
        /// <summary>
        /// 销假结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("销假结束时间")]
        public DateTime? xjjssj { get; set; }
        /// <summary>
        /// 共计销假小时
        /// </summary>
        /// <returns></returns>
        [DisplayName("共计销假小时")]
        public decimal? gjxjsj { get; set; }
        /// <summary>
        /// 销假原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("销假原因")]
        public string xjyy { get; set; }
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
        /// <summary>
        /// 假别
        /// </summary>
        /// <returns></returns>
        [DisplayName("假别")]
        public string jb { get; set; }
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