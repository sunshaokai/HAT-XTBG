using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity
{
    [PrimaryKey("ID")]
    public class S_CommonTimeTask: BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string ID { get; set; }
        /// <summary>
        /// EmailName
        /// </summary>
        /// <returns></returns>
        [DisplayName("EmailName")]
        public string EmailName { get; set; }
        /// <summary>
        /// FieldDateName
        /// </summary>
        /// <returns></returns>
        [DisplayName("FieldDateName")]
        public string FieldDateName { get; set; }
        /// <summary>
        /// RemindDays
        /// </summary>
        /// <returns></returns>
        [DisplayName("RemindDays")]
        public string RemindDays { get; set; }
        /// <summary>
        /// 提醒人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("提醒人员")]
        public string MessageUsers { get; set; }
        /// <summary>
        /// MessageUsersName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageUsersName")]
        public string MessageUsersName { get; set; }
        /// <summary>
        /// 超送人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("超送人员")]
        public string MessageSend { get; set; }
        /// <summary>
        /// MessageSendName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageSendName")]
        public string MessageSendName { get; set; }
        /// <summary>
        /// 密送人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("密送人员")]
        public string MessageBccSend { get; set; }
        /// <summary>
        /// MessageBccSendName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageBccSendName")]
        public string MessageBccSendName { get; set; }

        /// <summary>
        /// 方法名
        /// </summary>
        [DisplayName("MethodName")]
        public string MethodName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [DisplayName("State")]
        public int State { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ID = KeyValue;
        }
        #endregion


    }
}
