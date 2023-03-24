//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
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
    /// Flow_External[Flow_External]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.20 09:49</date>
    /// </author>
    /// </summary>
    [Description("Flow_External[Flow_External]")]
    [PrimaryKey("Id")]
    public class Flow_External : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string Id { get; set; }
        /// <summary>
        /// Title
        /// </summary>
        /// <returns></returns>
        [DisplayName("Title")]
        public string Title { get; set; }
        /// <summary>
        /// Remark
        /// </summary>
        /// <returns></returns>
        [DisplayName("Remark")]
        public string Remark { get; set; }
        /// <summary>
        /// Photo
        /// </summary>
        /// <returns></returns>
        [DisplayName("Photo")]
        public string Photo { get; set; }
        /// <summary>
        /// SysUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("SysUserId")]
        public string SysUserId { get; set; }
        /// <summary>
        /// TrueName
        /// </summary>
        /// <returns></returns>
        [DisplayName("TrueName")]
        public string TrueName { get; set; }
        /// <summary>
        /// CreateTime
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateTime")]
        public DateTime? CreateTime { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.Id = CommonHelper.GetGuid;
            this.CreateTime = DateTime.Now;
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