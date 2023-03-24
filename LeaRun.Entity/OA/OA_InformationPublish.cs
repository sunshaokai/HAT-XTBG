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
    /// OA_InformationPublish[OA_InformationPublish]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.30 14:31</date>
    /// </author>
    /// </summary>
    [Description("OA_InformationPublish[OA_InformationPublish]")]
    [PrimaryKey("InformationID")]
    public class OA_InformationPublish : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 信息编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("信息编号")]
        public string InformationID { get; set; }
        /// <summary>
        /// 信息主题
        /// </summary>
        /// <returns></returns>
        [DisplayName("信息主题")]
        public string Subject { get; set; }
        /// <summary>
        /// 信息内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("信息内容")]
        public string Content { get; set; }
        /// <summary>
        /// 附件
        /// </summary>
        /// <returns></returns>
        [DisplayName("附件")]
        public string Attach { get; set; }
        /// <summary>
        /// 附件路径
        /// </summary>
        /// <returns></returns>
        [DisplayName("附件路径")]
        public string AttachPath { get; set; }
        /// <summary>
        /// 信息类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("信息类别")]
        public string Category { get; set; }
        /// <summary>
        /// 发布人
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布人")]
        public string Publisher { get; set; }
        /// <summary>
        /// 发布部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布部门id")]
        public string PublishDepartmentId { get; set; }
        /// <summary>
        /// 发布部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布部门")]
        public string PublishDepartment { get; set; }
        /// <summary>
        /// 发布日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布日期")]
        public DateTime? PublishDate { get; set; }
        /// <summary>
        /// 信息类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("信息类型")]
        public string NewsType { get; set; }
        /// <summary>
        /// 图片新闻的图片路径
        /// </summary>
        /// <returns></returns>
        [DisplayName("图片新闻的图片路径")]
        public string PicturePath { get; set; }
        /// <summary>
        /// 是否置顶
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否置顶")]
        public int? IsTop { get; set; }
        /// <summary>
        /// 浏览次数
        /// </summary>
        /// <returns></returns>
        [DisplayName("浏览次数")]
        public int? VisitCount { get; set; }

        /// <summary>
        /// 状态（草稿、正式发布）
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态（草稿、正式发布）")]
        public string State { get; set; }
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
            this.InformationID = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.InformationID = KeyValue;
                                            }
        #endregion
    }
}