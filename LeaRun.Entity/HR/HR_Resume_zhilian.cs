//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// HR_Resume_zhilian[]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.05.30 16:33</date>
    /// </author>
    /// </summary>
    [Description("HR_Resume_zhilian[]")]
    [PrimaryKey("ID")]
    public class HR_Resume_zhilian : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string ID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string RealName { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("标签名称")]
        public string LabelName { get; set; }
        /// <summary>
        /// 应聘职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("应聘职位")]
        public string JobApplication { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        /// <returns></returns>
        [DisplayName("性别")]
        public string Gender { get; set; }
        /// <summary>
        /// 出生日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("出生日期")]
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 工作年限
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作年限")]
        public string WorkingLife { get; set; }
        /// <summary>
        /// 移动电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("移动电话")]
        public string Mobile { get; set; }
        /// <summary>
        /// 电子邮件
        /// </summary>
        /// <returns></returns>
        [DisplayName("电子邮件")]
        public string Email { get; set; }
        /// <summary>
        /// 目前居住地
        /// </summary>
        /// <returns></returns>
        [DisplayName("目前居住地")]
        public string CurrentResidence { get; set; }
        /// <summary>
        /// 通讯地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("通讯地址")]
        public string PostalAddress { get; set; }
        /// <summary>
        /// 户口
        /// </summary>
        /// <returns></returns>
        [DisplayName("户口")]
        public string RegisteredResidence { get; set; }
        /// <summary>
        /// 现在（前）工作单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("现在（前）工作单位")]
        public string ExistingUnit { get; set; }
        /// <summary>
        /// 现在（前）职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("现在（前）职位")]
        public string PresentPosition { get; set; }
        /// <summary>
        /// 学校名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("学校名称")]
        public string GraduateSchool { get; set; }
        /// <summary>
        /// 专业名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("专业名称")]
        public string Professional { get; set; }
        /// <summary>
        /// 最高学历
        /// </summary>
        /// <returns></returns>
        [DisplayName("最高学历")]
        public string Education { get; set; }
        /// <summary>
        /// 期望月薪（税前）
        /// </summary>
        /// <returns></returns>
        [DisplayName("期望月薪（税前）")]
        public string ExpectedSalary { get; set; }
        /// <summary>
        /// 投递时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("投递时间")]
        public DateTime? DeliveryTime { get; set; }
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
        /// 是否发送过邮件
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否发送过邮件")]
        public string isEmail { get; set; }
        /// <summary>
        /// 是否通知面试
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否通知面试")]
        public string isInterview { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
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
            this.ID = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}