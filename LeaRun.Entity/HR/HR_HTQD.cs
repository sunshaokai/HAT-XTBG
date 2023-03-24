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
    /// HR_HTQD[合同签订]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.19 08:36</date>
    /// </author>
    /// </summary>
    [Description("HR_HTQD[合同签订]")]
    [PrimaryKey("id")]
    public class HR_HTQD : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 甲方单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("甲方单位")]
        public string jfdw { get; set; }
        /// <summary>
        /// 员工id
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工id")]
        public string userid { get; set; }
        /// <summary>
        /// 乙方姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("乙方姓名")]
        public string username { get; set; }
        /// <summary>
        /// 合同编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同编号")]
        public string htbh { get; set; }
        /// <summary>
        /// 公司编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司编码")]
        public string companyid { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司名称")]
        public string companyname { get; set; }
        /// <summary>
        /// 部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门id")]
        public string departid { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门名称")]
        public string szbm { get; set; }
        /// <summary>
        /// 合同类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同类别")]
        public string htlb { get; set; }
        /// <summary>
        /// 合同签订日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同签订日期")]
        public DateTime? htqdrq { get; set; }
        /// <summary>
        /// 合同开始日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同开始日期")]
        public DateTime? htksrq { get; set; }
        /// <summary>
        /// 合同结束日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同结束日期")]
        public DateTime? htjsrq { get; set; }
        /// <summary>
        /// 合同状态类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同状态类型")]
        public string htztlx { get; set; }
        /// <summary>
        /// 合同试用期（月）
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同试用期（月）")]
        public int? htsyq { get; set; }
        /// <summary>
        /// 合同期限（月）
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同期限（月）")]
        public int? htqx { get; set; }
        /// <summary>
        /// 签证日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("签证日期")]
        public DateTime? qzrq { get; set; }
        /// <summary>
        /// 解除或终止合同日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("解除或终止合同日期")]
        public DateTime? jchzzhtrq { get; set; }
        /// <summary>
        /// 合同签订情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同签订情况")]
        public string htqdqk { get; set; }
        /// <summary>
        /// 解除或终止合同原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("解除或终止合同原因")]
        public string jczzhtyy { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string bz { get; set; }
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