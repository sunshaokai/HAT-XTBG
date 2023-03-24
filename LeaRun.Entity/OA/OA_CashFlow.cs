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
    /// OA_CashFlow[OA_CashFlow]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.12.05 18:05</date>
    /// </author>
    /// </summary>
    [Description("OA_CashFlow[OA_CashFlow]")]
    [PrimaryKey("id")]
    public class OA_CashFlow : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// Largeclass
        /// </summary>
        /// <returns></returns>
        [DisplayName("Largeclass")]
        public string Largeclass { get; set; }
        /// <summary>
        /// Subclass
        /// </summary>
        /// <returns></returns>
        [DisplayName("Subclass")]
        public string Subclass { get; set; }
        /// <summary>
        /// Budgetactual
        /// </summary>
        /// <returns></returns>
        [DisplayName("Budgetactual")]
        public string Budgetactual { get; set; }
        /// <summary>
        /// year
        /// </summary>
        /// <returns></returns>
        [DisplayName("year")]
        public string year { get; set; }
        /// <summary>
        /// month
        /// </summary>
        /// <returns></returns>
        [DisplayName("month")]
        public string month { get; set; }
        /// <summary>
        /// Amount
        /// </summary>
        /// <returns></returns>
        [DisplayName("Amount")]
        public string Amount { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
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