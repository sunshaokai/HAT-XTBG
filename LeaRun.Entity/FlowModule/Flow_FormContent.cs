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
    /// Flow_FormContent[Flow_FormContent]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.20 09:44</date>
    /// </author>
    /// </summary>
    [Description("Flow_FormContent[Flow_FormContent]")]
    [PrimaryKey("Id")]
    public class Flow_FormContent : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string Id { get; set; }
        /// <summary>
        /// OrdNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("OrdNo")]
        public string OrdNo { get; set; }
        /// <summary>
        /// Title
        /// </summary>
        /// <returns></returns>
        [DisplayName("Title")]
        public string Title { get; set; }
        /// <summary>
        /// UserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("UserId")]
        public string UserId { get; set; }
        /// <summary>
        /// FormId
        /// </summary>
        /// <returns></returns>
        [DisplayName("FormId")]
        public string FormId { get; set; }
        /// <summary>
        /// FormLevel
        /// </summary>
        /// <returns></returns>
        [DisplayName("FormLevel")]
        public string FormLevel { get; set; }
        /// <summary>
        /// CreateTime
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateTime")]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// AttrA
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrA")]
        public string AttrA { get; set; }
        /// <summary>
        /// AttrB
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrB")]
        public string AttrB { get; set; }
        /// <summary>
        /// AttrC
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrC")]
        public string AttrC { get; set; }
        /// <summary>
        /// AttrD
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrD")]
        public string AttrD { get; set; }
        /// <summary>
        /// AttrE
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrE")]
        public string AttrE { get; set; }
        /// <summary>
        /// AttrF
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrF")]
        public string AttrF { get; set; }
        /// <summary>
        /// AttrG
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrG")]
        public string AttrG { get; set; }
        /// <summary>
        /// AttrH
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrH")]
        public string AttrH { get; set; }
        /// <summary>
        /// AttrI
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrI")]
        public string AttrI { get; set; }
        /// <summary>
        /// AttrJ
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrJ")]
        public string AttrJ { get; set; }
        /// <summary>
        /// AttrK
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrK")]
        public string AttrK { get; set; }
        /// <summary>
        /// AttrL
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrL")]
        public string AttrL { get; set; }
        /// <summary>
        /// AttrM
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrM")]
        public string AttrM { get; set; }
        /// <summary>
        /// AttrN
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrN")]
        public string AttrN { get; set; }
        /// <summary>
        /// AttrO
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrO")]
        public string AttrO { get; set; }
        /// <summary>
        /// AttrP
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrP")]
        public string AttrP { get; set; }
        /// <summary>
        /// AttrQ
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrQ")]
        public string AttrQ { get; set; }
        /// <summary>
        /// AttrR
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrR")]
        public string AttrR { get; set; }
        /// <summary>
        /// AttrS
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrS")]
        public string AttrS { get; set; }
        /// <summary>
        /// AttrT
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrT")]
        public string AttrT { get; set; }
        /// <summary>
        /// AttrU
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrU")]
        public string AttrU { get; set; }
        /// <summary>
        /// AttrV
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrV")]
        public string AttrV { get; set; }
        /// <summary>
        /// AttrW
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrW")]
        public string AttrW { get; set; }
        /// <summary>
        /// AttrX
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrX")]
        public string AttrX { get; set; }
        /// <summary>
        /// AttrY
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrY")]
        public string AttrY { get; set; }
        /// <summary>
        /// AttrZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("AttrZ")]
        public string AttrZ { get; set; }
        /// <summary>
        /// CustomMember
        /// </summary>
        /// <returns></returns>
        [DisplayName("CustomMember")]
        public string CustomMember { get; set; }
        /// <summary>
        /// TimeOut
        /// </summary>
        /// <returns></returns>
        [DisplayName("TimeOut")]
        public DateTime? TimeOut { get; set; }
        /// <summary>
        /// IsDelete
        /// </summary>
        /// <returns></returns>
        [DisplayName("IsDelete")]
        public bool? IsDelete { get; set; }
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