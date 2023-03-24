using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("物料_问题物料登记记录")]
    [PrimaryKey("登记记录ID")]
    public class 物料_问题物料登记记录:BaseEntity
    {
        /// <summary>
        /// 登记记录ID
        /// </summary>
        [DisplayName("登记记录ID")]
        public string 登记记录ID { get; set; }

        /// <summary>
        /// 生产计划ID
        /// </summary>
        [DisplayName("生产计划ID")]
        public string 生产计划ID { get; set; }

        /// <summary>
        /// 登记时间
        /// </summary>
        [DisplayName("登记时间")]
        public DateTime? 登记时间 { get; set; }

        /// <summary>
        /// 登记类型
        /// </summary>
        [DisplayName("登记类型")]
        public string 登记类型 { get; set; }

        /// <summary>
        /// 登记数量
        /// </summary>
        [DisplayName("登记数量")]
        public int? 登记数量 { get; set; }

        /// <summary>
        /// 经手人
        /// </summary>
        [DisplayName("经手人")]
        public string 经手人 { get; set; }
        

        /// <summary>
        /// 设备名称
        /// </summary>
        [DisplayName("设备名称")]
        public string 设备名称 { get; set; }
        /// <summary>
        /// 问题处理
        /// </summary>
        [DisplayName("问题处理")]
        public string 问题处理 { get; set; }

        /// <summary>
        /// CreateDate
        /// </summary>
        [DisplayName("CreateDate")]
        public string CreateDate { get; set; }

        /// <summary>
        /// CreateUserName
        /// </summary>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }

        /// <summary>
        /// ModifyDate
        /// </summary>
        [DisplayName("ModifyDate")]
        public string ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        public override void Create()
        {
            登记记录ID = LeaRun.Utilities.CommonHelper.GetGuid;
            登记时间 = DateTime.Now;
        }

        public override void Modify(string KeyValue)
        {
            登记记录ID = KeyValue;
        }
    }
}
