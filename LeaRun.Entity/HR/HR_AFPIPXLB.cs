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
    /// HR_AFPIPXLB[HR_AFPIPXLB]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.30 16:34</date>
    /// </author>
    /// </summary>
    [Description("HR_AFPIPXLB[HR_AFPIPXLB]")]
    [PrimaryKey("id")]
    public class HR_AFPIPXLB : BaseEntity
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
        /// starttime
        /// </summary>
        /// <returns></returns>
        [DisplayName("starttime")]
        public DateTime? starttime { get; set; }
        /// <summary>
        /// Endtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("Endtime")]
        public DateTime? Endtime { get; set; }
        /// <summary>
        /// Schoolname
        /// </summary>
        /// <returns></returns>
        [DisplayName("Schoolname")]
        public string Schoolname { get; set; }
        /// <summary>
        /// major
        /// </summary>
        /// <returns></returns>
        [DisplayName("major")]
        public string major { get; set; }
        /// <summary>
        /// Education
        /// </summary>
        /// <returns></returns>
        [DisplayName("Education")]
        public string Education { get; set; }
        /// <summary>
        /// graduation
        /// </summary>
        /// <returns></returns>
        [DisplayName("graduation")]
        public string graduation { get; set; }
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