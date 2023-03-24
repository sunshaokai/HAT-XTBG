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
    /// Flow_FormAttr[Flow_FormAttr]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 09:13</date>
    /// </author>
    /// </summary>
    [Description("Flow_FormAttr[Flow_FormAttr]")]
    [PrimaryKey("Id")]
    public class Flow_FormAttr : BaseEntity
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
        /// Name
        /// </summary>
        /// <returns></returns>
        [DisplayName("Name")]
        public string Name { get; set; }
        /// <summary>
        /// AttrType
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrType")]
        public string AttrType { get; set; }
        /// <summary>
        /// CheckRule
        /// </summary>
        /// <returns></returns>
        [DisplayName("CheckRule")]
        public string CheckRule { get; set; }
        /// <summary>
        /// CheckJS
        /// </summary>
        /// <returns></returns>
        [DisplayName("CheckJS")]
        public string CheckJS { get; set; }
        /// <summary>
        /// TypeId
        /// </summary>
        /// <returns></returns>
        [DisplayName("TypeId")]
        public string TypeId { get; set; }
        /// <summary>
        /// CreateTime
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateTime")]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// OptionList
        /// </summary>
        /// <returns></returns>
        [DisplayName("OptionList")]
        public string OptionList { get; set; }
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