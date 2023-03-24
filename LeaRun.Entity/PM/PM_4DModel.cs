//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 4D模型表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.07.30 15:05</date>
    /// </author>
    /// </summary>
    [Description("4D模型表")]
    [PrimaryKey("ModelId")]
    public class PM_4DModel : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 模型id
        /// </summary>
        /// <returns></returns>
        [DisplayName("模型id")]
        public string ModelId { get; set; }
        /// <summary>
        /// 模型名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("模型名称")]
        public string Name { get; set; }
        /// <summary>
        /// URN
        /// </summary>
        /// <returns></returns>
        [DisplayName("URN")]
        public string URN { get; set; }
        /// <summary>
        /// ptid
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目id")]
        public string ptid { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ModelId = CommonHelper.GetGuid;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ModelId = KeyValue;
        }
        #endregion
    }
}