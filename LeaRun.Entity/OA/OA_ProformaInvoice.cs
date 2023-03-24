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
    /// OA_ProformaInvoice[OA_ProformaInvoice]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.09 08:57</date>
    /// </author>
    /// </summary>
    [Description("OA_ProformaInvoice[OA_ProformaInvoice]")]
    [PrimaryKey("id")]
    public class OA_ProformaInvoice : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// CustomerName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CustomerName")]
        public string CustomerName { get; set; }
        /// <summary>
        /// InvoiceNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("InvoiceNo")]
        public string InvoiceNo { get; set; }
        /// <summary>
        /// InvoiceDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("InvoiceDate")]
        public DateTime? InvoiceDate { get; set; }
        /// <summary>
        /// CustomerPoNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("CustomerPoNo")]
        public string CustomerPoNo { get; set; }
        /// <summary>
        /// ContractNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("ContractNo")]
        public string ContractNo { get; set; }
        /// <summary>
        /// Attention
        /// </summary>
        /// <returns></returns>
        [DisplayName("Attention")]
        public string Attention { get; set; }
        /// <summary>
        /// TEL
        /// </summary>
        /// <returns></returns>
        [DisplayName("TEL")]
        public string TEL { get; set; }
        /// <summary>
        /// CountryOrigin
        /// </summary>
        /// <returns></returns>
        [DisplayName("CountryOrigin")]
        public string CountryOrigin { get; set; }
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