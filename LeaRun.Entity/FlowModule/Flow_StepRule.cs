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
    /// Flow_Step[Flow_StepRule]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.01.18 16:53</date>
    /// </author>
    /// </summary>
    [Description("Flow_StepRule[Flow_StepRule]")]
    [PrimaryKey("Id")]
    public class Flow_StepRule : BaseEntity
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

        [Display(Name = "SQLWhere")]
        public string SQLWhere { get; set; }
        // public string AttrName { get; set; }
        //public string NextStepName { get; set; }
        //public string Mes { get; set; }
        //public string Action { get; set; }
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
