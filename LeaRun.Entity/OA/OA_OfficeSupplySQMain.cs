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
    /// OA_OfficeSupplySQMain[办公用品申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.01 11:13</date>
    /// </author>
    /// </summary>
    [Description("OA_OfficeSupplySQMain[办公用品申购]")]
    [PrimaryKey("id")]
    public class OA_OfficeSupplySQMain : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 办公用品编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("办公用品编号")]
        public string id { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public DateTime? OSDate { get; set; }
        /// <summary>
        /// 申请事由
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请事由")]
        public string SQSY { get; set; }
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
            this.id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
                                            }
        #endregion
    }
}