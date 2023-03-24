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
    /// OA_SalesFXForm[OA_SalesFXForm]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.04 11:51</date>
    /// </author>
    /// </summary>
    [Description("OA_SalesFXForm[OA_SalesFXForm]")]
    [PrimaryKey("id")]
    public class OA_SalesFXForm : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 形式发票ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("形式发票ID")]
        public string ProformaInvoiceId { get; set; }
        /// <summary>
        /// CustomerShortName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CustomerShortName")]
        public string CustomerShortName { get; set; }
        /// <summary>
        /// CustomerName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CustomerName")]
        public string CustomerName { get; set; }
        /// <summary>
        /// Address
        /// </summary>
        /// <returns></returns>
        [DisplayName("Address")]
        public string Address { get; set; }
        /// <summary>
        /// ShipTo
        /// </summary>
        /// <returns></returns>
        [DisplayName("ShipTo")]
        public string ShipTo { get; set; }
        /// <summary>
        /// FhDh
        /// </summary>
        /// <returns></returns>
        [DisplayName("FhDh")]
        public string FhDh { get; set; }
        /// <summary>
        /// CwSh
        /// </summary>
        /// <returns></returns>
        [DisplayName("CwSh")]
        public int CwSh { get; set; }
        /// <summary>
        /// CkSh
        /// </summary>
        /// <returns></returns>
        [DisplayName("CkSh")]
        public int CkSh { get; set; }
        /// <summary>
        /// ContactName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ContactName")]
        public string ContactName { get; set; }
        /// <summary>
        /// PhoneNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("PhoneNo")]
        public string PhoneNo { get; set; }
        /// <summary>
        /// Youb
        /// </summary>
        /// <returns></returns>
        [DisplayName("Youb")]
        public string Youb { get; set; }
        /// <summary>
        /// GkWj
        /// </summary>
        /// <returns></returns>
        [DisplayName("GkWj")]
        public string GkWj { get; set; }
        /// <summary>
        /// YunF
        /// </summary>
        /// <returns></returns>
        [DisplayName("YunF")]
        public string YunF { get; set; }
        /// <summary>
        /// FhWay
        /// </summary>
        /// <returns></returns>
        [DisplayName("FhWay")]
        public string FhWay { get; set; }
        /// <summary>
        /// HyCompany
        /// </summary>
        /// <returns></returns>
        [DisplayName("HyCompany")]
        public string HyCompany { get; set; }
        /// <summary>
        /// HyCompanyName
        /// </summary>
        /// <returns></returns>
        [DisplayName("HyCompanyName")]
        public string HyCompanyName { get; set; }
        /// <summary>
        /// 贸易国
        /// </summary>
        /// <returns></returns>
        [DisplayName("贸易国")]
        public string TradingNation { get; set; }
        /// <summary>
        /// 抵运国
        /// </summary>
        /// <returns></returns>
        [DisplayName("抵运国")]
        public string ShipCountry { get; set; }
        /// <summary>
        /// 箱单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("箱单号")]
        public string PackListNo { get; set; }
        /// <summary>
        /// 箱单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("运单号")]
        public string TrackNum { get; set; }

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
        public string hktotal { get; set; }
        /// <summary>
        /// 运单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("运单号")]
        public string waybillnumber { get; set; }
        /// <summary>
        /// 账款到期日
        /// </summary>
        /// <returns></returns>
        [DisplayName("账款到期日")]
        public string maturitydate { get; set; }
        /// <summary>
        /// 开票状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("开票状态")]
        public string kpzt { get; set; }
        /// <summary>
        /// 已经收货款额
        /// </summary>
        /// <returns></returns>
        [DisplayName("已经收货款额")]
        public string receivedamount { get; set; }


        /// <summary>
        /// 控制单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("控制单号")]
        public string 控制单号 { get; set; }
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