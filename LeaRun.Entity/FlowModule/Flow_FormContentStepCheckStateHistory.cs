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
    /// Flow_FormContentStepCheckStateHistory[Flow_FormContentStepCheckStateHistory]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 09:13</date>
    /// </author>
    /// </summary>
    [Description("Flow_FormContentStepCheckStateHistory[Flow_FormContentStepCheckStateHistory]")]
    [PrimaryKey("Id")]
    public class Flow_FormContentStepCheckStateHistory : BaseEntity
    {
        [Display(Name = "Id")]
        public string Id { get; set; }

        [Display(Name = "StepCheckId")]
        public string StepCheckId { get; set; }

        [Display(Name = "UserId")]
        public string UserId { get; set; }

        //public string UserName { get; set; }

        [Display(Name = "CheckFlag")]
        public int CheckFlag { get; set; }

        [Display(Name = "Reamrk")]
        public string Reamrk { get; set; }

        [Display(Name = "TheSeal")]
        public string TheSeal { get; set; }

        [Display(Name = "CreateTime")]
        public DateTime CreateTime { get; set; }
        [Display(Name = "ArrivalTime")]
        public DateTime ArrivalTime { get; set; }
        [Display(Name = "LookTime")]
        public DateTime LookTime { get; set; }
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
