using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity
{
    [Description("OA_FinancePayment[财务付款关联]")]
    [PrimaryKey("ID")]
    public class OA_FinancePayment : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("supplierCode")]
        public string supplierCode { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("supplierName")]
        public string supplierName { get; set; }
        /// <summary>
        /// 供应商简称
        /// </summary>
        /// <returns></returns>
        [DisplayName("supplierShortName")]
        public string supplierShortName { get; set; }
        /// <summary>
        /// 供应商类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("suppliertype")]
        public string suppliertype { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("type")]
        public string type { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("rank")]
        public string rank { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("khh")]
        public string khh { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("yhzh")]
        public string yhzh { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("qc")]
        public string qc { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
       
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }
        /// <summary>
        /// 供应商邮箱
        /// </summary>
        /// <returns></returns>
        [DisplayName("supplierEmail")]
        public string supplierEmail { get; set; }
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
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
