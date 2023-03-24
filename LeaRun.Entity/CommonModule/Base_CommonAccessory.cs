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
    /// Base_CommonAccessory[Base_CommonAccessory]
    /// </summary>
    [Description("Base_CommonAccessory[Base_CommonAccessory]")]
    [PrimaryKey("CommonAccessoryId")]
    public class Base_CommonAccessory : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// CommonAccessoryId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CommonAccessoryId")]
        public string CommonAccessoryId { get; set; }
        /// <summary>
        /// CommonId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CommonId")]
        public string CommonId { get; set; }
        /// <summary>
        /// FileName
        /// </summary>
        /// <returns></returns>
        [DisplayName("FileName")]
        public string FileName { get; set; }
        /// <summary>
        /// FilePath
        /// </summary>
        /// <returns></returns>
        [DisplayName("FilePath")]
        public string FilePath { get; set; }
        /// <summary>
        /// FileSize
        /// </summary>
        /// <returns></returns>
        [DisplayName("FileSize")]
        public string FileSize { get; set; }
        /// <summary>
        /// FileType
        /// </summary>
        /// <returns></returns>
        [DisplayName("FileType")]
        public string FileType { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.CommonAccessoryId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.CommonAccessoryId = KeyValue;
        }
        #endregion
    }
}