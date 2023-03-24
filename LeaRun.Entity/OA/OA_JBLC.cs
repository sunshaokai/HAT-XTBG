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
    /// OA_JBLC[加班流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 10:52</date>
    /// </author>
    /// </summary>
    [Description("OA_JBLC[加班流程]")]
    [PrimaryKey("id")]
    public class OA_JBLC : BaseEntity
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
        /// 任务项
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务项")]
        public string rwx { get; set; }
        /// <summary>
        /// 填表人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人id")]
        public string userid { get; set; }
        /// <summary>
        /// 填表人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人姓名")]
        public string username { get; set; }
        /// <summary>
        /// 填表人工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人工号")]
        public string code { get; set; }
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
        /// 加班起始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("加班起始时间")]
        public DateTime? starttime { get; set; }
        /// <summary>
        /// 加班结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("加班结束时间")]
        public DateTime? endtime { get; set; }
        /// <summary>
        /// 预计时数
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计时数")]
        public decimal? yjss { get; set; }
        /// <summary>
        /// 处理方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理方式")]
        public string clfs { get; set; }
        /// <summary>
        /// 工作描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作描述")]
        public string gzms { get; set; }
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