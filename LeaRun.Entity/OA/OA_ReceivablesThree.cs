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
    [Description("OA_ReceivablesThree[OA_ReceivablesThree]")]
    [PrimaryKey("id")]
    public class OA_ReceivablesThree : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// idSaloneid
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 客户
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户")]
        public string KeName { get; set; }
        /// <summary>
        /// 余额
        /// </summary>
        /// <returns></returns>
        [DisplayName("余额")]
        public string Balance { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// Saloneid
        /// </summary>
        /// <returns></returns>
        [DisplayName("Saloneid")]
        public string Saloneid { get; set; }
        /// <summary>
        /// 币种
        /// </summary>
        /// <returns></returns>
        [DisplayName("币种")]
        public string Currency { get; set; }
        /// <summary>
        /// 收款日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("收款日期")]
        public DateTime? ReceiptDate { get; set; }
        /// <summary>
        /// 欠款
        /// </summary>
        /// <returns></returns>
        [DisplayName("欠款")]
        public string Arrears { get; set; }
        /// <summary>
        /// 收款
        /// </summary>
        /// <returns></returns>
        [DisplayName("收款")]
        public string Receivables { get; set; }
        /// <summary>
        /// 收款单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("收款单号")]
        public string oddnumbers { get; set; }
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