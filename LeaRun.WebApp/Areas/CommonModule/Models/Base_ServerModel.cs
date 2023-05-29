using LeaRun.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Areas.CommonModule.Models
{
    public class Base_ServerModel
    {
       public Base_Server base_Server { get; set; }
        /// <summary>
        /// 当前处理步骤
        /// </summary>
        public string CurrentStep { get; set; }
        //流程当前处理人员
        public string CurrentStepUserId { get; set; }
        /// <summary>
        /// 流程当前状态
        /// </summary>
        public string CurrentState { get; set; }
    }
}