using LeaRun.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Areas.FlowModule.Models
{
    public class FormContentModel : Flow_FormContent
    {
        public string UserName { get; set; }

        public string DepName { get; set; }
        public string PosName { get; set; }
        public string TrueName { get; set; }
        public string CurrentStep { get; set; }
        /// <summary>
        /// 当前步骤审批数据的ID
        /// </summary>
        public string CurrentStepStateId { get; set; }
        public string CurrentStepUserId { get; set; }
        /// <summary>
        /// 当前代理人ID
        /// </summary>
        public string CurrentAngetUserId { get; set; }
        public string StepCheckId { get; set; }
        public string Action { get; set; }

        public int CurrentState { get; set; }
        //是否是外部链接
        public bool IsExternal { get; set; }
        //外部的链接
        public string ExternalURL { get; set; }
        //外部的表，每加一个需要在这里加一个
        public Flow_External external { get; set; }
        //外部的表，每加一个需要在这里加一个
        public Base_Server server { get; set; }
        //外部的表，每加一个需要在这里加一个
        public OA_SQDKF oa_sqdkf { get; set; }
    }
}
