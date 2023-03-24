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
    /// OA_AddrBookCatalog[OA_AddrBookCatalog]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.22 14:31</date>
    /// </author>
    /// </summary>
    [Description("OA_AddrBookCatalog[OA_AddrBookCatalog]")]
    [PrimaryKey("AbcId")]
    public class OA_AddrBookCatalog : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 个人通讯录分类Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人通讯录分类Id")]
        public string AbcId { get; set; }
        /// <summary>
        /// 个人通讯录分类名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人通讯录分类名称")]
        public string AbcName { get; set; }
        /// <summary>
        /// 客户or个人
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户or个人")]
        public string AbcCatalog { get; set; }
        /// <summary>
        /// 个人通讯录分类说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人通讯录分类说明")]
        public string AbcRemark { get; set; }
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
            this.AbcId = CommonHelper.GetGuid;
            this.CreateDate = Convert.ToDateTime(DateTime.Now);
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.AbcId = KeyValue;
                                            }
        #endregion
    }
}