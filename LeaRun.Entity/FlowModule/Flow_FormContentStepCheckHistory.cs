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
    /// Flow_FormContentStepCheckHistory[Flow_FormContentStepCheckHistory]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 09:13</date>
    /// </author>
    /// </summary>
    [Description("Flow_FormContentStepCheckHistory[Flow_FormContentStepCheckHistory]")]
    [PrimaryKey("Id")]
    public class Flow_FormContentStepCheckHistory : BaseEntity
    {
        [Display(Name = "ID")]
        public string Id { get; set; }

        [Display(Name = "所属公文")]
        public string ContentId { get; set; }

        [Display(Name = "StepId")]
        public string StepId { get; set; }

        [Display(Name = "0不通过1通过2审核中")]
        public int State { get; set; }

        [Display(Name = "true此步骤审核完成")]
        public bool StateFlag { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreateTime { get; set; }

        [Display(Name = "IsEnd")]
        public bool IsEnd { get; set; }


        //等于 1 时候为自选
        public bool IsCustom { get; set; }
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
