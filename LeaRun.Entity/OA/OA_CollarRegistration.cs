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
    /// OA_CollarRegistration[领用登记]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.01 11:16</date>
    /// </author>
    /// </summary>
    [Description("OA_CollarRegistration[领用登记]")]
    [PrimaryKey("CRId")]
    public class OA_CollarRegistration : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 领用编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("领用编号")]
        public string CRId { get; set; }
        /// <summary>
        /// 领用日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("领用日期")]
        public DateTime? CRDate { get; set; }
        /// <summary>
        /// 品名
        /// </summary>
        /// <returns></returns>
        [DisplayName("品名")]
        public string OSCode { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public decimal? CRAmount { get; set; }
        /// <summary>
        /// 审批人
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批人")]
        public string ApprovalPeople { get; set; }
        /// <summary>
        /// 领用人
        /// </summary>
        /// <returns></returns>
        [DisplayName("领用人")]
        public string CRPeople { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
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
            this.CRId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.CRId = KeyValue;
                                            }
        #endregion
    }
}