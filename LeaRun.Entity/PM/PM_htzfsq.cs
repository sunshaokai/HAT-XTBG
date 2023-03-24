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
    /// PM_htzfsq
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.30 16:38</date>
    /// </author>
    /// </summary>
    [Description("PM_htzfsq")]
    [PrimaryKey("autoid")]
    public class PM_htzfsq : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// autoid
        /// </summary>
        /// <returns></returns>
        [DisplayName("autoid")]
        public string autoid { get; set; }
        /// <summary>
        /// ciid
        /// </summary>
        /// <returns></returns>
        [DisplayName("ciid")]
        public string ciid { get; set; }
        /// <summary>
        /// fpje
        /// </summary>
        /// <returns></returns>
        [DisplayName("fpje")]
        public Single? fpje { get; set; }
        /// <summary>
        /// pjbh
        /// </summary>
        /// <returns></returns>
        [DisplayName("pjbh")]
        public string pjbh { get; set; }
        /// <summary>
        /// zfje
        /// </summary>
        /// <returns></returns>
        [DisplayName("zfje")]
        public Single? zfje { get; set; }
        /// <summary>
        /// addtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("addtime")]
        public DateTime? addtime { get; set; }
        /// <summary>
        /// operateid
        /// </summary>
        /// <returns></returns>
        [DisplayName("operateid")]
        public string operateid { get; set; }
        /// <summary>
        /// remark
        /// </summary>
        /// <returns></returns>
        [DisplayName("remark")]
        public string remark { get; set; }
        /// <summary>
        /// userid
        /// </summary>
        /// <returns></returns>
        [DisplayName("userid")]
        public string userid { get; set; }
        /// <summary>
        /// piid
        /// </summary>
        /// <returns></returns>
        [DisplayName("piid")]
        public string piid { get; set; }
        /// <summary>
        /// DeleteMark
        /// </summary>
        /// <returns></returns>
        [DisplayName("DeleteMark")]
        public int? DeleteMark { get; set; }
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
            this.autoid = CommonHelper.GetGuid;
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
            this.autoid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}