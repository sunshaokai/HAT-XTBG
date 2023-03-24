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
    /// OA_InformationAccessory[OA_InformationAccessory]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.30 16:17</date>
    /// </author>
    /// </summary>
    [Description("OA_InformationAccessory[OA_InformationAccessory]")]
    [PrimaryKey("AccessoryId")]
    public class OA_InformationAccessory : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// AccessoryId
        /// </summary>
        /// <returns></returns>
        [DisplayName("AccessoryId")]
        public string AccessoryId { get; set; }
        /// <summary>
        /// InformationID
        /// </summary>
        /// <returns></returns>
        [DisplayName("InformationID")]
        public string InformationID { get; set; }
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
            this.AccessoryId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
                                }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.AccessoryId = KeyValue;
                                            }
        #endregion
    }
}