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
    /// PM_ContractAssess
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.29 14:19</date>
    /// </author>
    /// </summary>
    [Description("PM_ContractAssess")]
    [PrimaryKey("caid")]
    public class PM_ContractAssess : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// caid
        /// </summary>
        /// <returns></returns>
        [DisplayName("caid")]
        public string caid { get; set; }
        /// <summary>
        /// ciid
        /// </summary>
        /// <returns></returns>
        [DisplayName("ciid")]
        public string ciid { get; set; }
        /// <summary>
        /// atid
        /// </summary>
        /// <returns></returns>
        [DisplayName("atid")]
        public string atid { get; set; }
        /// <summary>
        /// tcnumber
        /// </summary>
        /// <returns></returns>
        [DisplayName("tcnumber")]
        public string tcnumber { get; set; }
        /// <summary>
        /// tcitem
        /// </summary>
        /// <returns></returns>
        [DisplayName("tcitem")]
        public string tcitem { get; set; }
        /// <summary>
        /// tcscore
        /// </summary>
        /// <returns></returns>
        [DisplayName("tcscore")]
        public string tcscore { get; set; }
        /// <summary>
        /// cascore
        /// </summary>
        /// <returns></returns>
        [DisplayName("cascore")]
        public string cascore { get; set; }
        /// <summary>
        /// tcinstruction
        /// </summary>
        /// <returns></returns>
        [DisplayName("tcinstruction")]
        public string tcinstruction { get; set; }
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
            this.caid = CommonHelper.GetGuid;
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
            this.caid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}