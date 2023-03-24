//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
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
    /// MFG_SCLHSub[MFG_SCLHSub]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.22 09:11</date>
    /// </author>
    /// </summary>
    [Description("MFG_SCLHSub[MFG_SCLHSub]")]
    [PrimaryKey("id")]
    public class MFG_SCLHSub : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// idx
        /// </summary>
        /// <returns></returns>
        [DisplayName("idx")]
        public int? idx { get; set; }
        /// <summary>
        /// wo
        /// </summary>
        /// <returns></returns>
        [DisplayName("wo")]
        public string wo { get; set; }
        /// <summary>
        /// pc
        /// </summary>
        /// <returns></returns>
        [DisplayName("pc")]
        public string pc { get; set; }
        /// <summary>
        /// gx
        /// </summary>
        /// <returns></returns>
        [DisplayName("gx")]
        public string gx { get; set; }
        /// <summary>
        /// color
        /// </summary>
        /// <returns></returns>
        [DisplayName("color")]
        public string color { get; set; }
        /// <summary>
        /// pbl
        /// </summary>
        /// <returns></returns>
        [DisplayName("pbl")]
        public string pbl { get; set; }
        /// <summary>
        /// scxap
        /// </summary>
        /// <returns></returns>
        [DisplayName("scxap")]
        public string scxap { get; set; }
        /// <summary>
        /// sccpybc
        /// </summary>
        /// <returns></returns>
        [DisplayName("sccpybc")]
        public string sccpybc { get; set; }
        /// <summary>
        /// yqsl
        /// </summary>
        /// <returns></returns>
        [DisplayName("yqsl")]
        public int? yqsl { get; set; }
        /// <summary>
        /// wipyjkc
        /// </summary>
        /// <returns></returns>
        [DisplayName("wipyjkc")]
        public int? wipyjkc { get; set; }
        /// <summary>
        /// bccn
        /// </summary>
        /// <returns></returns>
        [DisplayName("bccn")]
        public int? bccn { get; set; }
        /// <summary>
        /// sjsl
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjsl")]
        public int? sjsl { get; set; }
        /// <summary>
        /// sjwipkc
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjwipkc")]
        public int? sjwipkc { get; set; }
        /// <summary>
        /// yjtssj
        /// </summary>
        /// <returns></returns>
        [DisplayName("yjtssj")]
        public decimal? yjtssj { get; set; }
        /// <summary>
        /// cy
        /// </summary>
        /// <returns></returns>
        [DisplayName("cy")]
        public int? cy { get; set; }
        /// <summary>
        /// js
        /// </summary>
        /// <returns></returns>
        [DisplayName("js")]
        public string js { get; set; }
        /// <summary>
        /// zrr
        /// </summary>
        /// <returns></returns>
        [DisplayName("zrr")]
        public string zrr { get; set; }

        /// <summary>
        /// jhpb
        /// </summary>
        /// <returns></returns>
        [DisplayName("jhpb")]
        public string jhpb { get; set; }
        /// <summary>
        /// sjpb
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjpb")]
        public string sjpb { get; set; }

        /// <summary>
        /// zrdate
        /// </summary>
        /// <returns></returns>
        [DisplayName("zrdate")]
        public DateTime? zrdate { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }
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
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}