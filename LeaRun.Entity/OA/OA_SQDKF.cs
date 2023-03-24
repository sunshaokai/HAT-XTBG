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
    /// OA_SQDKF[OA_SQDKF]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.04 11:20</date>
    /// </author>
    /// </summary>
    [Description("OA_SQDKF[OA_SQDKF]")]
    [PrimaryKey("id")]
    public class OA_SQDKF : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请单号")]
        public string Apn { get; set; }
        /// <summary>
        /// 申请部门ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请部门ID")]
        public string ApdId { get; set; }
        /// <summary>
        /// 登记人
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记人")]
        public string ADJR { get; set; }
        /// <summary>
        /// 登记时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记时间")]
        public string ADJSj { get; set; }
        /// <summary>
        /// 申请部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请部门")]
        public string Apd { get; set; }
        /// <summary>
        /// 申请人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人ID")]
        public string AptId { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人")]
        public string Apt { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public string Apdate { get; set; }
        /// <summary>
        /// 开发需求描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("开发需求描述")]
        public string Dprd { get; set; }
        /// <summary>
        /// 开发理由
        /// </summary>
        /// <returns></returns>
        [DisplayName("开发理由")]
        public string Rfdp { get; set; }
        /// <summary>
        /// 问题标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("Apdpt")]
        public string Apdpt { get; set; }
        /// <summary>
        /// 问题类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("AWtlx")]
        public string AWtlx { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// 紧急程度
        /// </summary>
        /// <returns></returns>
        [DisplayName("紧急程度")]
        public string Shad { get; set; }
        /// <summary>
        /// 开发后节省金额（人民币
        /// </summary>
        /// <returns></returns>
        [DisplayName("开发后节省金额（人民币")]
        public string Smad { get; set; }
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