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
    /// OA_Conference[OA_Conference]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.12.01 09:16</date>
    /// </author>
    /// </summary>
    [Description("OA_Conference[OA_Conference]")]
    [PrimaryKey("cid")]
    public class OA_Conference : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 会议ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议ID")]
        public string cid { get; set; }
        /// <summary>
        /// 会议名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议名称")]
        public string cname { get; set; }
        /// <summary>
        /// 会议编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议编号")]
        public string ccode { get; set; }
        /// <summary>
        /// 会议类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议类型")]
        public string ctype { get; set; }
        /// <summary>
        /// 会议主题
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议主题")]
        public string ctheme { get; set; }
        /// <summary>
        /// 会议时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议时间")]
        public DateTime? ctime { get; set; }
        /// <summary>
        /// 会议地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议地点")]
        public string cplace { get; set; }
        /// <summary>
        /// 与会人员id
        /// </summary>
        /// <returns></returns>
        [DisplayName("与会人员id")]
        public string cpersonid { get; set; }
        /// <summary>
        /// 与会人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("与会人员")]
        public string cperson { get; set; }
        /// <summary>
        /// 外部人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("外部人员")]
        public string wbry { get; set; }
        /// <summary>
        /// 抄送人员id
        /// </summary>
        /// <returns></returns>
        [DisplayName("抄送人员id")]
        public string operateid { get; set; }
        /// <summary>
        /// 抄送人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("抄送人员")]
        public string operatename { get; set; }
        /// <summary>
        /// 会议内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议内容")]
        public string ccontent { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
        public int? DeleteMark { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.cid = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.cid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}