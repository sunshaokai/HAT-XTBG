//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// WX_CropToken[企业微信凭证]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.04.11 09:10</date>
    /// </author>
    /// </summary>
    [Description("WX_CropToken[企业微信凭证]")]
    [PrimaryKey("ID")]
    public class WX_CropToken : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 企业id
        /// </summary>
        /// <returns></returns>
        [DisplayName("企业id")]
        public string CorpId { get; set; }
        /// <summary>
        /// 企业应用管理组的凭证密钥
        /// </summary>
        /// <returns></returns>
        [DisplayName("企业应用管理组的凭证密钥")]
        public string CorpSecret { get; set; }
        /// <summary>
        /// 企业应用的id
        /// </summary>
        /// <returns></returns>
        [DisplayName("企业应用的id")]
        public string AgentId { get; set; }
        /// <summary>
        /// 企业应用名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("企业应用名称")]
        public string AgentName { get; set; }
        /// <summary>
        /// 调用接口凭证
        /// </summary>
        /// <returns></returns>
        [DisplayName("调用接口凭证")]
        public string AccessToken { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始时间")]
        public DateTime? TokenStartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public DateTime? TokenEndTime { get; set; }
        /// <summary>
        /// 提醒时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("提醒时间")]
        public DateTime? TokenTxTime { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ID = KeyValue;
                                            }
        #endregion
    }
}