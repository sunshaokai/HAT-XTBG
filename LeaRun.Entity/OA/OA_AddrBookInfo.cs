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
    /// OA_AddrBookInfo[OA_AddrBookInfo]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.22 14:36</date>
    /// </author>
    /// </summary>
    [Description("OA_AddrBookInfo[OA_AddrBookInfo]")]
    [PrimaryKey("AbiId")]
    public class OA_AddrBookInfo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 人员Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员Id")]
        public string AbiId { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string AbiName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        /// <returns></returns>
        [DisplayName("性别")]
        public string AbiSex { get; set; }
        /// <summary>
        /// 出生年月
        /// </summary>
        /// <returns></returns>
        [DisplayName("出生年月")]
        public DateTime? AbiBirth { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司名称")]
        public string AbiCompanyName { get; set; }
        /// <summary>
        /// 职务
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务")]
        public string AbiDuty { get; set; }
        /// <summary>
        /// QQ
        /// </summary>
        /// <returns></returns>
        [DisplayName("QQ")]
        public string AbiQq { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        /// <returns></returns>
        [DisplayName("Email")]
        public string AbiEmail { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        /// <returns></returns>
        [DisplayName("手机号码")]
        public string AbiPhone { get; set; }
        /// <summary>
        /// 单位地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位地址")]
        public string AbiAddr { get; set; }
        /// <summary>
        /// 单位电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位电话")]
        public string AbiCompanyPhone { get; set; }
        /// <summary>
        /// 家庭地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("家庭地址")]
        public string AbiHomeAddr { get; set; }
        /// <summary>
        /// 家庭电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("家庭电话")]
        public string AbiHomePhone { get; set; }
        /// <summary>
        /// 人员备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员备注")]
        public string AbiRemark { get; set; }
        /// <summary>
        /// 客户or个人
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户or个人")]
        public string AbcCatalog { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("分类ID")]
        public string AbcId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.AbiId = CommonHelper.GetGuid;
            this.CreateDate = Convert.ToDateTime(DateTime.Now);
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.AbiId = KeyValue;
                                            }
        #endregion
    }
}