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
    /// OA_BGSG[行政申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("OA_LYWZ领用物资]")]
    [PrimaryKey("id")]
    public class OA_LYWZ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public DateTime? ApplicationDate { get; set; }
        /// <summary>
        /// 申请人Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人Id")]
        public string applicationId { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人")]
        public string ApplicationName { get; set; }
        /// <summary>
        /// 经手人
        /// </summary>
        /// <returns></returns>
        [DisplayName("经手人")]
        public string 经手人 { get; set; }
        /// <summary>
        /// 需求部门ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求部门ID")]
        public string needSectionId { get; set; }
        /// <summary>
        /// 需求部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求部门")]
        public string NeedSection { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string CostCenter { get; set; }

        /// <summary>
        /// 领用原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("领用原因")]
        public string Cause { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管核审")]
        public string Lead { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管id")]
        public string leaduserid { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("ks核审")]
        public string leadks { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("ksId")]
        public string leadksuserid { get; set; }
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