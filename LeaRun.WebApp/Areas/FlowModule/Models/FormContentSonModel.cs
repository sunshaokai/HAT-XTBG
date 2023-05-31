using LeaRun.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Areas.FlowModule.Models
{
    public class FormContentSonModel
    {
        public string StateId { get; set; }

        public string UserId { get; set; }
        public string RealName { get; set; }
        public string StateFlag { get; set; }
        public string StepId { get; set; }
        public string StepState { get; set; }
     
        public string StepFlag { get; set; }
        public string Name { get; set; }

        public string CheckFlag { get; set; }
        public string Reamrk { get; set; }


    }
}
