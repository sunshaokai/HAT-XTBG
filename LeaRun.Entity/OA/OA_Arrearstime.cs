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
    /// OA_ProjectReport[OA_ProjectReport]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.10.09 09:31</date>
    /// </author>
    /// </summary>
    [Description("OA_ProjectReport[OA_ProjectReport]")]
    [PrimaryKey("id")]
    public class OA_Arrearstime : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 汇报内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("发票号")]
        public string Invoicenumber { get; set; }
        /// <summary>
        /// 汇报进度（完成百分比）
        /// </summary>
        /// <returns></returns>
        [DisplayName("核销日期")]
        public DateTime? Hxdate { get; set; }
        /// <summary>
        /// 开票日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("开票日期")]
        public DateTime?ticketDate { get; set; }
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
        public string Arrearsq { get; set; }
        /// <summary>
        /// 报关单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("报关单号")]
        public string bgdh { get; set; }
        /// <summary>
        /// 账款到期日
        /// </summary>
        /// <returns></returns>
        [DisplayName("账款到期日")]
        public string ZKdate { get; set; }
        /// <summary>
        /// 运单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("运单号")]
        public string ydh { get; set; }
        /// <summary>
        /// 成交方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("成交方式")]
        public string Cjfs { get; set; }
        /// <summary>
        /// 客户名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户名称")]
        public string KName { get; set; }
        /// <summary>
        /// 币别
        /// </summary>
        /// <returns></returns>
        [DisplayName("币别")]
        public string currency { get; set; }
        /// <summary>
        /// 货款总额
        /// </summary>
        /// <returns></returns>
        [DisplayName("货款总额")]
        public string amount { get; set; }
        /// <summary>
        /// 发货单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("发货单号")]
        public string Invoicenumberone { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string fstate { get; set; }
        /// <summary>
        /// 发货日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("发货日期")]
        public DateTime?FHdate { get; set; }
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