using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using LeaRun.Entity;

namespace LeaRun.WebApp.Areas.FlowModule.Models
{
    public class FormStepRuleModel
    {
        [Display(Name = "Id")]
        public string Id { get; set; }


        [Display(Name = "StepId")]
        public string StepId { get; set; }


        [Display(Name = "AttrId")]
        public string AttrId { get; set; }

        [Display(Name = "Operator")]
        public string Operator { get; set; }


        [Display(Name = "Result")]
        public string Result { get; set; }



        [Display(Name = "NextStep")]
        public string NextStep { get; set; }
        public string AttrName { get; set; }
        public string NextStepName { get; set; }
        public string Mes { get; set; }
        public string Action { get; set; }
    }
}