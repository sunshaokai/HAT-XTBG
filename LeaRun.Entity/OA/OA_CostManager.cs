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
    /// OA_CostManager[费用管理]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.23 15:19</date>
    /// </author>
    /// </summary>
    [Description("OA_CostManager[费用管理]")]
    [PrimaryKey("CostId")]
    public class OA_CostManager : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 费用ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("费用ID")]
        public string CostId { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        /// <returns></returns>
        [DisplayName("车牌号")]
        public string LicensePlateNum { get; set; }
        /// <summary>
        /// 费用名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("费用名称")]
        public string CostName { get; set; }
        /// <summary>
        /// 交费日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("交费日期")]
        public DateTime? PayDate { get; set; }

        /// <summary>
        /// 保险到期日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("保险到期日期")]
        public DateTime? InsuranceEndDate { get; set; }
        /// <summary>
        /// 交费金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("交费金额")]
        public decimal? PayAmount { get; set; }
        /// <summary>
        /// 收费单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("收费单位")]
        public string ReceiveDepart { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 经手人
        /// </summary>
        /// <returns></returns>
        [DisplayName("经手人")]
        public string PlayPerson { get; set; }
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
            this.CostId = CommonHelper.GetGuid;
            this.CreateDate = Convert.ToDateTime(DateTime.Now);
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.CostId = KeyValue;
                                            }
        #endregion
    }
}