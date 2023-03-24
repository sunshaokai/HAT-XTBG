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
    /// OA_FixedAssetCatalog[固定资产分类]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.29 10:46</date>
    /// </author>
    /// </summary>
    [Description("OA_FixedAssetCatalog[固定资产分类]")]
    [PrimaryKey("Id")]
    public class OA_FixedAssetCatalog : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 分类ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("分类ID")]
        public string Id { get; set; }
        /// <summary>
        /// 分类Name
        /// </summary>
        /// <returns></returns>
        [DisplayName("分类Name")]
        public string FACName { get; set; }
        /// <summary>
        /// 分类说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("分类说明")]
        public string FACRemark { get; set; }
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
            this.Id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.Id = KeyValue;
                                            }
        #endregion
    }
}