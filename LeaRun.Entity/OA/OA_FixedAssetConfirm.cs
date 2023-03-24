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
    /// OA_FixedAssetConfirm[OA_FixedAssetConfirm]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.29 10:46</date>
    /// </author>
    /// </summary>
    [Description("OA_FixedAssetConfirm[OA_FixedAssetConfirm]")]
    [PrimaryKey("FAConfirmId")]
    public class OA_FixedAssetConfirm : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 固定资产分类ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("固定资产分类ID")]
        public string FAConfirmId { get; set; }
      
        /// <summary>
        /// 物资名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("物资名称")]
        public string MaterialName { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public int? MaterialCount { get; set; }
        /// <summary>
        /// 规格要求
        /// </summary>
        /// <returns></returns>
        [DisplayName("规格要求")]
        public string SpecificationRequirements { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        /// <returns></returns>
        [DisplayName("单价")]
        public decimal? UnitPrice { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("金额")]
        public decimal? Money { get; set; }
        /// <summary>
        /// 资产类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("资产类别")]
        public string Category { get; set; }
        /// <summary>
        /// 用途
        /// </summary>
        /// <returns></returns>
        [DisplayName("用途")]
        public string Purpose { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("序号")]
        public int idx { get; set; }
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
            this.FAConfirmId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.FAConfirmId = KeyValue;
                                            }
        #endregion
    }
}