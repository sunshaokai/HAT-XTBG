//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 合同信息表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 10:56</date>
    /// </author>
    /// </summary>
    [Description("合同信息表")]
    [PrimaryKey("ciid")]
    public class PM_ContractInformation : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 合同ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同ID")]
        public string ciid { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 合同名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同名称")]
        public string ciname { get; set; }
        /// <summary>
        /// 合同编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同编码")]
        public string cicode { get; set; }
        /// <summary>
        /// 合同类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同类型")]
        public string citype { get; set; }
        /// <summary>
        /// 经办人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("经办人ID")]
        public string operateid { get; set; }
        /// <summary>
        /// 乙方
        /// </summary>
        /// <returns></returns>
        [DisplayName("乙方")]
        public string cjfid { get; set; }
        /// <summary>
        /// 签约日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("签约日期")]
        public DateTime? signtime { get; set; }
        /// <summary>
        /// 合同金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同金额")]
        public decimal amount { get; set; }
        /// <summary>
        /// 预付款
        /// </summary>
        /// <returns></returns>
        [DisplayName("预付款")]
        public decimal yufukuan { get; set; }
        /// <summary>
        /// 开始日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始日期")]
        public DateTime? begintime { get; set; }
        /// <summary>
        /// 结束日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束日期")]
        public DateTime? endtime { get; set; }
        /// <summary>
        /// 结算方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("结算方式")]
        public string jsfs { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("支付方式")]
        public string zffs { get; set; }
        /// <summary>
        /// 主要条款
        /// </summary>
        /// <returns></returns>
        [DisplayName("主要条款")]
        public string zytk { get; set; }
        /// <summary>
        /// 附加条款
        /// </summary>
        /// <returns></returns>
        [DisplayName("附加条款")]
        public string fjtk { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
        /// <summary>
        /// 编制人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("编制人ID")]
        public string userid { get; set; }
        /// <summary>
        /// 是否审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否审批")]
        public bool? ismark { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
        public int? DeleteMark { get; set; }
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
            this.ciid = CommonHelper.GetGuid;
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
            this.ciid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}