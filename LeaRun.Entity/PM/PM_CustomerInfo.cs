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
    /// 参建方信息
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 09:54</date>
    /// </author>
    /// </summary>
    [Description("参建方信息")]
    [PrimaryKey("cid")]
    public class PM_CustomerInfo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 参建方ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("参建方ID")]
        public string cid { get; set; }
        /// <summary>
        /// 参建方名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("参建方名称")]
        public string cname { get; set; }
        /// <summary>
        /// 参建方编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("参建方编码")]
        public string ccode { get; set; }
        /// <summary>
        /// 参建方类别ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("参建方类别ID")]
        public string ccategory { get; set; }
        /// <summary>
        /// 注册资金
        /// </summary>
        /// <returns></returns>
        [DisplayName("注册资金")]
        public int? zczj { get; set; }
        /// <summary>
        /// 法人代表
        /// </summary>
        /// <returns></returns>
        [DisplayName("法人代表")]
        public string frdb { get; set; }
        /// <summary>
        /// 客户联系人
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户联系人")]
        public string ccontact { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("联系电话")]
        public string contacttel { get; set; }
        /// <summary>
        /// 公司地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司地址")]
        public string caddress { get; set; }
        /// <summary>
        /// 公司电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司电话")]
        public string ctelephone { get; set; }
        /// <summary>
        /// 营业执照号
        /// </summary>
        /// <returns></returns>
        [DisplayName("营业执照号")]
        public string yyzzh { get; set; }
        /// <summary>
        /// 开户银行
        /// </summary>
        /// <returns></returns>
        [DisplayName("开户银行")]
        public string khyh { get; set; }
        /// <summary>
        /// 开户行地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("开户行地址")]
        public string khyhadress { get; set; }
        /// <summary>
        /// 帐户名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("帐户名称")]
        public string account { get; set; }
        /// <summary>
        /// 银行帐号
        /// </summary>
        /// <returns></returns>
        [DisplayName("银行帐号")]
        public string accountnumber { get; set; }
        /// <summary>
        /// 机构代码证
        /// </summary>
        /// <returns></returns>
        [DisplayName("机构代码证")]
        public string jgdmz { get; set; }
        /// <summary>
        /// 税号
        /// </summary>
        /// <returns></returns>
        [DisplayName("税号")]
        public string dutyparagraph { get; set; }
        /// <summary>
        /// 员工总数
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工总数")]
        public int? employeenumber { get; set; }
        /// <summary>
        /// 公司网址
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司网址")]
        public string website { get; set; }
        /// <summary>
        /// 邮政编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("邮政编码")]
        public int? postalcode { get; set; }
        /// <summary>
        /// 传真号码
        /// </summary>
        /// <returns></returns>
        [DisplayName("传真号码")]
        public string faxnumber { get; set; }
        /// <summary>
        /// 登记人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记人ID")]
        public string userid { get; set; }
        /// <summary>
        /// 登记日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记日期")]
        public DateTime? addtime { get; set; }
        /// <summary>
        /// 企业资质等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("企业资质等级")]
        public string qyzzdj { get; set; }
        /// <summary>
        /// 公司简介
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司简介")]
        public string introduction { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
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
            this.cid = CommonHelper.GetGuid;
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
            this.cid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}