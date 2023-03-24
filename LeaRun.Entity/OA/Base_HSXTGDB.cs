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
 
    [Description("Base_HSXTGDB[Base_HSXTGDB]")]
    [PrimaryKey("id")]
    public class Base_HSXTGDB : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// cpxh
        /// </summary>
        /// <returns></returns>
        [DisplayName("cpxh")]
        public string cpxh { get; set; }
        /// <summary>
        /// gdh
        /// </summary>
        /// <returns></returns>
        [DisplayName("gdh")]
        public string gdh { get; set; }
        /// <summary>
        /// op04
        /// </summary>
        /// <returns></returns>
        [DisplayName("op04")]
        public string op04 { get; set; }
        /// <summary>
        /// op05
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05")]
        public string op05 { get; set; }
        /// <summary>
        /// op20
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20")]
        public string op20 { get; set; }
        /// <summary>
        /// op30
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30")]
        public string op30 { get; set; }
        /// <summary>
        /// op40
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40")]
        public string op40 { get; set; }
        /// <summary>
        /// op50
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50")]
        public string op50 { get; set; }
        /// <summary>
        /// state
        /// </summary>
        /// <returns></returns>
        [DisplayName("state")]
        public string state { get; set; }


        /// <summary>
        /// 发起
        /// </summary>
        /// <returns></returns>
        [DisplayName("发起")]
        public string 发起 { get; set; }
        /// <summary>
        /// MFGState
        /// </summary>
        /// <returns></returns>
        [DisplayName("MFGState")]
        public string MFGState { get; set; }
        /// <summary>
        /// QAState
        /// </summary>
        /// <returns></returns>
        [DisplayName("QAState")]
        public string QAState { get; set; }
        /// <summary>
        /// MLTState
        /// </summary>
        /// <returns></returns>
        [DisplayName("MLTState")]
        public string MLTState { get; set; }
        /// <summary>
        /// PMCState
        /// </summary>
        /// <returns></returns>
        [DisplayName("PMCState")]
        public string PMCState { get; set; }
        /// <summary>
        /// FINState
        /// </summary>
        /// <returns></returns>
        [DisplayName("FINState")]
        public string FINState { get; set; }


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