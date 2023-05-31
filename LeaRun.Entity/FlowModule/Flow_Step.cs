//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// Flow_Step[Flow_Step]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 16:53</date>
    /// </author>
    /// </summary>
    [Description("Flow_Step[Flow_Step]")]
    [PrimaryKey("Id")]
    public class Flow_Step : BaseEntity
    {
        [Display(Name = "Id")]
        public string Id { get; set; }

        [Display(Name = "步骤名称")]
        public string Name { get; set; }

        [Display(Name = "步骤说明")]
        public string Remark { get; set; }

        [Display(Name = "排序")]
        public int Sort { get; set; }

        [Display(Name = "所属表单")]
        public string FormId { get; set; }

        [Display(Name = "流转规则")]
        public int FlowRule { get; set; }

        [Display(Name = "自选审批人")]
        public bool IsCustom { get; set; }

        [Display(Name = "是否全审核")]
        public bool IsAllCheck { get; set; }

        [Display(Name = "审批人")]
        public string Execution { get; set; }
        [Display(Name = "审批人名称")]
        public string ExecutionName { get; set; }

        [Display(Name = "强制完成")]
        public bool CompulsoryOver { get; set; }

        [Display(Name = "编辑附件")]
        public bool IsEditAttr { get; set; }
        [Display(Name = "NextStep")]
        public string NextStep { get; set; }
        [Display(Name = "RejectStep")]
        public string RejectStep { get; set; }
        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.Id = CommonHelper.GetGuid;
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
