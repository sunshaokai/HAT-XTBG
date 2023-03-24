using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using LeaRun.Entity;

namespace LeaRun.WebApp.Areas.FlowModule.Models
{
    public class FormStepModel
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

        [Display(Name = "强制完成")]
        public bool CompulsoryOver { get; set; }

        [Display(Name = "编辑附件")]
        public bool IsEditAttr { get; set; }
        public FormModel formModel { get; set; }
        public List<FormStepRuleModel> stepRuleList { get; set; }

        public string Action { get; set; }
        public string StepNo { get; set; }
    }
}